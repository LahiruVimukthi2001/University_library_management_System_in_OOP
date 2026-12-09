-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 08, 2026 at 04:57 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `university_library`
--

-- --------------------------------------------------------

--
-- Table structure for table `libraryitems`
--

CREATE TABLE `libraryitems` (
  `ItemId` int(11) NOT NULL,
  `Title` varchar(200) NOT NULL,
  `AuthorOrPublisher` varchar(200) NOT NULL,
  `ItemType` varchar(20) NOT NULL,
  `ISBN` varchar(20) DEFAULT NULL,
  `Volume` int(11) DEFAULT NULL,
  `IsAvailable` tinyint(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `libraryitems`
--

INSERT INTO `libraryitems` (`ItemId`, `Title`, `AuthorOrPublisher`, `ItemType`, `ISBN`, `Volume`, `IsAvailable`) VALUES
(1, 'C# Programming', 'John Smith', 'Book', '9780131103627', NULL, 0),
(2, 'Java Programming', 'James Gosling', 'Book', '9780134685991', NULL, 0),
(3, 'Database Systems', 'Thomas Connolly', 'Book', '9780321197849', NULL, 0),
(4, 'IT Research Journal', 'University Publisher', 'Journal', NULL, 5, 1),
(5, 'Computer Science Review', 'Academic Publisher', 'Journal', NULL, 3, 1),
(6, 'Software Process Management', 'Srimal Perera', 'Book', '9780137689941', NULL, 1),
(7, 'Machine Learning Techniques', 'Roshell Fernando', 'Journal', NULL, 7, 1);

-- --------------------------------------------------------

--
-- Table structure for table `loans`
--

CREATE TABLE `loans` (
  `LoanId` int(11) NOT NULL,
  `MemberId` int(11) NOT NULL,
  `ItemId` int(11) NOT NULL,
  `BorrowDate` datetime NOT NULL,
  `DueDate` datetime NOT NULL,
  `ReturnDate` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `loans`
--

INSERT INTO `loans` (`LoanId`, `MemberId`, `ItemId`, `BorrowDate`, `DueDate`, `ReturnDate`) VALUES
(1, 1, 1, '2026-11-29 21:17:56', '2026-12-21 21:17:56', '2026-12-05 19:30:25'),
(2, 1, 2, '2026-12-02 19:13:15', '2026-12-24 19:13:15', '2026-12-05 19:30:20'),
(3, 2, 4, '2026-12-02 19:26:48', '2026-12-24 19:26:48', '2026-12-02 19:39:32'),
(4, 1, 5, '2026-12-02 19:42:19', '2026-12-24 19:42:19', '2026-12-05 19:30:14'),
(5, 4, 1, '2026-12-05 20:25:16', '2026-12-27 20:25:16', '2026-12-05 20:42:21'),
(6, 4, 3, '2026-12-05 20:26:01', '2026-12-27 20:26:01', '2026-12-06 15:33:38'),
(7, 4, 6, '2026-12-05 20:26:19', '2026-12-27 20:26:19', '2026-12-06 15:35:53'),
(8, 4, 7, '2026-12-05 20:45:01', '2026-12-27 20:45:01', '2026-12-06 15:36:28'),
(9, 4, 6, '2026-12-06 15:39:11', '2026-12-28 15:39:11', '2026-12-06 15:47:49'),
(10, 4, 7, '2026-12-06 15:39:37', '2026-12-28 15:39:37', '2026-12-06 15:45:04'),
(11, 4, 1, '2026-12-06 15:53:41', '2026-12-28 15:53:41', NULL),
(12, 4, 2, '2026-12-06 15:54:09', '2026-12-28 15:54:09', NULL),
(13, 4, 3, '2026-12-06 15:54:22', '2026-12-28 15:54:22', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `members`
--

CREATE TABLE `members` (
  `MemberId` int(11) NOT NULL,
  `FullName` varchar(150) NOT NULL,
  `Email` varchar(150) DEFAULT NULL,
  `PhoneNumber` varchar(20) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `members`
--

INSERT INTO `members` (`MemberId`, `FullName`, `Email`, `PhoneNumber`) VALUES
(1, 'Kamal Perera', 'kamal@gmail.com', '0771234567'),
(2, 'Nimal Silva', 'nimal@gmail.com', '0711234567'),
(3, 'kasun perera', 'kasun@gmail.com', '0715896324'),
(4, 'Lahiru Vimukthi', 'lahiru@gmail.com', '0775894267');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `libraryitems`
--
ALTER TABLE `libraryitems`
  ADD PRIMARY KEY (`ItemId`);

--
-- Indexes for table `loans`
--
ALTER TABLE `loans`
  ADD PRIMARY KEY (`LoanId`),
  ADD KEY `FK_Loan_Member` (`MemberId`),
  ADD KEY `FK_Loan_Item` (`ItemId`);

--
-- Indexes for table `members`
--
ALTER TABLE `members`
  ADD PRIMARY KEY (`MemberId`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `libraryitems`
--
ALTER TABLE `libraryitems`
  MODIFY `ItemId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `loans`
--
ALTER TABLE `loans`
  MODIFY `LoanId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `members`
--
ALTER TABLE `members`
  MODIFY `MemberId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `loans`
--
ALTER TABLE `loans`
  ADD CONSTRAINT `FK_Loan_Item` FOREIGN KEY (`ItemId`) REFERENCES `libraryitems` (`ItemId`),
  ADD CONSTRAINT `FK_Loan_Member` FOREIGN KEY (`MemberId`) REFERENCES `members` (`MemberId`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
