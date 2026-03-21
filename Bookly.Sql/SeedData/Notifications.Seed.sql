SET IDENTITY_INSERT [Notifications] ON;

INSERT INTO [Notifications] ([pkNotificationId], [fkAppointmentId], [Type], [Channel], [Status], [SentAt]) VALUES
(1, 1, 'booking_confirmation', 'email', 'sent', '2026-03-10 08:31:00'),
(2, 1, 'reminder', 'sms', 'sent', '2026-03-24 08:00:00'),
(3, 2, 'booking_confirmation', 'email', 'sent', '2026-03-11 09:01:00'),
(4, 2, 'reminder', 'email', 'pending', NULL),
(5, 3, 'booking_confirmation', 'email', 'sent', '2026-03-12 10:16:00'),
(6, 4, 'booking_confirmation', 'email', 'sent', '2026-03-13 11:01:00'),
(7, 5, 'booking_confirmation', 'email', 'sent', '2026-03-14 07:46:00'),
(8, 6, 'cancellation', 'email', 'sent', '2026-03-16 08:01:00');

SET IDENTITY_INSERT [Notifications] OFF;
