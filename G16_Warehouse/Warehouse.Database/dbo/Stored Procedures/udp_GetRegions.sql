create procedure udp_GetRegions
as
begin
    set nocount on;

    select *
    from Regions
    where IsDeleted = 0;
end