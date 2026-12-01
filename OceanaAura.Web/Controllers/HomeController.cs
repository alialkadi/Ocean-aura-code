using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Newtonsoft.Json;
using NuGet.LibraryModel;
using OceanaAura.Application.Features.BottleImg.Queries.filteredBottleImg;
using OceanaAura.Application.Features.BottleImg.Queries.filteredBottleImgCustomize;
using OceanaAura.Application.Features.BottleImg.Queries.GetAllBottleImgs;
using OceanaAura.Application.Features.BottleImg.Queries.GetBottlePreview;
using OceanaAura.Application.Features.ContactUs.Commands.AddContactUs;
using OceanaAura.Application.Features.Feedback.Command.AddFeedback;
using OceanaAura.Application.Features.Feedback.Queries.GetIsShowFeedback;
using OceanaAura.Application.Features.Inventory.Commands;
using OceanaAura.Application.Features.Inventory.Queries;
using OceanaAura.Application.Features.Invoice.Commands.AddInvoice;
using OceanaAura.Application.Features.LookUp.Queries.CustomizationFees.Queries.GetCustomizationFees;
using OceanaAura.Application.Features.LookUp.Queries.GetAllPayment;
using OceanaAura.Application.Features.LookUp.Queries.GetAllProductCategories;
using OceanaAura.Application.Features.LookUp.Queries.GetAllRegions;
using OceanaAura.Application.Features.LookUp.Queries.GetColorById;
using OceanaAura.Application.Features.Order.Commands.CreateOrder;
using OceanaAura.Application.Features.Product.Queries.GetProduct;
using OceanaAura.Application.Features.Product.Queries.GetProductDetails;
using OceanaAura.Application.Features.Product.Queries.Lids;
using OceanaAura.Application.Features.Product.Queries.NormalBuy.GetColors;
using OceanaAura.Application.Features.Product.Queries.NormalBuy.GetSize;
using OceanaAura.Domain.Entities;
using OceanaAura.Domain.Entities.ProductsEntities;
using OceanaAura.Domain.Enums;
using OceanaAura.Web.Extensions;
using OceanaAura.Web.Models;
using OceanaAura.Web.Models.BuyVM;
using OceanaAura.Web.Models.Colors;
using OceanaAura.Web.Models.Home;
using OceanaAura.Web.Models.Lookup;
using OceanaAura.Web.Models.Products;
using OceanaAura.Web.Models.Size;
using Rotativa.AspNetCore.Options;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Security.Cryptography;

