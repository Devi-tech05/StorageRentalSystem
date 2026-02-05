create procedure udp_GetEmployees
as
begin
    set nocount on;

    select *
    from Employees
    where IsDeleted = 0;
end