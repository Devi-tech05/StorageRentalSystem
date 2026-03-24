create table Users
(
    UserId int primary key identity(1,1),
    Username varchar(40) not null,
    Password varbinary(256) not null,
    CreateDate datetime not null default(getdate()),
    UpdateDate datetime null,
    IsDeleted bit not null default(0)
);