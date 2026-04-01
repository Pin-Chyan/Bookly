SET IDENTITY_INSERT [Appointments] ON;

-- Status: 0=Vacant, 1=Booked, 2=Unavailable
INSERT INTO [Appointments] ([pkAppointmentId], [fkSlotId], [fkClientId], [Status], [Notes], [Reference], [CreatedAt], [UpdatedAt]) VALUES
(1, 1,  5, 1, 'Window seat preferred',        'DBH-1',   '2026-03-25 08:30:00', '2026-03-25 08:30:00'),
(2, 9,  6, 1, NULL,                           'DBHC-2',  '2026-03-25 09:00:00', '2026-03-25 09:00:00'),
(3, 11, 7, 1, 'Allergic to acetone products', 'UBM-3',   '2026-03-25 10:15:00', '2026-03-25 10:15:00'),
(4, 15, 8, 1, 'First time client',            'WBF-4',   '2026-03-25 11:00:00', '2026-03-25 11:00:00'),
(5, 5,  5,  2, NULL,         'DBH-5',  '2026-03-26 12:00:00', '2026-03-26 14:00:00'),
(6, 3,  10, 1, NULL,         'DBH-6',  '2026-03-27 09:00:00', '2026-03-27 09:00:00');

SET IDENTITY_INSERT [Appointments] OFF;
