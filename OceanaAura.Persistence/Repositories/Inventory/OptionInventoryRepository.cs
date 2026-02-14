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
    public class OptionInventoryRepository : IOptionInventoryRepository
    {
        private readonly OeanaAuraDbContext _db;
        public OptionInventoryRepository(OeanaAuraDbContext db) => _db = db;

        public Task<OptionInventory?> GetAsync(int colorId, int sizeId, int regionId, CancellationToken ct = default) =>
            _db.Set<OptionInventory>().FirstOrDefaultAsync(
                x => x.ColorId == colorId && x.SizeId == sizeId && x.RegionId == regionId && !x.IsDeleted, ct);

        public Task<OptionInventory?> GetByIdAsync(int id, CancellationToken ct = default) =>
            _db.Set<OptionInventory>().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

        public Task<List<OptionInventory>> ListByColorAsync(int colorId, int regionId, CancellationToken ct = default) =>
            _db.Set<OptionInventory>()
               .Where(x => x.ColorId == colorId && x.RegionId == regionId && !x.IsDeleted)
               .AsNoTracking().ToListAsync(ct);

        public Task<List<OptionInventory>> ListAllAsync(int? regionId = null, CancellationToken ct = default)
        {
            var q = _db.Set<OptionInventory>().Where(x => !x.IsDeleted);
            if (regionId.HasValue) q = q.Where(x => x.RegionId == regionId.Value);
            return q.AsNoTracking().ToListAsync(ct);
        }

        public async Task<OptionInventory> UpsertAsync(OptionInventory row, CancellationToken ct = default)
        {
            var existing = await GetAsync(row.ColorId, row.SizeId, row.RegionId, ct);
            if (existing == null)
            {
                row.StockQty = Math.Max(0, row.StockQty);
                _db.Set<OptionInventory>().Add(row);
                await _db.SaveChangesAsync(ct);
                return row;
            }
            existing.StockQty = Math.Max(0, row.StockQty);
            _db.Set<OptionInventory>().Update(existing);
            await _db.SaveChangesAsync(ct);
            return existing;
        }

        public async Task<int> SetStockAsync(int id, int stockQty, byte[]? rowVersion, CancellationToken ct = default)
        {
            var entity = await _db.Set<OptionInventory>().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
            if (entity == null) return 0;

            if (rowVersion != null && entity.RowVersion != null && !entity.RowVersion.SequenceEqual(rowVersion))
                return -1;

            entity.StockQty = Math.Max(0, stockQty);
            _db.Update(entity);
            return await _db.SaveChangesAsync(ct);
        }

        public Task<int> AdjustStockAsync(int id, int delta, int regionId, CancellationToken ct = default)
        {
            // Region guard is redundant if using Id, but included if you later target by composite key
            return _db.Database.ExecuteSqlInterpolatedAsync($@"
            UPDATE OptionInventories
            SET StockQty = CASE 
                WHEN StockQty + {delta} < 0 THEN 0
                ELSE StockQty + {delta}
            END
            WHERE Id = {id} AND RegionId = {regionId} AND IsDeleted = 0
        ", ct);
        }

        // OptionInventoryRepository.cs
        public Task<int> GetAvailableQtyAsync(int colorId, int sizeId, int regionId, CancellationToken ct = default)
        {
            return _db.Set<OptionInventory>()
                .Where(x => !x.IsDeleted &&
                            x.ColorId == colorId &&
                            x.SizeId == sizeId &&
                            x.RegionId == regionId)
                .Select(x => (int?)x.StockQty)
                .FirstOrDefaultAsync(ct)
                .ContinueWith(t => t.Result ?? 0, ct);
        }

        // Single SQL that checks AND decrements in one shot (race-safe)
        public async Task<bool> TryDecreaseAsync(int colorId, int sizeId, int regionId, int qty, CancellationToken ct = default)
        {
            if (qty <= 0) return true; // nothing to do

            var affected = await _db.Database.ExecuteSqlInterpolatedAsync($@"
        UPDATE OptionInventories
        SET StockQty = StockQty - {qty}
        WHERE IsDeleted = 0
          AND ColorId = {colorId}
          AND SizeId  = {sizeId}
          AND RegionId = {regionId}
          AND StockQty >= {qty};
    ", ct);

            return affected > 0; // success only if row updated
        }

    }

}
