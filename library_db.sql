-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Mar 10, 2026 at 05:46 PM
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
-- Database: `library_db`
--

-- --------------------------------------------------------

--
-- Table structure for table `bookissues`
--

CREATE TABLE `bookissues` (
  `Id` int(11) NOT NULL,
  `BookId` int(11) NOT NULL,
  `MemberId` int(11) NOT NULL,
  `IssueDate` datetime(6) NOT NULL,
  `DueDate` datetime(6) NOT NULL,
  `ReturnDate` datetime(6) DEFAULT NULL,
  `Status` longtext NOT NULL,
  `Fine` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Table structure for table `books`
--

CREATE TABLE `books` (
  `Id` int(11) NOT NULL,
  `Title` varchar(200) NOT NULL,
  `Author` varchar(150) NOT NULL,
  `ISBN` varchar(20) NOT NULL,
  `Genre` varchar(50) NOT NULL,
  `PublishedYear` int(11) NOT NULL,
  `TotalCopies` int(11) NOT NULL,
  `AvailableCopies` int(11) NOT NULL,
  `Description` varchar(1000) DEFAULT NULL,
  `CoverImageUrl` varchar(500) DEFAULT NULL,
  `AddedDate` datetime(6) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `books`
--

INSERT INTO `books` (`Id`, `Title`, `Author`, `ISBN`, `Genre`, `PublishedYear`, `TotalCopies`, `AvailableCopies`, `Description`, `CoverImageUrl`, `AddedDate`) VALUES
(1, 'The Great Gatsby', 'F. Scott Fitzgerald', '978-0743273565', 'Fiction', 1925, 5, 5, 'A story of the mysteriously wealthy Jay Gatsby and his love for Daisy Buchanan.', NULL, '2026-01-01 00:00:00.000000'),
(2, 'To Kill a Mockingbird', 'Harper Lee', '978-0061120084', 'Fiction', 1960, 3, 3, 'The unforgettable novel of a childhood in a sleepy Southern town.', NULL, '2026-01-01 00:00:00.000000'),
(3, '1984', 'George Orwell', '978-0451524935', 'Dystopian', 1949, 4, 4, 'A dystopian social science fiction novel and cautionary tale about the dangers of totalitarianism.', NULL, '2026-01-01 00:00:00.000000'),
(4, 'Clean Code', 'Robert C. Martin', '978-0132350884', 'Technology', 2008, 2, 2, 'A handbook of agile software craftsmanship.', NULL, '2026-01-01 00:00:00.000000'),
(5, 'The Pragmatic Programmer', 'David Thomas & Andrew Hunt', '978-0135957059', 'Technology', 2019, 3, 3, 'Your journey to mastery in software development.', NULL, '2026-01-01 00:00:00.000000');

-- --------------------------------------------------------

--
-- Table structure for table `members`
--

CREATE TABLE `members` (
  `Id` int(11) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Email` longtext NOT NULL,
  `Phone` varchar(15) NOT NULL,
  `Address` varchar(300) DEFAULT NULL,
  `MembershipDate` datetime(6) NOT NULL,
  `MembershipType` longtext NOT NULL,
  `IsActive` tinyint(1) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `members`
--

INSERT INTO `members` (`Id`, `Name`, `Email`, `Phone`, `Address`, `MembershipDate`, `MembershipType`, `IsActive`) VALUES
(1, 'Rahul Sharma', 'rahul@email.com', '9876543210', '123 Main St, Mumbai', '2026-01-15 00:00:00.000000', 'Premium', 1),
(2, 'Priya Patel', 'priya@email.com', '9876543211', '456 Oak Ave, Delhi', '2026-02-01 00:00:00.000000', 'Student', 1),
(3, 'Amit Kumar', 'amit@email.com', '9876543212', '789 Pine Rd, Bangalore', '2026-02-20 00:00:00.000000', 'Standard', 1);

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `Id` int(11) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `Email` longtext NOT NULL,
  `Password` varchar(100) NOT NULL,
  `Role` longtext NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`Id`, `Name`, `Email`, `Password`, `Role`) VALUES
(1, 'Admin', 'admin@library.com', 'admin123', 'Admin');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `bookissues`
--
ALTER TABLE `bookissues`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_BookIssues_BookId` (`BookId`),
  ADD KEY `IX_BookIssues_MemberId` (`MemberId`);

--
-- Indexes for table `books`
--
ALTER TABLE `books`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `members`
--
ALTER TABLE `members`
  ADD PRIMARY KEY (`Id`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`Id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `bookissues`
--
ALTER TABLE `bookissues`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `books`
--
ALTER TABLE `books`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `members`
--
ALTER TABLE `members`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `bookissues`
--
ALTER TABLE `bookissues`
  ADD CONSTRAINT `FK_BookIssues_Books_BookId` FOREIGN KEY (`BookId`) REFERENCES `books` (`Id`),
  ADD CONSTRAINT `FK_BookIssues_Members_MemberId` FOREIGN KEY (`MemberId`) REFERENCES `members` (`Id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
