using OceanaAura.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Persistence.Inventory
{
    public interface IOptionInventoryRepository
    {
        Task<OptionInventory?> GetAsync(int colorId, int sizeId, int regionId, CancellationToken ct = default);
        Task<OptionInventory?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<List<OptionInventory>> ListByColorAsync(int colorId, int regionId, CancellationToken ct = default);
        Task<List<OptionInventory>> ListAllAsync(int? regionId = null, CancellationToken ct = default);

        Task<OptionInventory> UpsertAsync(OptionInventory row, CancellationToken ct = default);
        Task<int> SetStockAsync(int id, int stockQty, byte[]? rowVersion, CancellationToken ct = default);
        Task<int> AdjustStockAsync(int id, int delta, int regionId, CancellationToken ct = default);
        Task<int> GetAvailableQtyAsync(int colorId, int sizeId, int regionId, CancellationToken ct = default);
        Task<bool> TryDecreaseAsync(int colorId, int sizeId, int regionId, int qty, CancellationToken ct = default);
    }

}
