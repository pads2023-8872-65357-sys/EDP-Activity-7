-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1:3307
-- Generation Time: May 14, 2026 at 10:16 AM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `bookrentaldb`
--
DROP DATABASE IF EXISTS `bookrentaldb`;
CREATE DATABASE `bookrentaldb` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `bookrentaldb`;


DELIMITER $$
--
-- Procedures
--
CREATE PROCEDURE `RentBook` (IN `m_id` INT, IN `b_id` INT)   BEGIN
    INSERT INTO rentals (member_id, book_id, rental_date, due_date, status)
    VALUES (m_id, b_id, CURDATE(), DATE_ADD(CURDATE(), INTERVAL 7 DAY), 'Rented');

    UPDATE books
    SET available_copies = available_copies - 1
    WHERE book_id = b_id;
END$$

--
-- Functions
--
CREATE FUNCTION `CalculateLateFee` (`r_id` INT) RETURNS DECIMAL(10,2) DETERMINISTIC BEGIN
    DECLARE days_late INT;
    DECLARE fee DECIMAL(10,2);

    SELECT DATEDIFF(return_date, due_date)
    INTO days_late
    FROM rentals
    WHERE rental_id = r_id;

    IF days_late > 0 THEN
        SET fee = days_late * 10;
    ELSE
        SET fee = 0;
    END IF;

    RETURN fee;
END$$

DELIMITER ;

-- --------------------------------------------------------

--
-- Table structure for table `authors`
--

