CREATE TABLE [Schedules] (
    [pkScheduleId]          BIGINT          PRIMARY KEY IDENTITY(1,1),
    [fkBranchId]            BIGINT          NOT NULL FOREIGN KEY REFERENCES [Branches]([pkBranchId]),
    [fkServiceId]           BIGINT          NOT NULL FOREIGN KEY REFERENCES [Services]([pkServiceId]),
    [StartDate]             DATE            NOT NULL,
    [EndDate]               DATE            NOT NULL,
    [DayStartTime]          TIME            NOT NULL,
    [DayEndTime]            TIME            NOT NULL,
    [SessionDurationMins]   INT             NOT NULL,
    [Monday]                BIT             NOT NULL DEFAULT 0,
    [Tuesday]               BIT             NOT NULL DEFAULT 0,
    [Wednesday]             BIT             NOT NULL DEFAULT 0,
    [Thursday]              BIT             NOT NULL DEFAULT 0,
    [Friday]                BIT             NOT NULL DEFAULT 0,
    [Saturday]              BIT             NOT NULL DEFAULT 0,
    [Sunday]                BIT             NOT NULL DEFAULT 0,
    [CreatedAt]             DATETIME        DEFAULT GETDATE()
);
