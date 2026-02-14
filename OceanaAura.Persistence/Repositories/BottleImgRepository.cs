using Microsoft.EntityFrameworkCore;
using OceanaAura.Application.Persistence;
using OceanaAura.Application.Persistence.LookUp;
using OceanaAura.Domain.Entities;
using OceanaAura.Persistence.AppDbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Persistence.Repositories
{
    public class BottleImgRepository : GenericRepository<BottleImg>, IBottleImgRepository
    {
        private readonly OeanaAuraDbContext _appDbContext;
        public BottleImgRepository(OeanaAuraDbContext appDbContext) : base(appDbContext)
        {
            _appDbContext = appDbContext;
        }
        public async Task<BottleImg?> GetFilteredBottleImgPreviewAsync(
    int? sizeId, int? lidId, int? colorId, CancellationToken ct = default)
        {
            var q = _appDbContext.bottleImgs.AsQueryable(); // or whatever your DbSet is named

            if (sizeId.HasValue) q = q.Where(x => x.SizeId == sizeId.Value);
            if (lidId.HasValue) q = q.Where(x => x.LidId == lidId.Value);
            if (colorId.HasValue) q = q.Where(x => x.ColorId == colorId.Value);

            // Choose some deterministic ordering; tweak as you like
            // E.g., prefer latest created, or smallest size, etc.
            return await q
                .OrderBy(x => x.SizeId)
                .ThenBy(x => x.LidId)
                .ThenBy(x => x.ColorId)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<BottleImg> GetFilteredBottleImgAsync(int sizeId, int lidId, int colorId)
        {
            var filteredBottleImg = await _appDbContext.bottleImgs
                     .FirstOrDefaultAsync(b => b.SizeId == sizeId && b.LidId == lidId && b.ColorId == colorId);

            return filteredBottleImg;
        }

        
    }
}
