CREATE TABLE [Notifications] (
    [pkNotificationId]      BIGINT          PRIMARY KEY IDENTITY(1,1),
    [fkAppointmentId]       BIGINT          NOT NULL FOREIGN KEY REFERENCES [Appointments]([pkAppointmentId]),
    [Type]                  VARCHAR(50)     NOT NULL,
    [Channel]               VARCHAR(50)     NOT NULL,
    [Status]                VARCHAR(50)     NOT NULL DEFAULT 'pending',
    [SentAt]                DATETIME
);
