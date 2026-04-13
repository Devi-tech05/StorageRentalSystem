create procedure udp_UpdatePhysicalCustomer
@CustomerId int, @FirstName varchar (20), @LastName varchar (20), @PersonalId char (11)
as
begin
    set nocount on;
    begin try
        if @CustomerId is null
           or @CustomerId <= 0
            begin
                raiserror ('CustomerId must be a positive integer.', 16, 1);
                return 1;
            end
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
        if not exists (select 1
                       from   PhysicalCustomers
                       where  CustomerId = @CustomerId)
            begin
                raiserror ('Physical customer not found.', 16, 1);
                return -1;
            end
        if exists (select 1
                   from   PhysicalCustomers as pc
                          inner join
                          Customers as c
                          on pc.CustomerId = c.CustomerId
                   where  pc.PersonalId = @PersonalId
                          and pc.CustomerId != @CustomerId
                          and c.IsDeleted = 0)
            begin
                raiserror ('Physical customer with this PersonalId already exists.', 16, 1);
                return 1;
            end
        begin transaction;
        update PhysicalCustomers
        set    FirstName  = @FirstName,
               LastName   = @LastName,
               PersonalId = @PersonalId
        where  CustomerId = @CustomerId;
        commit transaction;
        return 0;
    end try
    begin catch
        if @@trancount > 0
            rollback;
        throw;
    end catch
end