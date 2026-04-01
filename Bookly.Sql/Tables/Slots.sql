CREATE TABLE [Slots] (
    [pkSlotId]          BIGINT          PRIMARY KEY IDENTITY(1,1),
    [fkScheduleId]      BIGINT          NULL FOREIGN KEY REFERENCES [Schedules]([pkScheduleId]),
    [fkBranchId]        BIGINT          NOT NULL FOREIGN KEY REFERENCES [Branches]([pkBranchId]),
    [fkServiceId]       BIGINT          NOT NULL FOREIGN KEY REFERENCES [Services]([pkServiceId]),
    [SlotDate]          DATE            NOT NULL,
    [StartTime]         TIME            NOT NULL,
    [EndTime]           TIME            NOT NULL,
    [IsBlocked]         BIT             NOT NULL DEFAULT 0,
    [IsBooked]          BIT             NOT NULL DEFAULT 0
);
