using Warehouse.DTO.Lookups;
using Warehouse.DTO.Main;

namespace Warehouse.Test.Repositories;

[TestFixture]
public class ContractDetailRepositoryTests : RepositoryTestBase
{
    [Test]
    public void Insert_WithValidContractDetail_ReturnsNewPositiveId()
    {
        // Arrange
        var (contractId, storageId) = CreateParentChain();
        var dto = new ContractDetailDto
        {
            ContractId = contractId,
            StorageId = storageId,
            Price = 150.00m
        };

        // Act
        var id = UnitOfWork.ContractDetailRepository.Insert(dto);

        // Assert
        Assert.That(id, Is.GreaterThan(0));
    }

    [Test]
    public void Get_WithExistingContractDetailId_ReturnsMatchingDetail()
    {
        // Arrange
        // TODO: insert full chain + ContractDetail, capture contractDetailId

        // Act
        // TODO: call UnitOfWork.ContractDetailRepository.Get(contractDetailId)

        // Assert
        // TODO: Assert.That(result, Is.Not.Null)
        // TODO: Assert.That(result!.Price, Is.EqualTo(expected price))
        Assert.Ignore("TODO: implement");
    }

    [Test]
    public void Get_WithNonExistingContractDetailId_ReturnsNull()
    {
        // Act
        // TODO: call UnitOfWork.ContractDetailRepository.Get(int.MaxValue)

        // Assert
        // TODO: Assert.That(result, Is.Null)
        Assert.Ignore("TODO: implement");
    }

    [Test]
    public void Load_ByContractId_ReturnsAllDetailsForThatContract()
    {
        // Arrange
        // TODO: insert full chain, then insert two ContractDetails for the same ContractId

        // Act
        // TODO: call Load(cd => cd.ContractId == contractId)

        // Assert
        // TODO: Assert.That(result, Has.Count.EqualTo(2))
        Assert.Ignore("TODO: implement");
    }

    [Test]
    public void Update_WithChangedPrice_PersistsNewPrice()
    {
        // Arrange
        // TODO: insert full chain + ContractDetail, Get(id) to retrieve entity

        // Act
        // TODO: change Price, call Update(dto)

        // Assert
        // TODO: Get(id) and verify Price equals the new value
        Assert.Ignore("TODO: implement");
    }

    [Test]
    public void Delete_WithExistingContractDetailId_RemovesDetailFromDatabase()
    {
        // Arrange
        // TODO: insert full chain + ContractDetail, capture id

        // Act
        // TODO: call Delete(id)

        // Assert
        // TODO: Get(id) and verify result is null
        Assert.Ignore("TODO: implement");
    }

    private (int contractId, int storageId) CreateParentChain()
    {
        var contractStatusId = CreateContractStatus();
        var customerId = CreateCustomer();
        var employeeId = CreateEmployee();
        var contractId = CreateContract(customerId, employeeId, contractStatusId);
        var storageId = CreateStorage();

        return (contractId, storageId);
    }

    private int CreateContractStatus()
    {
        var dto = new ContractStatusDto { Name = "ACTIVE" };

        return UnitOfWork.ContractStatusRepository.Insert(dto);
    }

    private int CreateCustomer()
    {
        var dto = new CustomerDto
        {
            CustomerType = false,
            Phone = "599 111 111",
            Email = "testcustomer@test.com"
        };
        return UnitOfWork.CustomerRepository.Insert(dto);
    }

    private int CreateEmployee()
    {
        var dto = new EmployeeDto
        {
            PersonalId = "00000000001",
            FirstName = "Test",
            LastName = "Employee",
            Phone = "555 111 111",
            Email = "testemploy@test.com"
        };
        return UnitOfWork.EmployeeRepository.Insert(dto);
    }

    private int CreateContract(int customerId, int employeeId, int contractStatusId)
    {
        var contractDto = new ContractDto
        {
            CustomerId = customerId,
            EmployeeId = employeeId,
            ContractStatus = (byte)contractStatusId
        };
        return UnitOfWork.ContractRepository.Insert(contractDto);
    }

    private int CreateStorage()
    {
        var cityId = CreateCity(CreateRegion());
        var statusId = CreateStorageStatus();

        var dto = new StorageDto
        {
            Status = statusId,
            CityId = cityId,
            Name = "Test Storage",
            Capacity = 100.0,
            Address = "123 Test St",
            Price = 50.00m
        };
        
        return UnitOfWork.StorageRepository.Insert(dto);
    }

    private int CreateStorageStatus()
    {
        var dto = new StorageStatusDto { Name = "AVAILABLE" };

        return UnitOfWork.StorageStatusRepository.Insert(dto);
    }

    private int CreateRegion()
    {
        var dto = new RegionDto { Name = "Test Region" };

        return UnitOfWork.RegionRepository.Insert(dto);
    }

    private int CreateCity(int regionId) 
    {
        var dto = new CityDto 
        { 
            RegionId = regionId, 
            Name = "Test City" 
        };

        return UnitOfWork.CityRepository.Insert(dto); 
    }
}
