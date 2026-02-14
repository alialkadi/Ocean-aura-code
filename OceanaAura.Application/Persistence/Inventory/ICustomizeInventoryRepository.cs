using OceanaAura.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Persistence.Inventory
{
    public interface ICustomizeInventoryRepository
    {
        Task<CustomizeInventory?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<CustomizeInventory?> GetByKeysAsync(int sizeId, int colorId, int lidId, int regionId, CancellationToken ct);
        Task<CustomizeInventory?> GetByKeysAsync(int sizeId, int colorId, int lidId, CancellationToken ct);
        Task<List<CustomizeInventory>> ListAllAsync(CancellationToken ct = default);
        Task<CustomizeInventory> UpsertAsync(CustomizeInventory entity, CancellationToken ct = default);
        Task<int> SetStockAsync(int id, int stockQty, byte[]? rowVersion, CancellationToken ct = default);
        Task<int> AdjustStockAsync(int id, int delta, CancellationToken ct = default);
        Task<int> AdjustStockByKeysAsync(
       int sizeId, int colorId, int lidId, int delta,
       byte[]? expectedRowVersion = null,
       CancellationToken ct = default);

    }
}
