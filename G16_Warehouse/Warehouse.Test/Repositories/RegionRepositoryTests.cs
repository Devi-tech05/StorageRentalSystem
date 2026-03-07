using Warehouse.DTO.Main;

namespace Warehouse.Test.Repositories;

[TestFixture]
public class RegionRepositoryTests : RepositoryTestBase
{
    [Test]
    public void Insert_WithValidRegion_ReturnsNewPositiveId()
    {
        // Arrange
        var regionRepository = UnitOfWork.RegionRepository;
        var region = new RegionDto
        {
            Name = "TestRegion"
        };

        // Act
        var id = regionRepository.Insert(region);
        var insertedRegion = regionRepository.Get(id);

        // Assert
        Assert.That(id, Is.GreaterThan(0), "Insert should return a positive id");
        Assert.That(insertedRegion, Is.Not.Null, "Inserted region should be retrievable");
        Assert.That(insertedRegion!.Name, Is.EqualTo(region.Name), "Inserted region should have the same name");
    }

    [Test]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void Get_WithExistingRegionId_ReturnsMatchingRegion(int id)
    {
        // Arrange
        var regionRepository = UnitOfWork.RegionRepository;

        // Act
        var region = regionRepository.Get(id);

        // Assert
        Assert.That(region, Is.Not.Null, $"Region with id {id} should exist");
    }
    
    [Test]
    public void Get_WithNonExistingRegionId_ReturnsNull()
    {
        // Arrange
        var regionRepository = UnitOfWork.RegionRepository;

        // Act
        var region = regionRepository.Get(-1);

        // Assert
        Assert.That(region, Is.Null, "Region with non-existing id should be null");
    }

    [Test]
    public void Load_ByRegionName_ReturnsOnlyMatchingRegions()
    {
        // Arrange
        // TODO: insert two regions with distinct names

        // Act
        // TODO: call Load(r => r.Name == insertedName)

        // Assert
        // TODO: Assert.That(result, Has.Count.EqualTo(1))
        // TODO: Assert.That(result.First().Name, Is.EqualTo(insertedName))
        Assert.Ignore("TODO: implement");
    }

    [Test]
    public void Load_WithPredicateThatMatchesNothing_ReturnsEmptyCollection()
    {
        // Act
        // TODO: call Load(r => r.Name == "__nonexistent__")

        // Assert
        // TODO: Assert.That(result, Is.Empty)
        Assert.Ignore("TODO: implement");
    }

    [Test]
    public void Update_WithChangedRegionName_PersistsNewName()
    {
        // Arrange
        // TODO: insert a region, Get(id) to retrieve full entity

        // Act
        // TODO: change Name, call Update(dto)

        // Assert
        // TODO: Get(id) and verify Name equals the new value
        Assert.Ignore("TODO: implement");
    }

    [Test]
    public void Delete_WithExistingRegionId_RemovesRegionFromDatabase()
    {
        // Arrange
        // TODO: insert a region, capture id

        // Act
        // TODO: call Delete(id)

        // Assert
        // TODO: Get(id) and verify result is null
        Assert.Ignore("TODO: implement");
    }
}
