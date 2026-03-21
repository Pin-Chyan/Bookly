SET IDENTITY_INSERT [Appointments] ON;

INSERT INTO [Appointments] ([pkAppointmentId], [fkClientId], [fkSlotId], [fkServiceId], [Status], [ConfirmationCode], [Notes], [BookedAt], [UpdatedAt]) VALUES
(1, 5, 1, 1, 'confirmed', 'BKL-20260310-0001', 'Window seat preferred', '2026-03-10 08:30:00', '2026-03-10 08:30:00'),
(2, 6, 3, 2, 'confirmed', 'BKL-20260311-0002', NULL, '2026-03-11 09:00:00', '2026-03-11 09:00:00'),
(3, 7, 6, 4, 'pending', 'BKL-20260312-0003', 'Allergic to acetone products', '2026-03-12 10:15:00', '2026-03-12 10:15:00'),
(4, 7, 7, 5, 'confirmed', 'BKL-20260313-0004', NULL, '2026-03-13 11:00:00', '2026-03-14 09:00:00'),
(5, 8, 10, 7, 'confirmed', 'BKL-20260314-0005', 'First time client', '2026-03-14 07:45:00', '2026-03-14 07:45:00'),
(6, 5, 2, 1, 'cancelled', 'BKL-20260315-0006', NULL, '2026-03-15 12:00:00', '2026-03-16 08:00:00');

SET IDENTITY_INSERT [Appointments] OFF;
