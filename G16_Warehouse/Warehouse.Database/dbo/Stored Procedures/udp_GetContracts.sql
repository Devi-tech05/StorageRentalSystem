create procedure udp_GetContracts
as
begin
    set nocount on;

    select c.*,
           cs.[Name] as ContractStatusName
    from Contracts c
    join ContractStatuses cs on cs.ContractStatusId = c.ContractStatus
    where cs.IsDeleted = 0;
end