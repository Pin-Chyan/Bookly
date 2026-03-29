CREATE TABLE [Schedules] (
    [pkScheduleId]          BIGINT          PRIMARY KEY IDENTITY(1,1),
    [fkBranchId]            BIGINT          NOT NULL FOREIGN KEY REFERENCES [Branches]([pkBranchId]),
    [fkServiceId]           BIGINT          NOT NULL FOREIGN KEY REFERENCES [Services]([pkServiceId]),
    [StartDate]             DATE            NOT NULL,
    [EndDate]               DATE            NOT NULL,
    [DayStartTime]          TIME            NOT NULL,
    [DayEndTime]            TIME            NOT NULL,
    [SessionDurationMins]   INT             NOT NULL,
    [RecurringDays]         INT             NOT NULL DEFAULT 0,
    [CreatedAt]             DATETIME        DEFAULT GETDATE()
);
