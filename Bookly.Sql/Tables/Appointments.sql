CREATE TABLE [Appointments] (
    [pkAppointmentId]       BIGINT          PRIMARY KEY IDENTITY(1,1),
    [fkSlotId]              BIGINT          NOT NULL FOREIGN KEY REFERENCES [Slots]([pkSlotId]),
    [fkClientId]            BIGINT          NOT NULL FOREIGN KEY REFERENCES [Users]([pkUserId]),
    [Status]                INT             NOT NULL DEFAULT 0,
    [Notes]                 VARCHAR(MAX),
    [ConfirmationCode]      VARCHAR(50)     UNIQUE NOT NULL,
    [CreatedAt]             DATETIME        DEFAULT GETDATE(),
    [UpdatedAt]             DATETIME        DEFAULT GETDATE()
);
