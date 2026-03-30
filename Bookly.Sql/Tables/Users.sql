CREATE TABLE [Users] (
    [pkUserId]      BIGINT          PRIMARY KEY IDENTITY(1,1),
    [fkBranchId]    BIGINT          FOREIGN KEY REFERENCES [Branches]([pkBranchId]),
    [FirstName]     VARCHAR(100),
    [LastName]      VARCHAR(100),
    [Email]         VARCHAR(150)    UNIQUE NOT NULL,
    [PasswordHash]  VARCHAR(255)    NOT NULL,
    [PhoneNumber]   VARCHAR(20),
    [Role]          INT             NOT NULL DEFAULT 2,
    [CreatedAt]     DATETIME        DEFAULT GETDATE()
);
