-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: localhost
-- Generation Time: Sep 01, 2026 at 02:58 PM
-- Server version: 10.4.28-MariaDB
-- PHP Version: 8.2.4

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `HostelMealDB`
--

-- --------------------------------------------------------

--
-- Table structure for table `admins`
--

CREATE TABLE `admins` (
  `admin_id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `admins`
--

INSERT INTO `admins` (`admin_id`, `name`, `username`, `password`, `is_active`, `created_at`) VALUES
(1, 'System Admin', 'admin', 'AQAAAAIAAYagAAAAENvdzuiGlssAuLk0FwRs+9dqpxelzol/mSvG5EQ3yzrsAWdILFIuaCfZmOm4alrN1w==', 1, '2026-08-16 18:22:54');

-- --------------------------------------------------------

--
-- Table structure for table `dues`
--

CREATE TABLE `dues` (
  `due_id` int(11) NOT NULL,
  `student_id` int(11) NOT NULL,
  `period_start` date NOT NULL,
  `period_end` date NOT NULL,
  `total_amount` decimal(10,2) NOT NULL DEFAULT 0.00,
  `amount_paid` decimal(10,2) NOT NULL DEFAULT 0.00,
  `status` varchar(20) NOT NULL DEFAULT 'Unpaid',
  `generated_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `dues`
--

INSERT INTO `dues` (`due_id`, `student_id`, `period_start`, `period_end`, `total_amount`, `amount_paid`, `status`, `generated_at`) VALUES
(1, 3, '2026-08-01', '2026-08-31', 450.00, 0.00, 'Unpaid', '2026-08-16 18:22:54'),
(2, 5, '2026-08-01', '2026-08-31', 300.00, 100.00, 'Partial', '2026-08-16 18:22:54');

-- --------------------------------------------------------

--
-- Table structure for table `meal_bookings`
--

CREATE TABLE `meal_bookings` (
  `booking_id` int(11) NOT NULL,
  `student_id` int(11) NOT NULL,
  `meal_rate_id` int(11) NOT NULL,
  `booking_date` date NOT NULL,
  `status` varchar(20) NOT NULL DEFAULT 'Booked',
  `booked_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `cancelled_at` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `meal_bookings`
--

INSERT INTO `meal_bookings` (`booking_id`, `student_id`, `meal_rate_id`, `booking_date`, `status`, `booked_at`, `cancelled_at`) VALUES
(9, 8, 1, '2026-08-17', 'booked', '2026-08-17 16:39:49', NULL),
(10, 8, 2, '2026-08-17', 'booked', '2026-08-17 16:50:17', NULL),
(11, 8, 3, '2026-08-17', 'booked', '2026-08-17 17:17:29', NULL),
(14, 8, 1, '2026-08-18', 'booked', '2026-08-17 17:45:55', NULL),
(15, 8, 2, '2026-08-18', 'cancelled', '2026-08-17 18:07:23', '2026-08-18 00:07:25'),
(17, 8, 3, '2026-08-18', 'cancelled', '2026-08-17 18:07:37', '2026-08-18 00:07:41'),
(22, 8, 1, '2026-08-19', 'booked', '2026-08-18 05:57:43', NULL),
(23, 8, 2, '2026-08-19', 'booked', '2026-08-18 05:57:44', NULL),
(24, 8, 3, '2026-08-19', 'booked', '2026-08-18 05:57:45', NULL),
(28, 9, 1, '2026-08-20', 'booked', '2026-08-20 10:50:16', NULL),
(29, 9, 2, '2026-08-20', 'booked', '2026-08-20 10:50:31', NULL),
(30, 9, 3, '2026-08-20', 'cancelled', '2026-08-20 10:50:36', '2026-08-20 16:55:44'),
(31, 9, 2, '2026-08-28', 'booked', '2026-08-28 06:16:09', NULL),
(32, 9, 3, '2026-08-28', 'cancelled', '2026-08-28 06:16:15', '2026-08-28 12:19:40'),
(33, 9, 1, '2026-08-29', 'booked', '2026-08-28 15:00:25', NULL),
(34, 9, 2, '2026-08-29', 'booked', '2026-08-28 15:00:30', NULL),
(35, 9, 3, '2026-08-29', 'booked', '2026-08-28 15:07:07', NULL),
(36, 10, 1, '2026-08-30', 'booked', '2026-08-29 12:20:10', NULL),
(37, 10, 2, '2026-08-30', 'booked', '2026-08-29 12:20:11', NULL),
(38, 10, 3, '2026-08-30', 'booked', '2026-08-29 12:20:12', NULL),
(39, 10, 1, '2026-09-01', 'booked', '2026-08-31 17:14:35', NULL),
(40, 10, 2, '2026-09-01', 'booked', '2026-08-31 17:14:50', NULL),
(41, 10, 3, '2026-09-01', 'cancelled', '2026-08-31 17:14:52', '2026-09-01 10:12:00'),
(42, 11, 1, '2026-09-01', 'booked', '2026-08-31 17:19:47', NULL),
(43, 11, 2, '2026-09-01', 'booked', '2026-08-31 17:19:49', NULL),
(44, 12, 1, '2026-09-01', 'booked', '2026-09-01 05:06:30', NULL),
(45, 12, 3, '2026-09-01', 'booked', '2026-09-01 05:10:17', NULL),
(46, 11, 3, '2026-09-01', 'booked', '2026-09-01 05:56:21', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `meal_rates`
--

CREATE TABLE `meal_rates` (
  `meal_rate_id` int(11) NOT NULL,
  `meal_type` varchar(50) NOT NULL,
  `price` decimal(10,2) NOT NULL,
  `description` varchar(255) DEFAULT NULL,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `meal_rates`
--

INSERT INTO `meal_rates` (`meal_rate_id`, `meal_type`, `price`, `description`, `is_active`, `created_at`) VALUES
(1, 'Breakfast', 40.00, 'Paratha, Egg, Coffee', 1, '2026-08-16 18:22:54'),
(2, 'Lunch', 70.00, 'Rice, Dal, Fish Curry, Salad', 1, '2026-08-16 18:22:54'),
(3, 'Dinner', 65.00, 'Roti, Mixed Veg, Chicken Fry, Cocktail, Water', 1, '2026-08-16 18:22:54');

-- --------------------------------------------------------

--
-- Table structure for table `notifications`
--

CREATE TABLE `notifications` (
  `notification_id` int(11) NOT NULL,
  `student_id` int(11) DEFAULT NULL,
  `title` varchar(150) NOT NULL,
  `message` varchar(500) NOT NULL,
  `notification_type` varchar(30) NOT NULL DEFAULT 'General',
  `is_read` tinyint(1) NOT NULL DEFAULT 0,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `notifications`
--

INSERT INTO `notifications` (`notification_id`, `student_id`, `title`, `message`, `notification_type`, `is_read`, `created_at`) VALUES
(1, 1, 'Booking Confirmed', 'Your Lunch booking for 2026-08-16 is confirmed.', 'BookingConfirmation', 1, '2026-08-16 18:22:54'),
(2, 3, 'Due Payment Reminder', 'You have an unpaid due of 450.00 BDT. Please clear it soon.', 'DuePayment', 0, '2026-08-16 18:22:54'),
(3, NULL, 'Holiday Notice', 'Hostel mess will remain closed on 2026-08-20 for maintenance.', 'Announcement', 1, '2026-08-16 18:22:54'),
(4, NULL, 'Menu Update', 'Dinner menu changed to Khichuri for tonight.', 'Announcement', 1, '2026-08-16 18:22:54'),
(6, 10, 'Booking Confirmed', 'Your Breakfast booking for 2026-08-30 is confirmed.', 'BookingConfirmation', 1, '2026-08-29 12:20:10'),
(7, 10, 'Booking Confirmed', 'Your Lunch booking for 2026-08-30 is confirmed.', 'BookingConfirmation', 1, '2026-08-29 12:20:11'),
(9, NULL, 'Vacation Notice', 'Due to Eid, we temporary closed our service for 10 days.\r\n\r\nEid Mubarak\r\nSmartHostel Team', 'Announcement', 1, '2026-08-29 12:26:12'),
(10, 10, 'Booking Confirmed', 'Your Breakfast booking for 2026-09-01 is confirmed.', 'BookingConfirmation', 1, '2026-08-31 17:14:35'),
(11, 10, 'Booking Confirmed', 'Your Lunch booking for 2026-09-01 is confirmed.', 'BookingConfirmation', 1, '2026-08-31 17:14:50'),
(12, 10, 'Booking Confirmed', 'Your Dinner booking for 2026-09-01 is confirmed.', 'BookingConfirmation', 1, '2026-08-31 17:14:52'),
(13, 11, 'Booking Confirmed', 'Your Breakfast booking for 2026-09-01 is confirmed.', 'BookingConfirmation', 1, '2026-08-31 17:19:47'),
(14, 11, 'Booking Confirmed', 'Your Lunch booking for 2026-09-01 is confirmed.', 'BookingConfirmation', 1, '2026-08-31 17:19:49'),
(15, 10, 'Meal Cancelled', 'Your Dinner booking was cancelled and ৳65 was refunded to your wallet.', 'MealRefund', 1, '2026-09-01 04:12:00'),
(16, NULL, 'Today\'s Meal Change', 'We changed our today\'s meal menu.', 'Announcement', 1, '2026-09-01 04:19:59'),
(18, 12, 'Booking Confirmed', 'Your Breakfast booking for 2026-09-01 is confirmed.', 'BookingConfirmation', 0, '2026-09-01 05:06:30'),
(19, 12, 'Booking Confirmed', 'Your Dinner booking for 2026-09-01 is confirmed.', 'BookingConfirmation', 0, '2026-09-01 05:10:17'),
(20, 11, 'Booking Confirmed', 'Your Dinner booking for 2026-09-01 is confirmed.', 'BookingConfirmation', 0, '2026-09-01 05:56:21');

-- --------------------------------------------------------

--
-- Table structure for table `students`
--

CREATE TABLE `students` (
  `student_id` int(11) NOT NULL,
  `name` varchar(100) NOT NULL,
  `email` varchar(100) NOT NULL,
  `phone` varchar(20) NOT NULL,
  `room_number` varchar(20) NOT NULL,
  `password` varchar(255) NOT NULL,
  `wallet_balance` decimal(10,2) NOT NULL DEFAULT 0.00,
  `is_active` tinyint(1) NOT NULL DEFAULT 1,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `students`
--

INSERT INTO `students` (`student_id`, `name`, `email`, `phone`, `room_number`, `password`, `wallet_balance`, `is_active`, `created_at`) VALUES
(1, 'Ashik Bharman', 'ashik@iubat.edu', '01700000001', 'A-204', 'stud123', 500.00, 1, '2026-08-16 18:22:54'),
(2, 'Rafi Islam', 'rafi@iubat.edu', '01700000002', 'B-101', 'stud456', 285.00, 0, '2026-08-16 18:22:54'),
(3, 'Tanvir Ahmed', 'tanvir@iubat.edu', '01700000003', 'A-105', 'stud789', 120.00, 0, '2026-08-16 18:22:54'),
(5, 'Nusrat Jahan', 'nusrat@iubat.edu', '01700000005', 'D-210', 'stud654', 300.00, 0, '2026-08-16 18:22:54'),
(6, 'Mahin Chowdhury', 'mahin@iubat.edu', '01700000006', 'B-207', 'stud987', 250.00, 1, '2026-08-16 18:22:54'),
(8, 'Mahedi Hasan', '23303251@iubat.edu', '01778220643', 'B-203', 'AQAAAAIAAYagAAAAEM+zqg9nRBvr1ZW7MU3PNRltApATOU1xS/cNjvrjKBR+2B+N2XT66rPtub9PKbrcnQ==', 110.00, 0, '2026-08-17 14:37:16'),
(9, 'Mahedi Hasan', 'mahedi@gmail.com', '01635859952', '203-B', 'AQAAAAIAAYagAAAAEAVoF0ge1SyrSBGdsz3dlCtJz4igwvxoXQrq5RNog7bF9iXbV9loxqaNPMrMGgK7mw==', 145.00, 1, '2026-08-20 10:26:35'),
(10, 'Jhony Bro', 'jhony@gmail.com', '01898765433', '302-B', 'AQAAAAIAAYagAAAAEGXCblBbmMh7yUf/41XUWEwIY4qykdW8Be8o2Yhgtq/Z6RXUdtKemNygm3MSHsOILg==', 3615.00, 1, '2026-08-29 12:16:39'),
(11, 'Ragib Hassan', 'ragibhassan112@gmail.com', '01635859952', '302-B', 'AQAAAAIAAYagAAAAEEyX7njjk5vTdVVsxoJ4a/6PoQnF4dz/36QlHBjufXripl0ze3J9DX7VTBuB3oxr+g==', 2325.00, 1, '2026-08-31 17:10:10'),
(12, 'Kashif Mahrus', 'kashif@gmail.com', '01941459464', '203-A', 'AQAAAAIAAYagAAAAEHIM9jnUFtaCrAdJScKwGvnjonyQ7iVo0Rns3/3huA8y8UEGAqpgELUyFS7fg5VI7w==', 1895.00, 1, '2026-09-01 04:24:19');

-- --------------------------------------------------------

--
-- Table structure for table `wallet_recharge_requests`
--

CREATE TABLE `wallet_recharge_requests` (
  `request_id` int(11) NOT NULL,
  `student_id` int(11) NOT NULL,
  `amount` decimal(12,2) NOT NULL,
  `bkash_number` varchar(30) NOT NULL,
  `transaction_id` varchar(100) NOT NULL,
  `status` varchar(20) NOT NULL DEFAULT 'Pending',
  `created_at` datetime NOT NULL DEFAULT current_timestamp(),
  `reviewed_at` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `wallet_recharge_requests`
--

INSERT INTO `wallet_recharge_requests` (`request_id`, `student_id`, `amount`, `bkash_number`, `transaction_id`, `status`, `created_at`, `reviewed_at`) VALUES
(1, 10, 100.00, '01778220643', 'kasxkasxkjajscaic', 'Approved', '2026-08-29 18:33:40', '2026-08-29 18:35:43'),
(2, 10, 500.00, '01778220643', 'a1b2c3d4-e5f6-7890-abcd-ef1234567890', 'Approved', '2026-09-01 10:14:27', '2026-09-01 10:14:58'),
(3, 12, 2000.00, '01941459464', 'TXN_TEST_123456789', 'Approved', '2026-09-01 10:25:52', '2026-09-01 10:26:28'),
(4, 9, 200.00, '01941459464', 'TXN_098765_123456789', 'Pending', '2026-09-01 10:35:20', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `wallet_transactions`
--

CREATE TABLE `wallet_transactions` (
  `transaction_id` int(11) NOT NULL,
  `student_id` int(11) NOT NULL,
  `amount` decimal(10,2) NOT NULL,
  `transaction_type` varchar(20) NOT NULL,
  `description` varchar(255) DEFAULT NULL,
  `transaction_date` timestamp NOT NULL DEFAULT current_timestamp(),
  `meal_booking_id` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `wallet_transactions`
--

INSERT INTO `wallet_transactions` (`transaction_id`, `student_id`, `amount`, `transaction_type`, `description`, `transaction_date`, `meal_booking_id`) VALUES
(1, 1, 500.00, 'Credit', 'Initial wallet recharge by Admin', '2026-08-16 18:22:54', NULL),
(2, 1, -40.00, 'Debit', 'Breakfast booking deduction', '2026-08-16 18:22:54', NULL),
(3, 1, -70.00, 'Debit', 'Lunch booking deduction', '2026-08-16 18:22:54', NULL),
(4, 2, 350.00, 'Credit', 'Initial wallet recharge by Admin', '2026-08-16 18:22:54', NULL),
(5, 2, -70.00, 'Debit', 'Lunch booking deduction', '2026-08-16 18:22:54', NULL),
(6, 5, 200.00, 'Credit', 'Recharge by Admin', '2026-08-16 18:22:54', NULL),
(7, 5, -200.00, 'Debit', 'Balance used for pending dues', '2026-08-16 18:22:54', NULL),
(8, 2, -65.00, 'Debit', 'Dinner booking deduction', '2026-08-16 18:24:47', NULL),
(11, 8, 500.00, 'deposit', 'Wallet top up', '2026-08-17 16:39:37', NULL),
(12, 9, 500.00, 'Cash', 'Deposite By Admin', '2026-08-20 10:47:23', NULL),
(13, 9, 65.00, 'Meal Refund', 'Dinner cancelled amount', '2026-08-28 06:19:40', NULL),
(14, 10, 300.00, 'cash', 'He pays via cash', '2026-08-29 12:18:49', NULL),
(15, 10, 100.00, 'Recharge', 'bKash recharge approved', '2026-08-29 12:35:43', NULL),
(16, 11, 2000.00, 'Admin Recharge', 'Paid By Cash', '2026-09-01 04:10:31', NULL),
(17, 10, 3000.00, 'Admin Recharge', 'Paid By Cash', '2026-09-01 04:11:14', NULL),
(18, 10, 65.00, 'Meal Refund', 'Dinner cancelled amount', '2026-09-01 04:12:00', NULL),
(19, 10, 500.00, 'Recharge', 'bKash recharge approved', '2026-09-01 04:14:58', NULL),
(20, 12, 2000.00, 'Recharge', 'bKash recharge approved', '2026-09-01 04:26:28', NULL);

--
-- Triggers `wallet_transactions`
--
DELIMITER $$
CREATE TRIGGER `after_wallet_transaction_insert` AFTER INSERT ON `wallet_transactions` FOR EACH ROW BEGIN

    IF NEW.transaction_type = 'deposit' THEN

        UPDATE students
        SET wallet_balance = wallet_balance + NEW.amount
        WHERE student_id = NEW.student_id;

    END IF;

END
$$
DELIMITER ;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `admins`
--
ALTER TABLE `admins`
  ADD PRIMARY KEY (`admin_id`),
  ADD UNIQUE KEY `username` (`username`);

--
-- Indexes for table `dues`
--
ALTER TABLE `dues`
  ADD PRIMARY KEY (`due_id`),
  ADD KEY `student_id` (`student_id`);

--
-- Indexes for table `meal_bookings`
--
ALTER TABLE `meal_bookings`
  ADD PRIMARY KEY (`booking_id`),
  ADD UNIQUE KEY `uq_booking_student_meal_date` (`student_id`,`meal_rate_id`,`booking_date`),
  ADD KEY `meal_rate_id` (`meal_rate_id`);

--
-- Indexes for table `meal_rates`
--
ALTER TABLE `meal_rates`
  ADD PRIMARY KEY (`meal_rate_id`);

--
-- Indexes for table `notifications`
--
ALTER TABLE `notifications`
  ADD PRIMARY KEY (`notification_id`),
  ADD KEY `student_id` (`student_id`);

--
-- Indexes for table `students`
--
ALTER TABLE `students`
  ADD PRIMARY KEY (`student_id`),
  ADD UNIQUE KEY `email` (`email`);

--
-- Indexes for table `wallet_recharge_requests`
--
ALTER TABLE `wallet_recharge_requests`
  ADD PRIMARY KEY (`request_id`),
  ADD UNIQUE KEY `uq_recharge_transaction` (`transaction_id`),
  ADD KEY `idx_recharge_student` (`student_id`);

--
-- Indexes for table `wallet_transactions`
--
ALTER TABLE `wallet_transactions`
  ADD PRIMARY KEY (`transaction_id`),
  ADD KEY `student_id` (`student_id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `admins`
--
ALTER TABLE `admins`
  MODIFY `admin_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `dues`
--
ALTER TABLE `dues`
  MODIFY `due_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `meal_bookings`
--
ALTER TABLE `meal_bookings`
  MODIFY `booking_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=47;

--
-- AUTO_INCREMENT for table `meal_rates`
--
ALTER TABLE `meal_rates`
  MODIFY `meal_rate_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `notifications`
--
ALTER TABLE `notifications`
  MODIFY `notification_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=21;

--
-- AUTO_INCREMENT for table `students`
--
ALTER TABLE `students`
  MODIFY `student_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- AUTO_INCREMENT for table `wallet_recharge_requests`
--
ALTER TABLE `wallet_recharge_requests`
  MODIFY `request_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `wallet_transactions`
--
ALTER TABLE `wallet_transactions`
  MODIFY `transaction_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=21;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `dues`
--
ALTER TABLE `dues`
  ADD CONSTRAINT `dues_ibfk_1` FOREIGN KEY (`student_id`) REFERENCES `students` (`student_id`);

--
-- Constraints for table `meal_bookings`
--
ALTER TABLE `meal_bookings`
  ADD CONSTRAINT `meal_bookings_ibfk_1` FOREIGN KEY (`student_id`) REFERENCES `students` (`student_id`),
  ADD CONSTRAINT `meal_bookings_ibfk_2` FOREIGN KEY (`meal_rate_id`) REFERENCES `meal_rates` (`meal_rate_id`);

--
-- Constraints for table `notifications`
--
ALTER TABLE `notifications`
  ADD CONSTRAINT `notifications_ibfk_1` FOREIGN KEY (`student_id`) REFERENCES `students` (`student_id`);

--
-- Constraints for table `wallet_transactions`
--
ALTER TABLE `wallet_transactions`
  ADD CONSTRAINT `wallet_transactions_ibfk_1` FOREIGN KEY (`student_id`) REFERENCES `students` (`student_id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
