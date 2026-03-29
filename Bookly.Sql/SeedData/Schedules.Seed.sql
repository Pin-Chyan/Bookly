SET IDENTITY_INSERT [Schedules] ON;

-- RecurringDays stored as INT (flags): Mon=1, Tue=2, Wed=4, Thu=8, Fri=16, Sat=32, Sun=64
-- Mon|Wed|Fri = 21  |  Tue|Thu = 10  |  Weekdays = 31  |  Weekend = 96
INSERT INTO [Schedules] ([pkScheduleId], [fkBranchId], [fkServiceId], [StartDate], [EndDate], [DayStartTime], [DayEndTime], [SessionDurationMins], [RecurringDays], [CreatedAt]) VALUES
(1, 1, 1, '2026-04-01', '2026-04-30', '09:00', '11:00', 30, 21,  '2026-03-25 09:00:00'),  -- Branch 1 Haircut, Mon/Wed/Fri
(2, 1, 2, '2026-04-01', '2026-04-30', '11:00', '14:00', 90, 10,  '2026-03-25 09:00:00'),  -- Branch 1 Hair Colour, Tue/Thu
(3, 2, 4, '2026-04-01', '2026-04-30', '09:00', '12:00', 45, 31,  '2026-03-25 09:00:00'),  -- Branch 2 Manicure, Weekdays
(4, 3, 7, '2026-04-01', '2026-04-30', '10:00', '14:00', 60, 96,  '2026-03-25 09:00:00');  -- Branch 3 Facial, Weekend

SET IDENTITY_INSERT [Schedules] OFF;
