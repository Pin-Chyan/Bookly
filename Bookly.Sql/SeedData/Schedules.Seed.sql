SET IDENTITY_INSERT [Schedules] ON;

INSERT INTO [Schedules] ([pkScheduleId], [fkBranchId], [fkServiceId], [StartDate], [EndDate], [DayStartTime], [DayEndTime], [SessionDurationMins], [Monday], [Tuesday], [Wednesday], [Thursday], [Friday], [Saturday], [Sunday], [CreatedAt]) VALUES
(1, 1, 1, '2026-04-01', '2026-04-30', '09:00', '11:00', 30, 1, 0, 1, 0, 1, 0, 0, '2026-03-25 09:00:00'),  -- Branch 1 Haircut, Mon/Wed/Fri
(2, 1, 2, '2026-04-01', '2026-04-30', '11:00', '14:00', 90, 0, 1, 0, 1, 0, 0, 0, '2026-03-25 09:00:00'),  -- Branch 1 Hair Colour, Tue/Thu
(3, 2, 4, '2026-04-01', '2026-04-30', '09:00', '12:00', 45, 1, 1, 1, 1, 1, 0, 0, '2026-03-25 09:00:00'),  -- Branch 2 Manicure, Weekdays
(4, 3, 7, '2026-04-01', '2026-04-30', '10:00', '14:00', 60, 0, 0, 0, 0, 0, 1, 1, '2026-03-25 09:00:00'),  -- Branch 3 Facial, Weekend
-- May 2026
(5, 1, 1, '2026-05-01', '2026-05-31', '09:00', '11:00', 30, 1, 0, 1, 0, 1, 0, 0, '2026-04-25 09:00:00'),  -- Branch 1 Haircut, Mon/Wed/Fri
(6, 1, 2, '2026-05-01', '2026-05-31', '11:00', '14:00', 90, 0, 1, 0, 1, 0, 0, 0, '2026-04-25 09:00:00'),  -- Branch 1 Hair Colour, Tue/Thu
(7, 2, 4, '2026-05-01', '2026-05-31', '09:00', '12:00', 45, 1, 1, 1, 1, 1, 0, 0, '2026-04-25 09:00:00'),  -- Branch 2 Manicure, Weekdays
(8, 3, 7, '2026-05-01', '2026-05-31', '10:00', '14:00', 60, 0, 0, 0, 0, 0, 1, 1, '2026-04-25 09:00:00');  -- Branch 3 Facial, Weekend

SET IDENTITY_INSERT [Schedules] OFF;
