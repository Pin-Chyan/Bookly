CREATE TABLE [Services] (
    [pkServiceId]   INT             PRIMARY KEY IDENTITY(1,1),
    [fkBranchId]    INT             NOT NULL FOREIGN KEY REFERENCES [Branches]([pkBranchId]),
    [Name]          VARCHAR(150)    NOT NULL,
    [DurationMins]  INT             NOT NULL,
    [IsActive]      BIT             NOT NULL DEFAULT 1
);
