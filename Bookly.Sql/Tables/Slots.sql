CREATE TABLE [Slots] (
    [pkSlotId]      INT             PRIMARY KEY IDENTITY(1,1),
    [fkBranchId]    INT             NOT NULL FOREIGN KEY REFERENCES [Branches]([pkBranchId]),
    [fkServiceId]   INT             NOT NULL FOREIGN KEY REFERENCES [Services]([pkServiceId]),
    [SlotDate]      DATE            NOT NULL,
    [StartTime]     TIME            NOT NULL,
    [EndTime]       TIME            NOT NULL,
    [Capacity]      INT             NOT NULL DEFAULT 1,
    [BookedCount]   INT             NOT NULL DEFAULT 0,
    [IsBlocked]     BIT             NOT NULL DEFAULT 0
);
