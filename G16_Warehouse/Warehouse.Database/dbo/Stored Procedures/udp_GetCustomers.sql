create procedure udp_GetCustomers
as
begin
    set nocount on;

    select *
    from Customers
    where IsDeleted = 0;
end