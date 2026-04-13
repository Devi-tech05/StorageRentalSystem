create procedure udp_UpdateLoginHistory
@LoginHistoryId int, @UserId int, @LogoutAt datetime
as
begin
    set nocount on;
    begin try
        if @LoginHistoryId is null
           or @LoginHistoryId <= 0
            begin
                raiserror ('LoginHistoryId must be a positive integer.', 16, 1);
                return 1;
            end
        if @UserId is null
           or @UserId <= 0
            begin
                raiserror ('UserId must be a positive integer.', 16, 1);
                return 1;
            end
        if @LogoutAt is null
            begin
                raiserror ('LogoutDate cannot be null.', 16, 1);
                return 1;
            end
        if not exists (select 1
                       from   Users
                       where  EmployeeId = @UserId
                              and IsDeleted = 0)
            begin
                raiserror ('User not found.', 16, 1);
                return -1;
            end
        begin transaction;
        update LoginHistory
        set    LogoutAt = @LogoutAt
        where  LoginHistoryId = @LoginHistoryId
               and UserId = @UserId;
        if @@rowcount = 0
            begin
                raiserror ('Login history record not found.', 16, 1);
                return -1;
            end
        commit transaction;
        return 0;
    end try
    begin catch
        if @@trancount > 0
            rollback;
        throw;
    end catch
end