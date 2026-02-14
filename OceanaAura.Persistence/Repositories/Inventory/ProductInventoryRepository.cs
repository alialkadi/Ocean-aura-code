using Microsoft.EntityFrameworkCore;
using OceanaAura.Application.Persistence.Inventory;
using OceanaAura.Domain.Entities;
using OceanaAura.Persistence.AppDbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Persistence.Repositories.Inventory
{
    public class ProductInventoryRepository : IProductInventoryRepository
    {
        private readonly OeanaAuraDbContext _db;
        public ProductInventoryRepository(OeanaAuraDbContext db) => _db = db;
        public async Task<List<ProductVariantInventory>> GetBySizeWithStockAsync(int sizeId, CancellationToken ct = default)
        {
            return await _db.ProductVariantInventories
                .Where(v => v.SizeId == sizeId && !v.IsDeleted && v.StockQty > 0)
                .AsNoTracking()
                .ToListAsync(ct);
        }
        
        public async Task<ProductVariantInventory?> GetVariantAsync(int bottleId, int lidId, int colorId, int sizeId, CancellationToken ct = default)
            => await _db.ProductVariantInventories
                        .FirstOrDefaultAsync(x => x.BottleId == bottleId && x.ColorId == colorId && x.SizeId == sizeId && x.LidId == lidId &&!x.IsDeleted , ct);

        public async Task<ProductVariantInventory?> GetByIdAsync(int variantId, CancellationToken ct = default)
            => await _db.ProductVariantInventories.FirstOrDefaultAsync(x => x.Id == variantId && !x.IsDeleted, ct);

        public async Task<List<ProductVariantInventory>> GetByBottleAsync(int bottleId, CancellationToken ct = default)
            => await _db.ProductVariantInventories
                       .Where(x => x.BottleId == bottleId && !x.IsDeleted)
                       .AsNoTracking()
                       .ToListAsync(ct);

        public async Task<ProductVariantInventory> UpsertAsync(ProductVariantInventory variant, CancellationToken ct = default)
        {
            var existing = await GetVariantAsync(variant.BottleId, variant.LidId, variant.ColorId, variant.SizeId, ct);
            if (existing == null)
            {
                _db.ProductVariantInventories.Add(variant);
            }
            else
            {
                existing.StockQty = variant.StockQty;
                _db.ProductVariantInventories.Update(existing);
                variant = existing;
            }
            await _db.SaveChangesAsync(ct);
            return variant;
        }

        public async Task<int> SetStockAsync(int variantId, int stockQty, byte[]? rowVersion, CancellationToken ct = default)
        {
            var entity = await _db.ProductVariantInventories.FirstOrDefaultAsync(x => x.Id == variantId && !x.IsDeleted, ct);
            if (entity == null) return 0;

            if (rowVersion != null && entity.RowVersion != null && !entity.RowVersion.SequenceEqual(rowVersion))
                return -1; // concurrency fail

            entity.StockQty = Math.Max(0, stockQty);
            _db.ProductVariantInventories.Update(entity);
            return await _db.SaveChangesAsync(ct);
        }

        public async Task<int> AdjustStockAsync(int variantId, int delta, CancellationToken ct = default)
        {
            // Atomic SQL UPDATE to prevent negative stock
            var affected = await _db.Database.ExecuteSqlInterpolatedAsync($@"
                UPDATE ProductVariantInventories
                SET StockQty = StockQty + {delta}
                WHERE Id = {variantId} AND IsDeleted = 0 AND StockQty + {delta} >= 0
            ", ct);

            return affected; // 0 = failed (not enough stock or missing)
        }

        public Task<List<ProductVariantInventory>> GetAllAsync()
        {
            var all = _db.ProductVariantInventories.ToListAsync();
            return all;
                
        }
    }
}
