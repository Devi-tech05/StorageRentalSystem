using Warehouse.DTO.Enums;
using Warehouse.DTO.Storage;

namespace Warehouse.Service.Abstracts;

public interface IStorageService
{
    int Insert(StorageDto storage);
    void Update(StorageDto storage);
    void ChangeStatus(int storageId, StorageStatus status);
    void Delete(int storageId);
    void AssignStorageToCity(int storageId, int cityId);
    void StockProduct(StorageDetailDto detail);
    void UpdateStock(int storageDetailId, int newQuantity);
    void RemoveProduct(int storageDetailId);
    void TransferStock(int fromStorageDetailId, int toStorageId, int quantity);
    double GetOccupiedCapacity(int storageId);
    double GetAvailableCapacity(int storageId);
    bool IsRented(int storageId);
    IEnumerable<StorageDto> GetAvailable();
    IEnumerable<StorageDto> GetRented();
    IEnumerable<StorageDto> GetByCity(int cityId);
    IEnumerable<StorageDto> GetByMinCapacity(double minCapacity);
}