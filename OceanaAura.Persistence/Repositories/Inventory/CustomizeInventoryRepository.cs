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
    public class CustomizeInventoryRepository : ICustomizeInventoryRepository
    {
        private readonly OeanaAuraDbContext _db;
        public CustomizeInventoryRepository(OeanaAuraDbContext db) => _db = db;

        public Task<CustomizeInventory?> GetByIdAsync(int id, CancellationToken ct = default)
            => _db.CustomizeInventories.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

        public Task<CustomizeInventory?> GetByKeysAsync(int sizeId, int colorId, int lidId, int regionId, CancellationToken ct)
    => _db.CustomizeInventories
        .FirstOrDefaultAsync(x =>
            x.SizeId == sizeId &&
            x.ColorId == colorId &&
            x.LidId == lidId &&
            x.RegionId == regionId, ct);
        public Task<CustomizeInventory?> GetByKeysAsync(int sizeId, int colorId, int lidId, CancellationToken ct = default)
            => _db.CustomizeInventories.FirstOrDefaultAsync(x =>
                x.SizeId == sizeId && x.ColorId == colorId && x.LidId == lidId && !x.IsDeleted, ct);

        public Task<List<CustomizeInventory>> ListAllAsync(CancellationToken ct = default)
            => _db.CustomizeInventories.Where(x => !x.IsDeleted).AsNoTracking().ToListAsync(ct);

        public async Task<CustomizeInventory> UpsertAsync(CustomizeInventory entity, CancellationToken ct = default)
        {
            var existing = await GetByKeysAsync((int)entity.SizeId, (int)entity.ColorId, (int)entity.LidId,(int)entity.RegionId, ct);
            if (existing == null)
            {
                _db.CustomizeInventories.Add(entity);
            }
            else
            {
                existing.BottleId = entity.BottleId; // keep mapping fresh
                existing.StockQty = entity.StockQty;
                _db.CustomizeInventories.Update(existing);
                entity = existing;
            }
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<int> SetStockAsync(int id, int stockQty, byte[]? rowVersion, CancellationToken ct = default)
        {
            var entity = await _db.CustomizeInventories.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);
            if (entity == null) return 0;
            if (rowVersion != null && entity.RowVersion != null && !entity.RowVersion.SequenceEqual(rowVersion))
                return -1;

            entity.StockQty = Math.Max(0, stockQty);
            _db.CustomizeInventories.Update(entity);
            return await _db.SaveChangesAsync(ct);
        }

        public async Task<int> AdjustStockAsync(int id, int delta, CancellationToken ct = default)
        {
            var affected = await _db.Database.ExecuteSqlInterpolatedAsync($@"
                UPDATE CustomizeInventories
                SET StockQty = StockQty + {delta}
                WHERE Id = {id} AND IsDeleted = 0 AND StockQty + {delta} >= 0
            ", ct);
            return affected;
        }


        public async Task<int> AdjustStockByKeysAsync(
          int sizeId, int colorId, int lidId, int delta,
          byte[]? expectedRowVersion = null,
          CancellationToken ct = default)
        {
            // small retry loop for concurrency races
            const int maxRetries = 3;
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                // Track the entity (no AsNoTracking)
                var inv = await _db.CustomizeInventories
                    .FirstOrDefaultAsync(x => !x.IsDeleted &&
                                              x.SizeId == sizeId &&
                                              x.ColorId == colorId &&
                                              x.LidId == lidId, ct);

                if (inv == null)
                    return 0; // not found

                // Optional: check client-provided RowVersion to detect stale UI
                if (expectedRowVersion != null &&
                    inv.RowVersion != null &&
                    !inv.RowVersion.SequenceEqual(expectedRowVersion))
                {
                    // caller can surface a friendly "inventory changed" message
                    return 0;
                }

                // Business rule: never allow negative stock
                var newQty = inv.StockQty + delta;
                if (newQty < 0)
                    return 0; // insufficient stock

                inv.StockQty = newQty;

                try
                {
                    // Save; EF will use RowVersion and throw if someone updated between read and write
                    await _db.SaveChangesAsync(ct);
                    return 1; // success
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Reload and retry
                    foreach (var entry in _db.ChangeTracker.Entries<CustomizeInventory>())
                    {
                        if (entry.State == EntityState.Modified)
                            await entry.ReloadAsync(ct);
                    }
                    // loop to retry
                }
            }

            // after retries, surface concurrency to caller
            throw new DbUpdateConcurrencyException("Failed to adjust stock due to concurrent updates.");
        }
    
    }
}
