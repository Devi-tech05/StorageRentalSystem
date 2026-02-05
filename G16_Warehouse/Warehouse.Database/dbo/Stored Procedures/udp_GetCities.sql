create procedure udp_GetCities
as
begin
    set nocount on;

    select c.*,
           r.[Name] as RegionName
    from Cities c
    join Regions r on r.RegionId = c.RegionId
    where c.IsDeleted = 0
      and r.IsDeleted = 0;
end