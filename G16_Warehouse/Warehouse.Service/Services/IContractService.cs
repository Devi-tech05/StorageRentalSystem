using Warehouse.DTO.Main;

namespace Warehouse.Service.Services;

public interface IContractService
{
    int Create(ContractDto contract, IEnumerable<ContractDetailDto> details);
    void AddStorage(ContractDetailDto detail);
    void RemoveStorage(int contractDetailId);
    void UpdateStoragePrice(int contractDetailId, decimal newPrice);
    void ChangeStatus(int contractId, byte newStatusId);
    void Cancel(int contractId);
    void Reassign(int contractId, int newEmployeeId);
    void Delete(int contractId);
    decimal GetTotalRentalPrice(int contractId);
    double GetTotalRentedCapacity(int contractId);
    IEnumerable<ContractDto> GetByStatus(byte statusId);
    IEnumerable<ContractDto> GetByStorage(int storageId);
}
