SET IDENTITY_INSERT [Branches] ON;

INSERT INTO [Branches] ([pkBranchId], [BranchName], [Address], [Phone], [IsActive], [CreatedAt]) VALUES
(1, 'Downtown Branch', '12 Main Street, Cape Town', '021-555-0101', 1, '2025-01-10 08:00:00'),
(2, 'Uptown Branch', '88 Kloof Street, Cape Town', '021-555-0202', 1, '2025-01-15 08:00:00'),
(3, 'Westside Branch', '5 Ocean View Drive, Cape Town', '021-555-0303', 1, '2025-02-01 08:00:00');

SET IDENTITY_INSERT [Branches] OFF;
