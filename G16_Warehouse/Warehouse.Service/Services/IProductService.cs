using Warehouse.DTO.Products;
using Warehouse.DTO.Storage;

namespace Warehouse.Service.Services;

public interface IProductService
{
    int InsertCategory(CategoryDto dto);
    void UpdateCategory(CategoryDto dto);
    void DeleteCategory(int categoryId);

    int Insert(ProductDto product);
    void Update(ProductDto product);
    void ChangeCategory(int productId, int newCategoryId);
    void Delete(int productId);
    int GetTotalStock(int productId);
    IEnumerable<StorageDto> GetStorageLocations(int productId);
    IEnumerable<ProductDto> GetByCategory(int categoryId);
    IEnumerable<ProductDto> GetInStock();
    IEnumerable<ProductDto> GetOutOfStock();
}
