SET IDENTITY_INSERT [Slots] ON;

-- Schedule 1 (Branch 1, Haircut 30min, Mon/Wed/Fri 09:00–11:00)
-- Wed 2026-04-01: 4 slots
INSERT INTO [Slots] ([pkSlotId], [fkScheduleId], [fkBranchId], [fkServiceId], [SlotDate], [StartTime], [EndTime], [IsBlocked], [IsBooked]) VALUES
(1,  1, 1, 1, '2026-04-01', '09:00', '09:30', 0, 1),  -- booked (appointment 1)
(2,  1, 1, 1, '2026-04-01', '09:30', '10:00', 0, 0),
(3,  1, 1, 1, '2026-04-01', '10:00', '10:30', 0, 1),  -- booked (appointment 6)
(4,  1, 1, 1, '2026-04-01', '10:30', '11:00', 0, 0),
-- Fri 2026-04-03: 4 slots
(5,  1, 1, 1, '2026-04-03', '09:00', '09:30', 0, 1),  -- booked (appointment 5)
(6,  1, 1, 1, '2026-04-03', '09:30', '10:00', 0, 0),
(7,  1, 1, 1, '2026-04-03', '10:00', '10:30', 0, 0),
(8,  1, 1, 1, '2026-04-03', '10:30', '11:00', 0, 0),

-- Schedule 2 (Branch 1, Hair Colour 90min, Tue/Thu 11:00–14:00)
-- Thu 2026-04-02: 2 slots
(9,  2, 1, 2, '2026-04-02', '11:00', '12:30', 0, 1),  -- booked (appointment 2)
(10, 2, 1, 2, '2026-04-02', '12:30', '14:00', 0, 0),

-- Schedule 3 (Branch 2, Manicure 45min, Weekdays 09:00–12:00)
-- Wed 2026-04-01: 4 slots
(11, 3, 2, 4, '2026-04-01', '09:00', '09:45', 0, 1),  -- booked (appointment 3)
(12, 3, 2, 4, '2026-04-01', '09:45', '10:30', 0, 0),
(13, 3, 2, 4, '2026-04-01', '10:30', '11:15', 0, 0),
(14, 3, 2, 4, '2026-04-01', '11:15', '12:00', 0, 0),

-- Schedule 4 (Branch 3, Facial 60min, Weekend 10:00–14:00)
-- Sat 2026-04-04: 4 slots
(15, 4, 3, 7, '2026-04-04', '10:00', '11:00', 0, 1),  -- booked (appointment 4)
(16, 4, 3, 7, '2026-04-04', '11:00', '12:00', 0, 0),
(17, 4, 3, 7, '2026-04-04', '12:00', '13:00', 0, 0),
(18, 4, 3, 7, '2026-04-04', '13:00', '14:00', 0, 0),

-- Custom slot (no schedule — manually created)
(19, NULL, 1, 3, '2026-04-07', '14:00', '14:20', 0, 0);

SET IDENTITY_INSERT [Slots] OFF;
