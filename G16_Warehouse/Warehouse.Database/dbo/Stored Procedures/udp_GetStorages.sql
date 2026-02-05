create procedure udp_GetStorages
as
begin
    set nocount on;

    select s.*,
           ss.[Name] as StorageStatusName,
           c.[Name] as CityName
    from Storages s
    join StorageStatuses ss on ss.StorageStatusId = s.[Status]
    join Cities c on c.CityId = s.CityId
    where s.IsDeleted = 0
      and ss.IsDeleted = 0
      and c.IsDeleted = 0;
end