create procedure udp_InsertPhysicalCustomer
@CustomerId int output, @FirstName varchar (20), @LastName varchar (20), @PersonalId char (11)
as
begin
    set nocount on;
    begin try
        if @FirstName is null
           or ltrim(rtrim(@FirstName)) = ''
            begin
                raiserror ('FirstName cannot be empty.', 16, 1);
                return 1;
            end
        if @LastName is null
           or ltrim(rtrim(@LastName)) = ''
            begin
                raiserror ('LastName cannot be empty.', 16, 1);
                return 1;
            end
        if @PersonalId is null
           or ltrim(rtrim(@PersonalId)) = ''
            begin
                raiserror ('PersonalId cannot be empty.', 16, 1);
                return 1;
            end
        if exists (select 1
                   from   PhysicalCustomers as pc
                          inner join
                          Customers as c
                          on pc.CustomerId = c.CustomerId
                   where  pc.PersonalId = @PersonalId
                          and c.IsDeleted = 0)
            begin
                raiserror ('Physical customer with this PersonalId already exists.', 16, 1);
                return 1;
            end
        begin transaction;
        insert  into PhysicalCustomers (CustomerId, FirstName, LastName, PersonalId)
        values                        (@CustomerId, @FirstName, @LastName, @PersonalId);
        commit transaction;
        return 0;
    end try
    begin catch
        if @@trancount > 0
            rollback;
        throw;
    end catch
end