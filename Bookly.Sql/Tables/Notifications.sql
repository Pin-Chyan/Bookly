CREATE TABLE [Notifications] (
    [pkNotificationId]      INT             PRIMARY KEY IDENTITY(1,1),
    [fkAppointmentId]       INT             NOT NULL FOREIGN KEY REFERENCES [Appointments]([pkAppointmentId]),
    [Type]                  VARCHAR(50)     NOT NULL,
    [Channel]               VARCHAR(50)     NOT NULL,
    [Status]                VARCHAR(50)     NOT NULL DEFAULT 'pending',
    [SentAt]                DATETIME
);
