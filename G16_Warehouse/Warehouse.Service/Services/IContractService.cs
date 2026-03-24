using Warehouse.DTO.Contracts;
using Warehouse.DTO.Enums;

namespace Warehouse.Service.Services;

public interface IContractService
{
    int Create(ContractDto contract, IEnumerable<ContractDetailDto> details);
    void AddStorage(ContractDetailDto detail);
    void RemoveStorage(int contractDetailId);
    void UpdateStoragePrice(int contractDetailId, decimal newPrice);
    void ChangeStatus(int contractId, ContractStatus newStatus);
    void Reassign(int contractId, int newEmployeeId);
    void AssignContractToCustomer(int contractId, int customerId);
    void Delete(int contractId);
    decimal GetTotalRentalPrice(int contractId);
    double GetTotalRentedCapacity(int contractId);
    IEnumerable<ContractDto> GetByStatus(ContractStatus status);
    IEnumerable<ContractDto> GetByStorage(int storageId);
}