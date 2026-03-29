SET IDENTITY_INSERT [Appointments] ON;

INSERT INTO [Appointments] ([pkAppointmentId], [fkBranchId], [fkServiceId], [AppointmentDate], [StartTime], [EndTime], [SessionDurationMins], [Status], [Notes], [CreatedAt], [UpdatedAt]) VALUES
(1, 1, 1, '2026-03-25', '09:00', '10:30', 30, 0, NULL,                       '2026-03-20 09:00:00', '2026-03-20 09:00:00'),
(2, 1, 2, '2026-03-26', '11:00', '14:00', 90, 0, NULL,                       '2026-03-20 09:00:00', '2026-03-20 09:00:00'),
(3, 2, 4, '2026-03-25', '09:00', '10:30', 45, 0, 'Manicure morning block',   '2026-03-20 09:00:00', '2026-03-20 09:00:00'),
(4, 3, 7, '2026-03-25', '10:00', '12:00', 60, 0, NULL,                       '2026-03-20 09:00:00', '2026-03-20 09:00:00');

SET IDENTITY_INSERT [Appointments] OFF;
