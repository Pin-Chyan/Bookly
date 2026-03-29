SET IDENTITY_INSERT [Appointments] ON;

-- Status: 0=Vacant, 1=Booked, 2=Unavailable
INSERT INTO [Appointments] ([pkAppointmentId], [fkSlotId], [fkClientId], [Status], [Notes], [ConfirmationCode], [CreatedAt], [UpdatedAt]) VALUES
(1, 1,  5, 1, 'Window seat preferred',        'BKL-20260325-0001', '2026-03-25 08:30:00', '2026-03-25 08:30:00'),
(2, 9,  6, 1, NULL,                           'BKL-20260325-0002', '2026-03-25 09:00:00', '2026-03-25 09:00:00'),
(3, 11, 7, 1, 'Allergic to acetone products', 'BKL-20260325-0003', '2026-03-25 10:15:00', '2026-03-25 10:15:00'),
(4, 15, 8, 1, 'First time client',            'BKL-20260325-0004', '2026-03-25 11:00:00', '2026-03-25 11:00:00'),
(5, 5,  5, 2, NULL,                           'BKL-20260326-0005', '2026-03-26 12:00:00', '2026-03-26 14:00:00');

SET IDENTITY_INSERT [Appointments] OFF;
