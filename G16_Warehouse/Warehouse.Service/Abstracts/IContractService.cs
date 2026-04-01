using Warehouse.DTO.Contracts;
using Warehouse.DTO.Enums;
using Warehouse.Service.Services.Contracts;

namespace Warehouse.Service.Abstracts;

public interface IContractService
{
    public void CreateContract(ContractDto contract, List<ContractDetailWithStorageDto> details);
    public void UpdateContract(ContractDto contract);
    public void DeleteContract(int contractId);

}