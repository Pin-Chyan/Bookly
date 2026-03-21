CREATE TABLE [Users] (
    [pkUserId]      INT             PRIMARY KEY IDENTITY(1,1),
    [fkBranchId]    INT             FOREIGN KEY REFERENCES [Branches]([pkBranchId]),
    [FirstName]     VARCHAR(100),
    [LastName]      VARCHAR(100),
    [Email]         VARCHAR(150)    UNIQUE NOT NULL,
    [PasswordHash]  VARCHAR(255)    NOT NULL,
    [PhoneNumber]   VARCHAR(20),
    [Role]          VARCHAR(50)     NOT NULL DEFAULT 'client',
    [CreatedAt]     DATETIME        DEFAULT GETDATE()
);
