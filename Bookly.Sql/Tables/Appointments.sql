CREATE TABLE [Appointments] (
    [pkAppointmentId]       BIGINT          PRIMARY KEY IDENTITY(1,1),
    [fkClientId]            BIGINT          NOT NULL FOREIGN KEY REFERENCES [Users]([pkUserId]),
    [fkSlotId]              BIGINT          NOT NULL FOREIGN KEY REFERENCES [Slots]([pkSlotId]),
    [fkServiceId]           BIGINT          NOT NULL FOREIGN KEY REFERENCES [Services]([pkServiceId]),
    [Status]                VARCHAR(50)     NOT NULL DEFAULT 'pending',
    [ConfirmationCode]      VARCHAR(50)     UNIQUE NOT NULL,
    [Notes]                 VARCHAR(MAX),
    [BookedAt]              DATETIME        DEFAULT GETDATE(),
    [UpdatedAt]             DATETIME        DEFAULT GETDATE()
);