namespace OceanaAura.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        private readonly IMemoryCache _cache;
        private readonly CalculateOrder calculateOrder;

        public HomeController(IMediator mediator, IMapper mapper, IMemoryCache cache, CalculateOrder calculateOrder)
        {
            _mediator = mediator;
            _mapper = mapper;
            _cache = cache;
            this.calculateOrder = calculateOrder;
        }

        [HttpPost]
        public IActionResult SetLanguage(string culture)
        {
            // Save the selected culture in the session
            HttpContext.Session.SetString("SelectedLanguage", culture);

            // Redirect to the previous page or home page
            return Json(new { success = true });
        }

        private string GetSelectedLanguageFromSession()
        {
            var selectedLanguage = HttpContext.Session.GetString("SelectedLanguage");
            if (string.IsNullOrEmpty(selectedLanguage))
            {
                selectedLanguage = "en"; // Default to English if not set
            }
            return selectedLanguage;
        }

        [HttpPost]
        public async Task<IActionResult> SetSelectedRegion(string? selectedRegion)
        {
            if (string.IsNullOrWhiteSpace(selectedRegion))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Please select a supported region."
                });
            }

            var regions = await GetRegionsAsync();
            var region = regions.FirstOrDefault(x =>
                string.Equals(x.NameEn, selectedRegion, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.NameAr, selectedRegion, StringComparison.OrdinalIgnoreCase));

            if (region == null)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Please select a supported region."
                });
            }

            HttpContext.Session.SetString("SelectedRegionPage", region.NameEn);
            HttpContext.Session.SetInt32("SelectedRegionId", region.Id);
            return Json(new { success = true }); // Respond with success for the AJAX request
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }

        [Route("/404")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult PageNotFound()
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession();
            return View("NotFound");
        }

        private async Task<List<RegionVM>> GetRegionsAsync()
        {
            const string cacheKey = "Regions:ViewModels";
            if (!_cache.TryGetValue(cacheKey, out List<RegionVM>? regions) || regions == null)
            {
                var regionsData = await _mediator.Send(new RegionQuery());
                regions = _mapper.Map<List<RegionVM>>(regionsData);

                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromHours(1)); // Set a suitable expiration time for your cache

                _cache.Set(cacheKey, regions, cacheOptions);
            }
            return regions;
        }

        private async Task<RegionVM?> GetSelectedRegionAsync()
        {
            var regions = await GetRegionsAsync();
            if (regions.Count == 0)
            {
                return null;
            }

            var selectedRegionId = HttpContext.Session.GetInt32("SelectedRegionId");
            var selectedRegionName = HttpContext.Session.GetString("SelectedRegionPage");
            var selectedRegion = selectedRegionId.HasValue
                ? regions.FirstOrDefault(x => x.Id == selectedRegionId.Value)
                : null;

            selectedRegion ??= regions.FirstOrDefault(x =>
                string.Equals(x.NameEn, selectedRegionName, StringComparison.OrdinalIgnoreCase));

            if (selectedRegion != null)
            {
                HttpContext.Session.SetString("SelectedRegionPage", selectedRegion.NameEn);
                HttpContext.Session.SetInt32("SelectedRegionId", selectedRegion.Id);
                return selectedRegion;
            }

            if (!string.IsNullOrWhiteSpace(selectedRegionName) || selectedRegionId.HasValue)
            {
                HttpContext.Session.Remove("SelectedRegionPage");
                HttpContext.Session.Remove("SelectedRegionId");
            }

            return regions.First();
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int orderNumber)
        {
            // Logic to remove the product from the cart
            var cart = HttpContext.Session.GetObjectFromJson<List<OrderSummary>>("CartSummaryList") ?? new List<OrderSummary>();
            cart.RemoveAll(c => c.OrderNumber == orderNumber);
            HttpContext.Session.SetObjectAsJson("CartSummaryList", cart);

            return Json(new { success = true }); // Respond with success for the AJAX request
        }

        public async Task<IActionResult> Index()
        {
            var VisibilityFeedback = await _mediator.Send(new GetIsShowFeedbackQuery());
            var VisibilityFeedbackVM = _mapper.Map<List<VisibilityFeedbackVM>>(VisibilityFeedback);
            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No regions are available.");
            }

            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag

            var categories = await _mediator.Send(new CategoriesQuery());
            var categoriesVM = _mapper.Map<List<CategoryVM>>(categories);



            var sizes = await _mediator.Send(new SizeQuery());
            var sizesVM = _mapper.Map<List<SizeVM>>(sizes);
            ViewBag.Sizes = sizesVM;

            var regions = await _mediator.Send(new RegionQuery());
            var regionsVM = _mapper.Map<List<RegionVM>>(regions);
            ViewBag.Regions = regionsVM;
            var products = await _mediator.Send(new ProductQuery());
            products = products.Where(x => !x.IsHide).ToList();

            var productsVM = _mapper.Map<List<ProductVMHome>>(products);
            ViewBag.Products = productsVM;
            ViewBag.ProductCategory = categoriesVM;
            ViewBag.VisibilityFeedback = VisibilityFeedbackVM;

            ViewBag.CartSummaryList = GetCartSummaryFromSession(selectedRegion.NameEn);

            return View();
        }

        public async Task<IActionResult> ContactUs()
        {
            var products = await _mediator.Send(new ProductQuery());
            products = products.Where(x => !x.IsHide).ToList();

            var productsVM = _mapper.Map<List<ProductVMHome>>(products);
            ViewBag.Products = productsVM;
            var regions = await _mediator.Send(new RegionQuery());
            var regionsVM = _mapper.Map<List<RegionVM>>(regions);
            ViewBag.Regions = regionsVM;

            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No regions are available.");
            }

            ViewBag.CartSummaryList = GetCartSummaryFromSession(selectedRegion.NameEn);
            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ContactUs(ContactUsVM contactUsVM)
        {
            var products = await _mediator.Send(new ProductQuery());
            ViewBag.Products = _mapper.Map<List<ProductVMHome>>(products.Where(x => !x.IsHide).ToList());

            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No regions are available.");
            }

            ViewBag.CartSummaryList = GetCartSummaryFromSession(selectedRegion.NameEn);

            var regions = await _mediator.Send(new RegionQuery());
            var regionsVM = _mapper.Map<List<RegionVM>>(regions);
            ViewBag.Regions = regionsVM;

            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag

            if (ModelState.IsValid)
            {
                try
                {
                    var contactUsDto = _mapper.Map<AddContactUsCommand>(contactUsVM);
                    var result = await _mediator.Send(contactUsDto);

                    TempData["SuccessMessage"] = "Your message has been sent successfully!";
                    return RedirectToAction("ContactUs", "Home");
                }
                catch (Exception)
                {
                    TempData["ErrorMessage"] = "There was an error processing your request. Please try again.";
                    return View(contactUsVM);
                }
            }
            return View(contactUsVM);
        }

        public async Task<IActionResult> Store()
        {
            var products = await _mediator.Send(new ProductQuery());
            products = products.Where(x => !x.IsHide).ToList();

            var productsVM = _mapper.Map<List<ProductVMHome>>(products);

            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No regions are available.");
            }

            ViewBag.Products = productsVM;
            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag

            ViewBag.Regions = await GetRegionsAsync();
            ViewBag.CartSummaryList = GetCartSummaryFromSession(selectedRegion.NameEn);

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> GetFilteredBottleImages(int productId, int sizeId, int? lidId, int? colorId)
        {
            try
            {
                var products = await _mediator.Send(new ProductQuery());
                products = products.Where(x => !x.IsHide).ToList();

                var productsVM = _mapper.Map<List<ProductVMHome>>(products);
                ViewBag.Products = productsVM;
                // Call the handler to get filtered images
                var filteredImages = await _mediator.Send(new GetFilteredBottleImagesQuery
                {
                    SizeId = sizeId,
                    LidId = lidId,
                    ColorId = colorId
                });

                // If no filtered images are found, return the default product images
                if (filteredImages == null || !filteredImages.Any())
                {
                    var product = await _mediator.Send(new ProductDetailsQuery(productId));
                    var defaultImages = product.ImageUrls.Select(imgUrl => new BottleImgDto
                    {
                        ImgUrlFront = imgUrl
                    }).ToList();

                    return Ok(defaultImages);
                }

                return Ok(filteredImages);
            }
            catch (Exception ex)
            {
                // Log the error and return a 500 status code
                return StatusCode(500, ex.Message);
            }
        }
        public async Task<IActionResult> Buy(int id)
        {
            if (!ModelState.IsValid || id <= 0)
            {
                return NotFound();
            }

            var product = await _mediator.Send(new ProductDetailsQuery(id));
            if (product == null)
            {
                return NotFound();
            }

            var products = await _mediator.Send(new ProductQuery());
            products = products.Where(x => !x.IsHide).ToList();

            var productsVM = _mapper.Map<List<ProductVMHome>>(products);
            ViewBag.Products = productsVM;

            var categories = await _mediator.Send(new CategoriesQuery());
            var categoriesVM = _mapper.Map<List<CategoryVM>>(categories);

            var regions = await _mediator.Send(new RegionQuery());
            var regionsVM = _mapper.Map<List<RegionVM>>(regions);
            ViewBag.Regions = regionsVM;

            var productVM = _mapper.Map<ProductVM>(product);

            var Lids = await _mediator.Send(new LidsQuery());
            var LidsVM = _mapper.Map<List<LidsVM>>(Lids);
            ViewBag.Lids = LidsVM;


            var sizes = await _mediator.Send(new SizeQuery());
            var sizesVM = _mapper.Map<List<SizeVM>>(sizes);
            ViewBag.Sizes = sizesVM;

            var colors = await _mediator.Send(new GetColorQuery());
            var colorsVM = _mapper.Map<List<ColorVM>>(colors);

            ViewBag.Product = productVM;
            ViewBag.Colors = colorsVM;
            ViewBag.ProductCategory = categoriesVM;
            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No regions are available.");
            }

            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag
            ViewBag.CartSummaryList = GetCartSummaryFromSession(selectedRegion.NameEn);

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> GetColorAvailability(int colorId)
        {
            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return BadRequest("No regions are available.");
            }

            var list = await _mediator.Send(new GetOptionStockByColorQuery(colorId, selectedRegion.Id));
            return Ok(list.Select(x => new { sizeId = x.SizeId, stockQty = x.StockQty }));
        }
        [HttpGet]
        public async Task<IActionResult> GetAvailableColorsForSize(int sizeId)
        {
            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return BadRequest("No regions are available.");
            }

            var colorIds = await _mediator.Send(new GetAvailableColorsForSizeQuery(sizeId, selectedRegion.Id));
            return Ok(colorIds);
        }
        [HttpGet]
        public async Task<IActionResult> CheckOptionStock(int colorId, int sizeId, int quantity)
        {
            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null) return BadRequest("No regions are available.");

            var res = await _mediator.Send(new GetAvailableQtyQuery(colorId, sizeId, selectedRegion.Id));
            return Ok(new { availableQty = res.AvailableQty, ok = res.AvailableQty >= quantity });
        }

        // IMPORTANT: call this inside your order pipeline (server-side), not from the browser.
        // It ensures atomic reservation as you create the order.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReserveOptionStock(int colorId, int sizeId, int quantity)
        {
            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null) return BadRequest("No regions are available.");
            if (quantity <= 0) return BadRequest("Invalid quantity.");

            var ok = await _mediator.Send(new DecreaseOptionStockCommand(colorId, sizeId, selectedRegion.Id, quantity));
            if (!ok) return Conflict(new { message = "Insufficient stock." });

            return Ok(new { success = true });
        }


        [HttpPost]
        public async Task<IActionResult> OrderRequest([FromForm] OrderDetails orderDetails)
        {
            if (!string.IsNullOrEmpty(orderDetails.FontFamily))
            {
                orderDetails.IsCustomize = true;
                orderDetails.Quantity = 1;
                var products = await _mediator.Send(new ProductQuery());
                orderDetails.ProductId = products.FirstOrDefault(x => !x.IsHide).Id;
            }
            if (orderDetails.Quantity <= 0)
            {
                return BadRequest(new { success = false, message = "Quantity must be greater than zero." });
            }

            HttpContext.Session.SetString("OrderDetails", JsonConvert.SerializeObject(orderDetails));

            return Json(new { success = true }); // Respond with success for the AJAX request
        }

        [HttpPost]
        public IActionResult SubOrderRequest([FromForm] SubOrderDetails subOrderDetails)
        {
            if (subOrderDetails.Quantity <= 0)
            {
                return BadRequest(new { success = false, message = "Quantity must be greater than zero." });
            }

            HttpContext.Session.SetString("SubOrderDetails", JsonConvert.SerializeObject(subOrderDetails));
            return Json(new { success = true }); // Respond with success for the AJAX request
        }

        [HttpGet]
        public async Task<IActionResult> order(string Details)
        {
            if ((Details != "OrderDetails" && Details != "SubOrderDetails") ||
                string.IsNullOrWhiteSpace(HttpContext.Session.GetString(Details)))
            {
                return RedirectToAction(nameof(Store));
            }

            var products = await _mediator.Send(new ProductQuery());
            products = products.Where(x => !x.IsHide).ToList();

            var productsVM = _mapper.Map<List<ProductVMHome>>(products);
            ViewBag.Products = productsVM;
            var colors = await _mediator.Send(new GetColorQuery());
            var colorsVM = _mapper.Map<List<ColorVM>>(colors);
            ViewBag.Colors = colorsVM;

            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No regions are available.");
            }

            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag

            var regions = await _mediator.Send(new RegionQuery());
            var regionsVM = _mapper.Map<List<RegionVM>>(regions);
            ViewBag.Regions = regionsVM;

            if (Details == "SubOrderDetails")
            {
                var SubOrderDetailsJson = HttpContext.Session.GetString("SubOrderDetails");
                var SubOrderDetails = SubOrderDetailsJson != null ? JsonConvert.DeserializeObject<SubOrderDetails>(SubOrderDetailsJson) : null;
                if (SubOrderDetails == null)
                {
                    return RedirectToAction(nameof(Store));
                }

                // Fetch payment options and map to ViewModel
                var payments = await _mediator.Send(new PaymentQuery());
                var paymentsVM = _mapper.Map<List<deliveryFee>>(payments);
                ViewBag.Payments = paymentsVM.FirstOrDefault(x => x.NameEn == "Delivery Fee" || x.NameAr == "رسوم التوصيل");

                var orderSummary = await calculateOrder.SubOrderSummaryDetails(SubOrderDetails, ViewBag.SelectedRegionPage);
                ViewBag.OrderSummary = orderSummary; // Pass OrderSummary to the view
            }

            if (Details == "OrderDetails")
            {
                var orderDetailsJson = HttpContext.Session.GetString("OrderDetails");
                var orderDetails = orderDetailsJson != null ? JsonConvert.DeserializeObject<OrderDetails>(orderDetailsJson) : null;
                if (orderDetails == null)
                {
                    return RedirectToAction(nameof(Store));
                }

                // Fetch payment options and map to ViewModel
                var payments = await _mediator.Send(new PaymentQuery());
                var paymentsVM = _mapper.Map<List<deliveryFee>>(payments);
                ViewBag.Payments = paymentsVM.FirstOrDefault(x => x.NameEn == "Delivery Fee" || x.NameAr == "رسوم التوصيل");

                ViewBag.SelectedColorId = orderDetails?.ColorId;
                var color = await _mediator.Send(new GetProductColorByIdQuery(orderDetails.ColorId));
                ViewBag.ColorName = ViewBag.SelectedLanguage == "ar" ? color.NameEn : color.NameAr;
                if (orderDetails.IsCustomize)
                {
                    var CustomizationFees = await _mediator.Send(new CustomizationFeesQuery());
                    var CustomizationFeesVM = _mapper.Map<CustomizationFeesVM>(CustomizationFees);
                    ViewBag.CustomizationFees = CustomizationFeesVM;
                }
                var orderSummary = await calculateOrder.NormalOrderSummaryDetails(orderDetails, ViewBag.SelectedRegionPage);
                ViewBag.OrderSummary = orderSummary; // Pass OrderSummary to the view
            }

            ViewBag.CartSummaryList = GetCartSummaryFromSession(selectedRegion.NameEn);
            ViewBag.Details = Details;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> order(OrderRequest orderRequest)
        {
            if ((orderRequest.Details != "OrderDetails" && orderRequest.Details != "SubOrderDetails") ||
                string.IsNullOrWhiteSpace(HttpContext.Session.GetString(orderRequest.Details)))
            {
                return RedirectToAction(nameof(Store));
            }

            var availableProducts = await _mediator.Send(new ProductQuery());
            ViewBag.Products = _mapper.Map<List<ProductVMHome>>(availableProducts.Where(x => !x.IsHide).ToList());

            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No regions are available.");
            }

            // Set ViewBag data similar to the GET request
            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag

            // Fetch color options
            var colors = await _mediator.Send(new GetColorQuery());
            var colorsVM = _mapper.Map<List<ColorVM>>(colors);
            ViewBag.Colors = colorsVM;

            // Fetch regions
            var regions = await _mediator.Send(new RegionQuery());
            var regionsVM = _mapper.Map<List<RegionVM>>(regions);
            ViewBag.Regions = regionsVM;
            orderRequest.Region = selectedRegion.NameEn;
            orderRequest.RegionId = selectedRegion.Id;
            // If Details is "SubOrderDetails", set SubOrderDetails and OrderSummary
            if (orderRequest.Details == "SubOrderDetails")
            {
                var SubOrderDetailsJson = HttpContext.Session.GetString("SubOrderDetails");
                var SubOrderDetails = SubOrderDetailsJson != null ? JsonConvert.DeserializeObject<SubOrderDetails>(SubOrderDetailsJson) : null;
                if (SubOrderDetails == null)
                {
                    return RedirectToAction(nameof(Store));
                }

                // Fetch payment options
                var payments = await _mediator.Send(new PaymentQuery());
                var paymentsVM = _mapper.Map<List<deliveryFee>>(payments);
                ViewBag.Payments = paymentsVM.FirstOrDefault(x => x.NameEn == "Delivery Fee" || x.NameAr == "رسوم التوصيل");

                // Calculate order summary and pass it to the view
                var orderSummary = await calculateOrder.SubOrderSummaryDetails(SubOrderDetails, ViewBag.SelectedRegionPage);
                ViewBag.OrderSummary = orderSummary;
            }

            // If Details is "OrderDetails", set OrderDetails and OrderSummary
            if (orderRequest.Details == "OrderDetails")
            {
                var orderDetailsJson = HttpContext.Session.GetString("OrderDetails");
                var orderDetails = orderDetailsJson != null ? JsonConvert.DeserializeObject<OrderDetails>(orderDetailsJson) : null;
                if (orderDetails == null)
                {
                    return RedirectToAction(nameof(Store));
                }
                orderRequest.IsCustomize = orderDetails.IsCustomize;
                // Fetch payment options
                var payments = await _mediator.Send(new PaymentQuery());
                var paymentsVM = _mapper.Map<List<deliveryFee>>(payments);
                ViewBag.Payments = paymentsVM.FirstOrDefault(x => x.NameEn == "Delivery Fee" || x.NameAr == "رسوم التوصيل");

                if (orderDetails.IsCustomize)
                {
                    var CustomizationFees = await _mediator.Send(new CustomizationFeesQuery());
                    var CustomizationFeesVM = _mapper.Map<CustomizationFeesVM>(CustomizationFees);
                    ViewBag.CustomizationFees = CustomizationFeesVM;
                }

                ViewBag.SelectedColorId = orderDetails?.ColorId;

                // Calculate order summary and pass it to the view
                var orderSummary = await calculateOrder.NormalOrderSummaryDetails(orderDetails, ViewBag.SelectedRegionPage);
                ViewBag.OrderSummary = orderSummary;
            }

            ViewBag.Details = orderRequest.Details;
            // Set cart summary from session

            ViewBag.CartSummaryList = GetCartSummaryFromSession(ViewBag.SelectedRegionPage);

            if (!ModelState.IsValid)
            {
                // Return the view with validation errors.
                return View(orderRequest);
            }

            var summary = (OrderSummary)ViewBag.OrderSummary;
            if (summary.Quantity <= 0)
            {
                return RedirectToAction(nameof(Store));
            }

            var cartOrder = new cartCommand
            {
                PaymentId = summary.PaymentId,
                Quantity = summary.Quantity,
                SizeId = summary.SizeId,
                ColorId = summary.ColorId,
                TotalPrice = summary.Total,
                Shipping = summary.deliveryFee,
                ProductId = summary.ProductId,
                ProductPrice = summary.ProductPrice,
                LidName = summary.LidName ?? string.Empty,
                LidId = summary.LidId,
                LidPrice = summary.LidPrice,
                Text = summary.Text,
                IsCustomize = summary.IsCustomize,
                FontFamily = summary.FontFamily,
                CustomizationFees = summary.IsCustomize ? summary.CustomizationFees : null
            };

            var OrderDto = _mapper.Map<OrderDto>(orderRequest);
            // A zero discount keeps invoices on the saved totals path.
            OrderDto.BlackFridayDiscount = 0m;
            OrderDto.carts = new List<cartCommand> { cartOrder };

            var result = await _mediator.Send(OrderDto);
            if (orderRequest.IsOnlinePayment)
            {
                // Skip the InvoiceCommand for now and hand off to PaymentController
                return RedirectToAction(
                    actionName: "Payment",
                    controllerName: "Payment",
                    routeValues: new { orderId = result });
            }
            if (cartOrder.IsCustomize)
            {
                await _mediator.Send(new DecreaseStockByKeysCommand(cartOrder.SizeId, cartOrder.ColorId, cartOrder.LidId, orderRequest.RegionId, cartOrder.Quantity /* or 1 */));
            }
            else
            {
                await _mediator.Send(new DecreaseOptionStockCommand(cartOrder.ColorId, cartOrder.SizeId, orderRequest.RegionId, cartOrder.Quantity));
            }
            await _mediator.Send(new InvoiceCommand() { OrderId = result });
            var products = await _mediator.Send(new ProductQuery());
            products = products.Where(x => !x.IsHide).ToList();

            var productsVM = _mapper.Map<List<ProductVMHome>>(products);
            ViewBag.Products = productsVM;
            ViewBag.OrderSuccessMessage = "Your order has been placed successfully!";

            return View();
        }
        public async Task<IActionResult> Feedback()
        {
            var categories = await _mediator.Send(new CategoriesQuery());
            var categoriesVM = _mapper.Map<List<CategoryVM>>(categories);

            var regions = await _mediator.Send(new RegionQuery());
            var regionsVM = _mapper.Map<List<RegionVM>>(regions);
            ViewBag.Regions = regionsVM;

            var products = await _mediator.Send(new ProductQuery());

            // Filter products that are not hidden and get the first one (or null)
            var product = products.Where(x => !x.IsHide).FirstOrDefault();

            // Map the single product to ProductVMHome
            var productVM = _mapper.Map<ProductVMHome>(product);

            // Assign the mapped product to ViewBag.Product
            ViewBag.Product = productVM;

            var Lids = await _mediator.Send(new LidsQuery());
            var LidsVM = _mapper.Map<List<LidsVM>>(Lids);
            ViewBag.Lids = LidsVM;


            var sizes = await _mediator.Send(new SizeQuery());
            var sizesVM = _mapper.Map<List<SizeVM>>(sizes);
            ViewBag.Sizes = sizesVM;

            var colors = await _mediator.Send(new GetColorQuery());
            var colorsVM = _mapper.Map<List<ColorVM>>(colors);

            products = products.Where(x => !x.IsHide).ToList();

            var productsVM = _mapper.Map<List<ProductVMHome>>(products);
            ViewBag.Products = productsVM;

            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No regions are available.");
            }

            ViewBag.Colors = colorsVM;
            ViewBag.ProductCategory = categoriesVM;
            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag
            ViewBag.CartSummaryList = GetCartSummaryFromSession(selectedRegion.NameEn);
            return View();
        }
        private List<OrderSummary> GetCartSummaryFromSession(string region)
        {
            // Retrieve the cart summary list from session
            var cartSummaryList = HttpContext.Session.GetObjectFromJson<List<OrderSummary>>("CartSummaryList") ?? new List<OrderSummary>();

            // Filter the list based on the specified region
            return cartSummaryList.Where(order => order.Region == region).ToList();
        }

        private (List<OrderSummary> Items, CheckoutPrice Price) LoadCartCheckout(string region, deliveryFee? payment)
        {
            var items = GetCartSummaryFromSession(region);
            var delivery = region == "Jordan" ? payment?.PriceJOR : payment?.PriceUAE;
            var price = CheckoutPrice.ForCart(items, region, delivery);
            ViewBag.CartSummaryList = items;
            ViewBag.CartPrice = price;
            return (items, price);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromForm] CartItem cartItem, string Details)
        {
            if (cartItem.Quantity <= 0)
            {
                return BadRequest(new { success = false, message = "Quantity must be greater than zero." });
            }

            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    success = false,
                    message = "No regions are available."
                });
            }

            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag

            // Create a list to hold cart summaries if it doesn't exist in session
            var cartSummaryList = HttpContext.Session.GetObjectFromJson<List<OrderSummary>>("CartSummaryList") ?? new List<OrderSummary>();

            if (Details == "OrderDetails")
            {
                // Generate a random OrderNumber for this request
                var orderNumber = GenerateRandomOrderNumber();

                var orderDetails = new OrderDetails
                {
                    ColorId = cartItem.ColorId,
                    Quantity = cartItem.Quantity,
                    SizeId = cartItem.SizeId,
                    ProductId = cartItem.ProductId,
                    LidId = cartItem.LidId
                };

                var cartSummary = await calculateOrder.NormalOrderSummaryDetails(orderDetails, selectedRegion.NameEn);
                cartSummary.OrderNumber = orderNumber;
                cartSummaryList.Add(cartSummary);
            }

            if (Details == "SubOrderDetails")
            {
                // Generate a random OrderNumber for this request
                var orderNumber = GenerateRandomOrderNumber();

                var subOrderDetails = new SubOrderDetails
                {
                    Quantity = cartItem.Quantity,
                    ProductId = cartItem.ProductId
                };

                var cartSummary = await calculateOrder.SubOrderSummaryDetails(subOrderDetails, selectedRegion.NameEn);
                cartSummary.OrderNumber = orderNumber;
                cartSummaryList.Add(cartSummary);
            }

            // Save the updated list back to session
            HttpContext.Session.SetObjectAsJson("CartSummaryList", cartSummaryList);

            return Json(new { success = true });
        }

        // Helper method to generate a random OrderNumber
        private int GenerateRandomOrderNumber()
        {
            var random = new Random();
            return random.Next(100000, 999999); // Generate a 6-digit random number
        }

        public async Task<IActionResult> BuyCartAsync()
        {
            var colors = await _mediator.Send(new GetColorQuery());
            var colorsVM = _mapper.Map<List<ColorVM>>(colors);
            ViewBag.Colors = colorsVM;

            var payments = await _mediator.Send(new PaymentQuery());
            var paymentsVM = _mapper.Map<List<deliveryFee>>(payments);
            ViewBag.Payments = paymentsVM.FirstOrDefault(x => x.NameEn == "Delivery Fee" || x.NameAr == "رسوم التوصيل");

            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No regions are available.");
            }

            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag

            ViewBag.Regions = await GetRegionsAsync();
            var products = await _mediator.Send(new ProductQuery());
            products = products.Where(x => !x.IsHide).ToList();

            var productsVM = _mapper.Map<List<ProductVMHome>>(products);
            ViewBag.Products = productsVM;
            LoadCartCheckout(selectedRegion.NameEn, ViewBag.Payments as deliveryFee);

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BuyCart(CartsOrder cartsOrder)
        {
            var colors = await _mediator.Send(new GetColorQuery());
            var colorsVM = _mapper.Map<List<ColorVM>>(colors);
            ViewBag.Colors = colorsVM;
            var products = await _mediator.Send(new ProductQuery());
            products = products.Where(x => !x.IsHide).ToList();

            var productsVM = _mapper.Map<List<ProductVMHome>>(products);
            ViewBag.Products = productsVM;
            var payments = await _mediator.Send(new PaymentQuery());
            var paymentsVM = _mapper.Map<List<deliveryFee>>(payments);
            ViewBag.Payments = paymentsVM.FirstOrDefault(x => x.NameEn == "Delivery Fee" || x.NameAr == "رسوم التوصيل");

            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No regions are available.");
            }

            ViewBag.Regions = await GetRegionsAsync();
            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag

            var payment = ViewBag.Payments as deliveryFee;
            var (cartSummaryList, price) = LoadCartCheckout(selectedRegion.NameEn, payment);

            if (cartSummaryList.Count == 0 || cartSummaryList.Any(item => item.Quantity <= 0))
            {
                return RedirectToAction(nameof(Store));
            }

            if (!ModelState.IsValid)
            {
                return View(cartsOrder);
            }

            var OrderDto = _mapper.Map<OrderDto>(cartsOrder);
            var carts = new List<cartCommand>();
            // Allocate the rounded order total to lines and charge delivery on the first line only.
            decimal subtotal = 0m;
            decimal previousTotal = 0m;
            foreach (var item in cartSummaryList)
            {
                subtotal += item.SubTotal;
                var totalSoFar = price.TotalFor(subtotal);
                carts.Add(new cartCommand
                {
                    PaymentId = payment?.Id ?? item.PaymentId,
                    Quantity = item.Quantity,
                    SizeId = item.SizeId,
                    ColorId = item.ColorId,
                    TotalPrice = totalSoFar - previousTotal,
                    Shipping = carts.Count == 0 ? price.Delivery : 0m,
                    ProductId = (int)item.Product.Id,
                    ProductPrice = item.ProductPrice,
                    LidName = item.LidName ?? string.Empty,
                    LidId = item.LidId,
                    LidPrice = item.LidPrice,
                });
                previousTotal = totalSoFar;
            }

            OrderDto.carts = carts;
            OrderDto.Region = selectedRegion.NameEn;
            // A zero discount keeps invoices on the saved totals path.
            OrderDto.BlackFridayDiscount = 0m;
            var result = await _mediator.Send(OrderDto);

            if (result > 0)
            {
                if (cartsOrder.IsOnlinePayment)
                {
                    // Skip the InvoiceCommand for now and hand off to PaymentController
                    return RedirectToAction(
                        actionName: "Payment",
                        controllerName: "Payment",
                        routeValues: new { orderId = result });
                }
                await _mediator.Send(new InvoiceCommand() { OrderId = result });
                ViewBag.OrderSuccessMessage = "Your order has been placed successfully!";

                var cartSession = HttpContext.Session.GetObjectFromJson<List<OrderSummary>>("CartSummaryList") ?? new List<OrderSummary>();
                // Remove all items from the cart
                cartSession.Clear();
                HttpContext.Session.SetObjectAsJson("CartSummaryList", cartSession);

                ViewBag.ShowSweetAlert = "Your order has been placed successfully and sent to your email"; // Set this based on your condition
                return View();
            }
            else
            {
                ViewBag.ShowSweetAlert = "Failed to place the order. Please try again."; // Set this based on your condition
                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddFeedback([FromBody] AddFeedbackCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors if the model state is invalid
            }

            var feedbackId = await _mediator.Send(command); // Send the command to the handler

            return Ok(new { FeedbackId = feedbackId }); // Return the created feedback ID
        }

        public async Task<IActionResult> DesignEditor()
        {
            var products = await _mediator.Send(new ProductQuery());
            products = products.Where(x => !x.IsHide).ToList();

            var productsVM = _mapper.Map<List<ProductVMHome>>(products);
            ViewBag.Products = productsVM;
            var colors = await _mediator.Send(new GetColorQuery());
            var colorsVM = _mapper.Map<List<ColorVM>>(colors);
            ViewBag.Colors = colorsVM;
            var lids = await _mediator.Send(new LidsQuery());
            var lidsVM = _mapper.Map<List<LidsVM>>(lids);
            ViewBag.Lids = lidsVM;
            var sizes = await _mediator.Send(new SizeQuery());
            var sizesVM = _mapper.Map<List<SizeVM>>(sizes);
            ViewBag.Sizes = sizesVM;
            var Lids = await _mediator.Send(new LidsQuery());
            var LidsVM = _mapper.Map<List<LidsVM>>(Lids);
            ViewBag.Lids = LidsVM;
            var regions = await _mediator.Send(new RegionQuery());
            var regionsVM = _mapper.Map<List<RegionVM>>(regions);
            ViewBag.Regions = regionsVM;

            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No regions are available.");
            }

            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedRegionId = selectedRegion.Id;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag
            ViewBag.CartSummaryList = GetCartSummaryFromSession(selectedRegion.NameEn);
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> GetAvailabilityMatrix(int regionId)
        {
            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return BadRequest("No regions are available.");
            }

            regionId = selectedRegion.Id;

            // 1) Run MediatR — this gives all size/color/lid combinations (no filtering)
            var matrix = await _mediator.Send(new GetAvailabilityMatrixQuery(regionId));

            // 2) Determine allowed LidIds per region
            List<int> allowedLidIds = selectedRegion.NameEn switch
            {
                "Jordan" => new List<int> { 2, 3, 4, 5, 6, 7 },
                "United Arab Emirates" => new List<int> { 3, 4 },
                _ => new List<int>()                     // Default (no filtering)
            };

            // 3) Apply filtering without touching stock availability logic
            var filteredMatrix = matrix
                .Where(x => allowedLidIds.Contains(x.LidId))
                .ToList();

            return Ok(filteredMatrix);
        }


        public async Task<IActionResult> GetBottleWithStock(int sizeId, int colorId, int lidId)
        {
            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return BadRequest("No regions are available.");
            }

            var regionId = selectedRegion.Id;

            // 0 = wildcard for partial selection
            var isPartial = (colorId == 0 || lidId == 0);

            if (isPartial)
            {
                // Pull everything ONCE via Mediatr, then filter in-memory
                var allBottleImgs = await _mediator.Send(new GetAllBottleImgQuery());

                // Must have size
                var candidates = allBottleImgs.Where(b => b.SizeId == sizeId);

                // If color is chosen, constrain by color
                if (colorId != 0)
                    candidates = candidates.Where(b => b.ColorId == colorId);

                // If lid is chosen, constrain by lid
                if (lidId != 0)
                    candidates = candidates.Where(b => b.LidId == lidId);

                // Choose a "best" preview:
                // 1) prefer entries that have a back image,
                // 2) then prefer ones that also have a front image
                // (adjust the tie-breakers if you have other priorities)
                var bottle = candidates
                    .OrderByDescending(b => !string.IsNullOrWhiteSpace(b.ImgUrlBack))
                    .ThenByDescending(b => !string.IsNullOrWhiteSpace(b.ImgUrlFront))
                    .FirstOrDefault();

                if (bottle == null)
                {
                    return Ok(new
                    {
                        partial = true,
                        found = false,
                        stockQty = 0,
                        imgUrlFront = (string?)null,
                        imgUrlBack = (string?)null
                    });
                }

                // Preview only: images without stock (stock is determined only when all 3 are chosen)
                return Ok(new
                {
                    partial = true,
                    found = false,
                    stockQty = 0,
                    imgUrlFront = bottle.ImgUrlFront,
                    imgUrlBack = bottle.ImgUrlBack
                });
            }

            // Full selection path (keep your existing MediatR handler as-is)
            var variant = await _mediator.Send(new GetVariantByKeysAndRegionQuery(sizeId, colorId, lidId, regionId));

            if (variant == null)
            {
                return Ok(new
                {
                    partial = false,
                    found = false,
                    stockQty = 0,
                    imgUrlFront = (string?)null,
                    imgUrlBack = (string?)null
                });
            }

            return Ok(new
            {
                partial = false,
                found = true,
                stockQty = variant.StockQty,
                imgUrlFront = variant.ImgUrlFront,
                imgUrlBack = variant.ImgUrlBack
            });
        }

        public async Task<IActionResult> GetFilteredBottleImg(int sizeId, int colorId, int lidId)
        {
            var query = new filteredBottleImgCustomizeQuery
            {
                SizeId = sizeId,
                ColorId = colorId,
                LidId = lidId
            };

            var result = await _mediator.Send(query);

            if (result == null)
            {
                return NotFound();
            }
            // this is test 
            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetBottlePreview(int? sizeId, int? colorId, int? lidId)
        {
            var dto = await _mediator.Send(new GetBottlePreviewQuery(sizeId, colorId, lidId));
            if (dto == null)
            {
                // 200 with empty payload so UI can gracefully fallback
                return Ok(new { found = false, imgUrlFront = (string?)null, imgUrlBack = (string?)null });
            }
            return Ok(new { found = true, imgUrlFront = dto.ImgUrlFront, imgUrlBack = dto.ImgUrlBack });
        }

        public async Task<IActionResult> Help()
        {
            var colors = await _mediator.Send(new GetColorQuery());
            var colorsVM = _mapper.Map<List<ColorVM>>(colors);
            ViewBag.Colors = colorsVM;
            var lids = await _mediator.Send(new LidsQuery());
            var lidsVM = _mapper.Map<List<LidsVM>>(lids);
            ViewBag.Lids = lidsVM;
            var sizes = await _mediator.Send(new SizeQuery());
            var sizesVM = _mapper.Map<List<SizeVM>>(sizes);
            ViewBag.Sizes = sizesVM;
            var Lids = await _mediator.Send(new LidsQuery());
            var LidsVM = _mapper.Map<List<LidsVM>>(Lids);
            ViewBag.Lids = LidsVM;
            var regions = await _mediator.Send(new RegionQuery());
            var regionsVM = _mapper.Map<List<RegionVM>>(regions);
            ViewBag.Regions = regionsVM;
            var products = await _mediator.Send(new ProductQuery());
            products = products.Where(x => !x.IsHide).ToList();
            var productsVM = _mapper.Map<List<ProductVMHome>>(products);
            ViewBag.Products = productsVM;

            var selectedRegion = await GetSelectedRegionAsync();
            if (selectedRegion == null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, "No regions are available.");
            }

            ViewBag.SelectedRegionPage = selectedRegion.NameEn;
            ViewBag.SelectedLanguage = GetSelectedLanguageFromSession(); // Set the selected language in ViewBag
            ViewBag.CartSummaryList = GetCartSummaryFromSession(selectedRegion.NameEn);
            return View();
        }
    }
}
