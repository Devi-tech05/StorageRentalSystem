create procedure udp_GetContracts
    @ContractId int 
as
begin
    set nocount on;

    select * from Contracts co
    join Customers cu on co.CustomerId = cu.CustomerId
    where cu.IsDeleted = 0;
 
end