using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using OceanaAura.Application.Contracts.PaymentService;
using OceanaAura.Application.Features.Inventory.Commands;
using OceanaAura.Application.Features.Invoice.Commands.AddInvoice;
using OceanaAura.Application.Features.LookUp.Queries.GetAllRegions;
using OceanaAura.Application.Features.Order.Commands.CreateOrder;
using OceanaAura.Application.Features.Order.Commands.DeleteOrder;
using OceanaAura.Application.Features.Order.Commands.UpdateOrder;
using OceanaAura.Application.Features.Order.Queries.GetOrderById;
using OceanaAura.Application.Features.Product.Queries.GetProduct;
using OceanaAura.Application.Features.Product.Queries.NormalBuy.GetColors;
using OceanaAura.Web.Extensions;            // <-- for SetObjectAsJson/GetObjectFromJson
using OceanaAura.Web.Models.BuyVM;
using OceanaAura.Web.Models.Colors;
using OceanaAura.Web.Models.Products;

namespace OceanaAura.Web.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly IHyperPayService _hyperPayService;

        public PaymentController(
            IMediator mediator,
            IMapper mapper,
            IMemoryCache cache,
            IHyperPayService hyperPayService)
        {
            _mediator = mediator;
            _mapper = mapper;
            _cache = cache;
            _hyperPayService = hyperPayService;
        }

        // -----------------------------
        // GET /Payment/Payment?orderId=
        // -----------------------------
        [HttpGet]
        public async Task<IActionResult> Payment(int orderId)
        {
            var order = await _mediator.Send(new GetOrderByIdQuery(orderId));
            if (order == null || order.carts == null || !order.carts.Any())
                return BadRequest("Invalid or empty order.");

            var totalAmount = order.carts.Sum(c => c.TotalPrice);
            TempData["OrderId"] = orderId;

            // Persist order & cart summary for the redirect roundtrip
            HttpContext.Session.SetObjectAsJson($"Order_{orderId}", order);

            var cartSummaryList = order.carts.Select(c => new OrderSummary
            {
                ColorId = c.ColorId,
                SizeId = c.SizeId,
                LidId = c.LidId,
                Quantity = c.Quantity,
                IsCustomize = c.IsCustomize,
                Region = GetSelectedRegionFromSession() // keep for UI filtering consistency
            }).ToList();

            HttpContext.Session.SetObjectAsJson($"CartSummaryList_{orderId}", cartSummaryList);

            // HyperPay checkout id
            var checkout = await _hyperPayService.RequestCheckoutIdAsync(totalAmount, order, orderId);
            if (!checkout.TryGetValue("id", out var checkoutId))
                return Content("Payment initialization failed.");

            // View data (kept as original)
            ViewBag.SelectedRegionPage = GetSelectedRegionFromSession();
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession();
            ViewBag.Regions = _mapper.Map<List<RegionVM>>(await _mediator.Send(new RegionQuery()));
            ViewBag.Colors = _mapper.Map<List<ColorVM>>(await _mediator.Send(new GetColorQuery()));
            ViewBag.CartSummaryList = GetCartSummaryFromSession(ViewBag.SelectedRegionPage);
            ViewBag.CheckoutId = checkoutId;
            ViewBag.TotalAmount = totalAmount;
            ViewBag.Order = order;

            var products = await _mediator.Send(new ProductQuery());
            products = products.Where(x => !x.IsHide).ToList();
            ViewBag.Products = _mapper.Map<List<ProductVMHome>>(products);

            return View("StartPayment");
        }

        // -----------------------------
        // GET /Payment/Result?resourcePath=
        // -----------------------------
        [HttpGet]
        public async Task<IActionResult> Result(string resourcePath)
        {
            // Restore original ViewBags
            ViewBag.SelectedRegionPage = GetSelectedRegionFromSession();
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession();
            ViewBag.Regions = _mapper.Map<List<RegionVM>>(await _mediator.Send(new RegionQuery()));
            ViewBag.Colors = _mapper.Map<List<ColorVM>>(await _mediator.Send(new GetColorQuery()));
            ViewBag.CartSummaryList = GetCartSummaryFromSession(ViewBag.SelectedRegionPage);

            var products = await _mediator.Send(new ProductQuery());
            products = products.Where(x => !x.IsHide).ToList();
            ViewBag.Products = _mapper.Map<List<ProductVMHome>>(products);

            // HyperPay result
            var result = await _hyperPayService.RequestPaymentResultAsync(resourcePath);
            if (!result.TryGetValue("result", out var resObj) || resObj is not Newtonsoft.Json.Linq.JObject resultObj)
            {
                ViewBag.Status = "Failed";
                ViewBag.Message = "Invalid payment response.";
                return View("Result");
            }

            var code = resultObj["code"]?.ToString();
            var description = resultObj["description"]?.ToString();

            // Read back orderId from TempData (as your original logic)
            int oid = 0;
            if (TempData.TryGetValue("OrderId", out var obj) && obj is int idFromTemp)
                oid = idFromTemp;

            if (code?.StartsWith("000.") == true && oid > 0)
            {
                // Pull saved order + cart list from session
                var order = HttpContext.Session.GetObjectFromJson<OrderDto>($"Order_{oid}");
                var cartSummaryList = HttpContext.Session.GetObjectFromJson<List<OrderSummary>>($"CartSummaryList_{oid}");

                // Keep original behavior: update order, create invoice
                await _mediator.Send(new UpdateOrderDto { Id = oid, StatusId = 800 });
                await _mediator.Send(new InvoiceCommand { OrderId = oid });

                // Decrease stock (supports multiple items)
                if (cartSummaryList != null && cartSummaryList.Any())
                {
                    var regionId = ResolveRegionId(ViewBag.SelectedRegionPage); // Jordan=100, UAE=101 (matches your earlier usage)

                    foreach (var item in cartSummaryList)
                    {
                        if (item.IsCustomize)
                        {
                            await _mediator.Send(new DecreaseStockByKeysCommand(
                                item.SizeId,
                                item.ColorId,
                                item.LidId,
                                regionId,
                                item.Quantity
                            ));
                        }
                        else
                        {
                            await _mediator.Send(new DecreaseOptionStockCommand(
                                item.ColorId,
                                item.SizeId,
                                regionId,
                                item.Quantity
                            ));
                        }
                    }
                }

                // Clear per-order session entries after success
                HttpContext.Session.Remove($"Order_{oid}");
                HttpContext.Session.Remove($"CartSummaryList_{oid}");

                // Keep your original UI cart clearing behavior
                var uiCartJson = HttpContext.Session.GetString("CartSummaryList");
                if (!string.IsNullOrEmpty(uiCartJson))
                {
                    var uiCartList = JsonConvert.DeserializeObject<List<OrderSummary>>(uiCartJson);
                    uiCartList?.Clear();
                    HttpContext.Session.SetString("CartSummaryList", JsonConvert.SerializeObject(uiCartList));
                }

                ViewBag.Status = "Success";
                ViewBag.Message = description;
            }
            else if (oid > 0)
            {
                // Payment failed: delete order (original behavior)
                try
                {
                    await _mediator.Send(new DeleteOrderCommand { Id = oid });
                    ViewBag.Status = "Failed";
                    ViewBag.Message = description ?? "Payment failed, order deleted.";
                }
                catch (Exception ex)
                {
                    ViewBag.Status = "Failed";
                    ViewBag.Message = description ?? $"Error deleting order: {ex.Message}";
                }
            }
            else
            {
                ViewBag.Status = "Failed";
                ViewBag.Message = "Payment verification failed.";
            }

            return View("Result");
        }

        // -----------------------------
        // Helpers (kept behavior + hardening)
        // -----------------------------
        private string GetSelectedLanguageFromSession()
            => HttpContext.Session.GetString("SelectedLanguage") ?? "en";

        private string GetSelectedRegionFromSession()
            => HttpContext.Session.GetString("SelectedRegionPage") ?? "Jordan";

        private static int ResolveRegionId(string selectedRegion)
        {
            // Matches your earlier IDs: Jordan=100, United Arab Emirates=101
            if (string.Equals(selectedRegion, "Jordan", StringComparison.OrdinalIgnoreCase)) return 100;
            if (string.Equals(selectedRegion, "United Arab Emirates", StringComparison.OrdinalIgnoreCase)) return 101;
            return 0;
        }

        private List<OrderSummary> GetCartSummaryFromSession(string region)
        {
            var json = HttpContext.Session.GetString("CartSummaryList");
            if (string.IsNullOrEmpty(json))
                return new List<OrderSummary>();

            // Expect a JSON array here (UI cart). If it was ever stored as an object, avoid crash.
            try
            {
                var list = JsonConvert.DeserializeObject<List<OrderSummary>>(json);
                return list?.Where(o => o.Region == region).ToList() ?? new List<OrderSummary>();
            }
            catch
            {
                // If someone accidentally saved a single object into "CartSummaryList", ignore & return empty
                return new List<OrderSummary>();
            }
        }
    }
}
