CREATE TABLE [Branches] (
    [pkBranchId]    INT             PRIMARY KEY IDENTITY(1,1),
    [Name]          VARCHAR(150)    NOT NULL,
    [Address]       VARCHAR(255),
    [Phone]         VARCHAR(20),
    [IsActive]      BIT             NOT NULL DEFAULT 1,
    [CreatedAt]     DATETIME        DEFAULT GETDATE()
);
