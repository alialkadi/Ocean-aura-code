using OceanaAura.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Application.Persistence.Inventory
{
    public interface IProductInventoryRepository
    {
        Task<ProductVariantInventory?> GetVariantAsync(int bottleId, int lidId, int colorId, int sizeId, CancellationToken ct = default);
        Task<ProductVariantInventory?> GetByIdAsync(int variantId, CancellationToken ct = default);
        Task<List<ProductVariantInventory>> GetByBottleAsync(int bottleId, CancellationToken ct = default);
        Task<List<ProductVariantInventory>> GetAllAsync();

        Task<ProductVariantInventory> UpsertAsync(ProductVariantInventory variant, CancellationToken ct = default);
        Task<int> SetStockAsync(int variantId, int stockQty, byte[]? rowVersion, CancellationToken ct = default);
        Task<int> AdjustStockAsync(int variantId, int delta, CancellationToken ct = default); // atomic

        Task<List<ProductVariantInventory>> GetBySizeWithStockAsync(int sizeId, CancellationToken ct = default);
    }
}
