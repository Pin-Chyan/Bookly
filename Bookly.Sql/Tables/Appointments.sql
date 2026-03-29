CREATE TABLE [Appointments] (
    [pkAppointmentId]       BIGINT          PRIMARY KEY IDENTITY(1,1),
    [fkBranchId]            BIGINT          NOT NULL FOREIGN KEY REFERENCES [Branches]([pkBranchId]),
    [fkServiceId]           BIGINT          NOT NULL FOREIGN KEY REFERENCES [Services]([pkServiceId]),
    [AppointmentDate]       DATE            NOT NULL,
    [StartTime]             TIME            NOT NULL,
    [EndTime]               TIME            NOT NULL,
    [SessionDurationMins]   INT             NOT NULL,
    [Status]                INT             NOT NULL DEFAULT 0,
    [Notes]                 VARCHAR(MAX),
    [CreatedAt]             DATETIME        DEFAULT GETDATE(),
    [UpdatedAt]             DATETIME        DEFAULT GETDATE()
);
