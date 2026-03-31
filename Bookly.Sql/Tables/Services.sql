CREATE TABLE [Services] (
    [pkServiceId]   BIGINT          PRIMARY KEY IDENTITY(1,1),
    [fkBranchId]    BIGINT          NOT NULL FOREIGN KEY REFERENCES [Branches]([pkBranchId]),
    [ServiceName]   VARCHAR(150)    NOT NULL,
    [DurationMins]  INT             NOT NULL,
    [IsActive]      BIT             NOT NULL DEFAULT 1
);
