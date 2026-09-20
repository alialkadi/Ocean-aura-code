using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OceanaAura.Application.Features.BottleImg.Queries.GetBottleImgById;
using OceanaAura.Application.Features.Inventory.Commands;
using OceanaAura.Application.Features.Inventory.DTOs;
using OceanaAura.Application.Features.Inventory.Queries;
using OceanaAura.Application.Features.Product.Queries.GetProductDetails;
using OceanaAura.Application.Features.Product.Queries.Lids;
using OceanaAura.Application.Features.Product.Queries.NormalBuy.GetColors;
using OceanaAura.Application.Features.Product.Queries.NormalBuy.GetSize;
using OceanaAura.Web.Models.Inventory;

namespace OceanaAura.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BottleInventoryController : Controller
    {
        private readonly IMediator _mediator;

        public BottleInventoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int bottleId)
        {
            var bottle = await _mediator.Send(new GetBottleImgByIdQuery(bottleId));
            var inv = await _mediator.Send(new GetProductInventoryQuery(bottleId));
            var colors = await _mediator.Send(new GetColorQuery());
            var sizes = await _mediator.Send(new SizeQuery());

            var vm = new BottleInventoryVM
            {
                BottleId = bottleId,
                BottleBack = bottle.ImgUrlBack,
                BottleFront = bottle.ImgUrlFront
            };

            vm.Colors = colors.Select(c => new LookupVM { Id = c.Id, NameEn = c.NameEn, NameAr = c.NameAr, ImageURL = c.Img }).ToList();
            vm.Sizes = sizes.Select(s => new LookupVM { Id = s.Id, NameEn = s.NameEn, NameAr = s.NameAr, SizeId = s.SizeId }).ToList();

            var lids = await _mediator.Send(new LidsQuery()); // or your existing lids query
            vm.Lids = lids.Select(l => new LookupVM { Id = l.Id, NameEn = l.Name, NameAr = l.Name, ImageURL = l.ProductImages }).ToList();

            vm.Variants = (from v in inv
                           join c in vm.Colors on v.ColorId equals c.Id
                           join s in vm.Sizes on v.SizeId equals s.SizeId
                           join l in vm.Lids on v.LidId equals l.Id
                           select new VariantRowVM
                           {
                               VariantId = v.VariantId,
                               ColorId = v.ColorId,
                               ColorName = c.NameEn,
                               ColorImage = c.ImageURL,
                               SizeId = v.SizeId,
                               SizeName = s.NameEn,
                               LidId = v.LidId,
                               LidName = l.NameEn,
                               LidImage = l.ImageURL,
                               StockQty = v.StockQty
                           })
                           .OrderBy(x => x.ColorName).ThenBy(x => x.SizeName).ThenBy(x => x.LidName)
                           .ToList();


            return View(vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Add([FromForm] AddVariantDto dto, [FromForm] bool applyAllLids = false)
        {
            if (!applyAllLids)
            {
                var result = await _mediator.Send(new SetVariantStockCommand(dto.BottleId, dto.ColorId, dto.SizeId, dto.LidId, Math.Max(0, dto.StockQty)));
                return Ok(new { success = true, item = result });
            }

            // fan-out to all lids
            var lids = await _mediator.Send(new LidsQuery());
            foreach (var lid in lids)
            {
                await _mediator.Send(new SetVariantStockCommand(dto.BottleId, dto.ColorId, dto.SizeId, lid.Id, Math.Max(0, dto.StockQty)));
            }
            return Ok(new { success = true, message = "Applied to all lids." });
        }


        [ValidateAntiForgeryToken]
        [HttpPut]
        public async Task<IActionResult> Set([FromBody] SetVariantStockCommand dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(new { success = true, item = result, message = "Stock updated." });
        }

        [ValidateAntiForgeryToken]
        [HttpPut]
        public async Task<IActionResult> Adjust([FromBody] AdjustVariantStockCommand dto)
        {
            var result = await _mediator.Send(dto);
            return Ok(new { success = true, item = result, message = "Stock adjusted." });
        }

        // Optional: return pure JSON list (for DataTables)
        [HttpGet]
        public async Task<IActionResult> List(int bottleId)
        {
            var inv = await _mediator.Send(new GetProductInventoryQuery(bottleId));
            return Ok(new { data = inv });
        }
    }
}
