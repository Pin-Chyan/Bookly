SET IDENTITY_INSERT [Users] ON;

-- Passwords are bcrypt hashes of 'Password123!'
INSERT INTO [Users] ([pkUserId], [fkBranchId], [FirstName], [LastName], [Email], [PasswordHash], [PhoneNumber], [Role], [CreatedAt]) VALUES
(1, 1, 'Alice', 'Nkosi', 'alice.nkosi@bookly.com', '$2a$12$KIXzB0tVj3A1j2D3E4F5G.hashed001', '071-100-0001', 'admin', '2025-01-10 09:00:00'),
(2, 1, 'Brian', 'Joubert', 'brian.joubert@bookly.com', '$2a$12$KIXzB0tVj3A1j2D3E4F5G.hashed002', '071-100-0002', 'staff', '2025-01-11 09:00:00'),
(3, 2, 'Carmen', 'Adams', 'carmen.adams@bookly.com', '$2a$12$KIXzB0tVj3A1j2D3E4F5G.hashed003', '071-100-0003', 'staff', '2025-01-16 09:00:00'),
(4, 3, 'David', 'Patel', 'david.patel@bookly.com', '$2a$12$KIXzB0tVj3A1j2D3E4F5G.hashed004', '071-100-0004', 'staff', '2025-02-02 09:00:00'),
(5, 1, 'Emma', 'Botha', 'emma.botha@bookly.com', '$2a$12$KIXzB0tVj3A1j2D3E4F5G.hashed005', '082-200-0005', 'client', '2025-02-10 10:00:00'),
(6, 1, 'Faisal', 'Moosa', 'faisal.moosa@bookly.com', '$2a$12$KIXzB0tVj3A1j2D3E4F5G.hashed006', '082-200-0006', 'client', '2025-02-12 10:00:00'),
(7, 2, 'Grace', 'Dlamini', 'grace.dlamini@bookly.com', '$2a$12$KIXzB0tVj3A1j2D3E4F5G.hashed007', '082-200-0007', 'client', '2025-02-15 10:00:00'),
(8, 3, 'Henry', 'van Wyk', 'henry.vanwyk@bookly.com', '$2a$12$KIXzB0tVj3A1j2D3E4F5G.hashed008', '082-200-0008', 'client', '2025-03-01 10:00:00');

SET IDENTITY_INSERT [Users] OFF;
