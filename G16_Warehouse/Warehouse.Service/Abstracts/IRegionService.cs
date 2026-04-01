using Warehouse.DTO.Locations;

namespace Warehouse.Service.Abstracts;

public interface IRegionService
{
    int Insert(RegionDto dto);
    void Update(RegionDto dto);
    void Delete(int regionId);
    int InsertCity(CityDto dto);
    void UpdateCity(CityDto dto);
    void DeleteCity(int cityId);
    void AssignCityToRegion(int cityId, int regionId);
    IEnumerable<CityDto> GetCities(int regionId);
}