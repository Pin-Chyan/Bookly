SET IDENTITY_INSERT [Slots] ON;

-- Appointment 1 (Branch 1, Haircut 30min, 2026-03-25 09:00–10:30) → 3 slots
INSERT INTO [Slots] ([pkSlotId], [fkAppointmentId], [fkBranchId], [fkServiceId], [SlotDate], [StartTime], [EndTime], [IsBlocked]) VALUES
(1, 1, 1, 1, '2026-03-25', '09:00', '09:30', 0),
(2, 1, 1, 1, '2026-03-25', '09:30', '10:00', 0),
(3, 1, 1, 1, '2026-03-25', '10:00', '10:30', 0),

-- Appointment 2 (Branch 1, Hair Colour 90min, 2026-03-26 11:00–14:00) → 2 slots
(4, 2, 1, 2, '2026-03-26', '11:00', '12:30', 0),
(5, 2, 1, 2, '2026-03-26', '12:30', '14:00', 0),

-- Appointment 3 (Branch 2, Manicure 45min, 2026-03-25 09:00–10:30) → 2 slots
(6, 3, 2, 4, '2026-03-25', '09:00', '09:45', 0),
(7, 3, 2, 4, '2026-03-25', '09:45', '10:30', 0),

-- Appointment 4 (Branch 3, Facial 60min, 2026-03-25 10:00–12:00) → 2 slots
(8, 4, 3, 7, '2026-03-25', '10:00', '11:00', 0),
(9, 4, 3, 7, '2026-03-25', '11:00', '12:00', 0);

SET IDENTITY_INSERT [Slots] OFF;