CREATE TABLE `authors` (
  `author_id` int(11) NOT NULL,
  `author_name` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `authors`
--

INSERT INTO `authors` (`author_id`, `author_name`) VALUES
(1, 'Jane Austen'),
(2, 'Agatha Christie'),
(3, 'Stephen King'),
(4, 'Dan Brown'),
(5, 'J.R.R. Tolkien'),
(6, 'J.K. Rowling'),
(7, 'George Orwell'),
(8, 'Fyodor Dostoevsky'),
(9, 'Ernest Hemingway'),
(10, 'Nicholas Sparks');

-- --------------------------------------------------------

--
-- Table structure for table `books`
--

CREATE TABLE `books` (
  `book_id` int(11) NOT NULL,
  `title` varchar(150) DEFAULT NULL,
  `author_id` int(11) DEFAULT NULL,
  `genre` varchar(50) DEFAULT NULL,
  `available_copies` int(11) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `books`
--

INSERT INTO `books` (`book_id`, `title`, `author_id`, `genre`, `available_copies`) VALUES
(1, 'Pride and Prejudice', 1, 'Romance', 5),
(2, 'Murder on the Orient Express', 2, 'Mystery', 4),
(3, 'The Shining', 3, 'Horror', 3),
(4, 'The Da Vinci Code', 4, 'Thriller', 6),
(5, 'The Hobbit', 5, 'Fantasy', 5),
(6, 'Harry Potter and the Sorcerer\'s Stone', 6, 'Fantasy', 7),
(7, '1984', 7, 'Dystopian', 4),
(8, 'Crime and Punishment', 8, 'Philosophical Fiction', 3),
(9, 'The Old Man and the Sea', 9, 'Fiction', 2),
(10, 'The Notebook', 10, 'Romance', 6);

-- --------------------------------------------------------

--
-- Table structure for table `members`
--

CREATE TABLE `members` (
  `member_id` int(11) NOT NULL,
  `first_name` varchar(50) DEFAULT NULL,
  `last_name` varchar(50) DEFAULT NULL,
  `email` varchar(100) DEFAULT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `registration_date` date DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `members`
--

INSERT INTO `members` (`member_id`, `first_name`, `last_name`, `email`, `phone`, `registration_date`) VALUES
(1, 'Mingyu', 'Dela Cruz', 'mingyu@gmail.com', '09111111111', '2025-01-01'),
(2, 'Lizzie', 'Lopez', 'lizzie@gmail.com', '09111111112', '2025-01-02'),
(3, 'Psyche', 'Reyes', 'psyche@gmail.com', '09111111113', '2025-01-03'),
(4, 'Bembem', 'Lopez', 'bembem@gmail.com', '09111111114', '2025-01-04'),
(5, 'Mark', 'Lim', 'mark@gmail.com', '09111111115', '2025-01-05'),
(6, 'Liza', 'Tan', 'liza@gmail.com', '09111111116', '2025-01-06'),
(7, 'Paul', 'Garcia', 'paul@gmail.com', '09111111117', '2025-01-07'),
(8, 'Carla', 'Gomez', 'carla@gmail.com', '09111111118', '2025-01-08'),
(9, 'Leo', 'Torres', 'leo@gmail.com', '09111111119', '2025-01-09'),
(10, 'Mia', 'Flores', 'mia@gmail.com', '09111111120', '2025-01-10');

-- --------------------------------------------------------

--
-- Table structure for table `payments`
--

CREATE TABLE `payments` (
  `payment_id` int(11) NOT NULL,
  `rental_id` int(11) DEFAULT NULL,
  `amount` decimal(10,2) DEFAULT NULL,
  `payment_date` date DEFAULT NULL,
  `payment_type` varchar(30) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `payments`
--

INSERT INTO `payments` (`payment_id`, `rental_id`, `amount`, `payment_date`, `payment_type`) VALUES
(1, 2, 0.00, '2025-02-09', 'Cash'),
(2, 4, 50.00, '2025-02-12', 'Cash'),
(3, 6, 0.00, '2025-02-11', 'GCash'),
(4, 8, 0.00, '2025-02-13', 'Card'),
(5, 10, 100.00, '2025-02-16', 'Cash'),
(6, 1, 0.00, '2025-02-10', 'Cash'),
(7, 3, 0.00, '2025-02-11', 'Card'),
(8, 5, 0.00, '2025-02-12', 'Cash'),
(9, 7, 0.00, '2025-02-13', 'GCash'),
(10, 9, 0.00, '2025-02-14', 'Card');

-- --------------------------------------------------------

--
-- Table structure for table `rentals`
--

CREATE TABLE `rentals` (
  `rental_id` int(11) NOT NULL,
  `member_id` int(11) DEFAULT NULL,
  `book_id` int(11) DEFAULT NULL,
  `rental_date` date DEFAULT NULL,
  `due_date` date DEFAULT NULL,
  `return_date` date DEFAULT NULL,
  `status` varchar(20) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `rentals`
--

INSERT INTO `rentals` (`rental_id`, `member_id`, `book_id`, `rental_date`, `due_date`, `return_date`, `status`) VALUES
(1, 1, 1, '2025-02-01', '2025-02-10', NULL, 'Rented'),
(2, 2, 2, '2025-02-01', '2025-02-10', '2025-02-09', 'Returned'),
(3, 3, 3, '2025-02-02', '2025-02-11', NULL, 'Rented'),
(4, 4, 4, '2025-02-02', '2025-02-11', '2025-02-12', 'Overdue'),
(5, 5, 5, '2025-02-03', '2025-02-12', NULL, 'Rented'),
(6, 6, 6, '2025-02-03', '2025-02-12', '2025-02-11', 'Returned'),
(7, 7, 7, '2025-02-04', '2025-02-13', NULL, 'Rented'),
(8, 8, 8, '2025-02-04', '2025-02-13', '2025-02-13', 'Returned'),
(9, 9, 9, '2025-02-05', '2025-02-14', NULL, 'Rented'),
(10, 10, 10, '2025-02-05', '2025-02-14', '2025-02-16', 'Overdue');

-- --------------------------------------------------------

--
-- Table structure for table `system_users`
--

CREATE TABLE `system_users` (
  `user_id` int(11) NOT NULL,
  `username` varchar(100) NOT NULL,
  `password` varchar(255) NOT NULL,
  `full_name` varchar(150) DEFAULT NULL,
  `email` varchar(100) DEFAULT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `role` varchar(50) DEFAULT 'staff',
  `status` int(11) DEFAULT 1,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  `updated_at` timestamp NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `system_users`
--

INSERT INTO `system_users` (`user_id`, `username`, `password`, `full_name`, `email`, `phone`, `role`, `status`, `created_at`, `updated_at`) VALUES
(1, 'admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Administrator', 'admin@bookrent.com', '09123456788', 'admin', 1, '2026-05-09 14:22:56', '2026-05-09 14:26:49'),
(2, 'staff1', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Staff1', 'staff1@bookrent.com', '09123456789', 'staff', 1, '2026-05-09 14:24:33', '2026-05-09 14:25:18'),
(10, 'staff2', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Staff two', 'staff2@bookrent.com', '09123456789', 'staff', 0, '2026-05-09 14:46:24', '2026-05-09 14:47:30');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `authors`
--
ALTER TABLE `authors`
  ADD PRIMARY KEY (`author_id`);

--
-- Indexes for table `books`
--
ALTER TABLE `books`
  ADD PRIMARY KEY (`book_id`),
  ADD KEY `author_id` (`author_id`);

--
-- Indexes for table `members`
--
ALTER TABLE `members`
  ADD PRIMARY KEY (`member_id`),
  ADD UNIQUE KEY `email` (`email`);

--
-- Indexes for table `payments`
--
ALTER TABLE `payments`
  ADD PRIMARY KEY (`payment_id`),
  ADD UNIQUE KEY `rental_id` (`rental_id`);

--
-- Indexes for table `rentals`
--
ALTER TABLE `rentals`
  ADD PRIMARY KEY (`rental_id`),
  ADD KEY `member_id` (`member_id`),
  ADD KEY `book_id` (`book_id`);

--
-- Indexes for table `system_users`
--
ALTER TABLE `system_users`
  ADD PRIMARY KEY (`user_id`),
  ADD UNIQUE KEY `username` (`username`),
  ADD KEY `idx_username` (`username`),
  ADD KEY `idx_status` (`status`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `authors`
--
ALTER TABLE `authors`
  MODIFY `author_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `books`
--
ALTER TABLE `books`
  MODIFY `book_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `members`
--
ALTER TABLE `members`
  MODIFY `member_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `payments`
--
ALTER TABLE `payments`
  MODIFY `payment_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `rentals`
--
ALTER TABLE `rentals`
  MODIFY `rental_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `system_users`
--
ALTER TABLE `system_users`
  MODIFY `user_id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `books`
--
ALTER TABLE `books`
  ADD CONSTRAINT `books_ibfk_1` FOREIGN KEY (`author_id`) REFERENCES `authors` (`author_id`);

--
-- Constraints for table `payments`
--
ALTER TABLE `payments`
  ADD CONSTRAINT `payments_ibfk_1` FOREIGN KEY (`rental_id`) REFERENCES `rentals` (`rental_id`);

--
-- Constraints for table `rentals`
--
ALTER TABLE `rentals`
  ADD CONSTRAINT `rentals_ibfk_1` FOREIGN KEY (`member_id`) REFERENCES `members` (`member_id`),
  ADD CONSTRAINT `rentals_ibfk_2` FOREIGN KEY (`book_id`) REFERENCES `books` (`book_id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
