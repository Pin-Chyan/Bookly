SET IDENTITY_INSERT [Users] ON;

-- Passwords are bcrypt hashes of 'TestPassword123!'
INSERT INTO [Users] ([pkUserId], [fkBranchId], [FirstName], [LastName], [Email], [PasswordHash], [PhoneNumber], [Role], [CreatedAt]) VALUES
(1,  NULL, 'Alice',    'Nkosi',    'alice.nkosi@bookly.com',       '$2a$11$xkCLOyutP3xQfhRIYAfkHOeOLyd1HvabHTIsP9bNqBHjFxFwJvhi2', '071-100-0001', 0, '2025-01-10 09:00:00'),
(2,  1,    'Brian',    'Joubert',  'brian.joubert@bookly.com',     '$2a$11$xkCLOyutP3xQfhRIYAfkHOeOLyd1HvabHTIsP9bNqBHjFxFwJvhi2', '071-100-0002', 1, '2025-01-11 09:00:00'),
(3,  2,    'Carmen',   'Adams',    'carmen.adams@bookly.com',      '$2a$11$xkCLOyutP3xQfhRIYAfkHOeOLyd1HvabHTIsP9bNqBHjFxFwJvhi2', '071-100-0003', 1, '2025-01-16 09:00:00'),
(4,  3,    'David',    'Patel',    'david.patel@bookly.com',       '$2a$11$xkCLOyutP3xQfhRIYAfkHOeOLyd1HvabHTIsP9bNqBHjFxFwJvhi2', '071-100-0004', 1, '2025-02-02 09:00:00'),
(5,  NULL, 'Emma',     'Botha',    'emma.botha@bookly.com',        '$2a$11$xkCLOyutP3xQfhRIYAfkHOeOLyd1HvabHTIsP9bNqBHjFxFwJvhi2', '082-200-0005', 2, '2025-02-10 10:00:00'),
(6,  NULL, 'Faisal',   'Moosa',    'faisal.moosa@bookly.com',      '$2a$11$xkCLOyutP3xQfhRIYAfkHOeOLyd1HvabHTIsP9bNqBHjFxFwJvhi2', '082-200-0006', 2, '2025-02-12 10:00:00'),
(7,  NULL, 'Grace',    'Dlamini',  'grace.dlamini@bookly.com',     '$2a$11$xkCLOyutP3xQfhRIYAfkHOeOLyd1HvabHTIsP9bNqBHjFxFwJvhi2', '082-200-0007', 2, '2025-02-15 10:00:00'),
(8,  NULL, 'Henry',    'van Wyk',  'henry.vanwyk@bookly.com',      '$2a$11$xkCLOyutP3xQfhRIYAfkHOeOLyd1HvabHTIsP9bNqBHjFxFwJvhi2', '082-200-0008', 2, '2025-03-01 10:00:00'),
-- PW: admin001
(9,  NULL, 'admin',    'admin',    'admin@admin.com',              '$2a$11$tDXOxkQqExPBg556oSb.WufTTG5fg5dbEHbxyDAyNB0Bm1B.rbYei', '071-100-0009', 0, '2025-01-01 09:00:00'),
-- PW: client001
(10, NULL, 'client',   'client',   'client@client.com',            '$2a$11$kvWSjXjIX/cjCgT3HAFi1OO5qF1ubF1OuxFOQIJ57tOV1rnAHM9ba', '082-200-0010', 2, '2025-01-01 09:00:00'),
-- PW: operator001
(11, 1,    'operator', 'operator', 'operator@operator.com',        '$2a$11$.WgWjyWv17.qLRa/UjzJ.eZID/SfienE9r7CB8rkzDRT82rPmCa0S', '071-100-0011', 1, '2025-01-01 09:00:00');

SET IDENTITY_INSERT [Users] OFF;
