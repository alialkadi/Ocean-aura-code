using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OceanaAura.Application.Features.Inventory.Commands;
using OceanaAura.Application.Features.Inventory.DTOs;
using OceanaAura.Application.Features.Inventory.Queries;
using OceanaAura.Application.Features.LookUp.Queries.GetAllRegions;
using OceanaAura.Application.Features.Product.Queries.Lids;
using OceanaAura.Application.Features.Product.Queries.NormalBuy.GetColors;
using OceanaAura.Application.Features.Product.Queries.NormalBuy.GetSize;

namespace OceanaAura.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomizeInventoryController : Controller
    {
        private readonly IMediator _mediator;
        public CustomizeInventoryController(IMediator mediator) => _mediator = mediator;

        // OceanaAura.Web.Controllers.CustomizeInventoryController
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var colors = await _mediator.Send(new GetColorQuery());
            var sizes = await _mediator.Send(new SizeQuery());
            var lids = await _mediator.Send(new LidsQuery());
            var regions = await _mediator.Send(new RegionQuery());  // NEW

            ViewBag.Colors = colors;
            ViewBag.Sizes = sizes;
            ViewBag.Lids = lids;
            ViewBag.Regions = regions;  // each has Id, Name / (NameAr, NameEn)
            return View();
        }

        // GET /CustomizeInventory/GetVariant?sizeId=&colorId=&lidId=&regionId=
        [HttpGet]
        public async Task<IActionResult> GetVariant(int sizeId, int colorId, int lidId, int regionId)
        {
            var dto = await _mediator.Send(new GetVariantByKeysAndRegionQuery(sizeId, colorId, lidId, regionId));
            if (dto == null) return NotFound(new { message = "No bottle image mapping for this combination." });
            return Ok(dto);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> SetQuantity([FromBody] SetQtyVm vm)
        {
            var res = await _mediator.Send(new SetVariantCustomStockCommand(
                vm.SizeId, vm.ColorId, vm.LidId, vm.RegionId, vm.Quantity, vm.RowVersion
            ));
            return Ok(new { success = true, item = res });
        }


        [ValidateAntiForgeryToken]
        [HttpPut]
        public async Task<IActionResult> Adjust([FromBody] AdjustVm vm)
        {
            var res = await _mediator.Send(new AdjustVariantCustomizationStockCommand(vm.CustomizeInventoryId, vm.Delta));
            return Ok(new { success = true, item = res });
        }
    }
    public class SetQtyVm
    {
        public int SizeId { get; set; }
        public int ColorId { get; set; }
        public int LidId { get; set; }
        public int RegionId { get; set; }  // NEW
        public int Quantity { get; set; }
        public byte[]? RowVersion { get; set; }
    }

    public class AdjustVm
    {
        public int CustomizeInventoryId { get; set; }
        public int Delta { get; set; }
    }

}

