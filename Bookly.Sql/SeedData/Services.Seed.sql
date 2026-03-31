SET IDENTITY_INSERT [Services] ON;

INSERT INTO [Services] ([pkServiceId], [fkBranchId], [ServiceName], [DurationMins], [IsActive]) VALUES
-- Branch 1 - Downtown
(1, 1, 'Haircut', 30, 1),
(2, 1, 'Hair Colour', 90, 1),
(3, 1, 'Beard Trim', 20, 1),
-- Branch 2 - Uptown
(4, 2, 'Manicure', 45, 1),
(5, 2, 'Pedicure', 60, 1),
(6, 2, 'Gel Nails', 75, 1),
-- Branch 3 - Westside
(7, 3, 'Facial', 60, 1),
(8, 3, 'Full Body Massage', 90, 1),
(9, 3, 'Back Massage', 45, 0);

SET IDENTITY_INSERT [Services] OFF;
