-- By Jake Krumsiek

CREATE DATABASE FlightDB;
GO

USE FlightDB;

CREATE TABLE SEAT
(
    SeatID int PRIMARY KEY,
    FlightID int,
    SeatNumber varchar(10),
    SeatPosition varchar(10),
    SeatPrice decimal(8, 2),
    IsAvailable bit
);

INSERT INTO SEAT (SeatID, FlightID, SeatNumber, SeatPosition, SeatPrice, IsAvailable) VALUES
(85, 1, '1A', 'Window', 631.00, 1),
(86, 1, '1B', 'Middle', 631.00, 1),
(87, 1, '1C', 'Aisle', 631.00, 1),
(88, 1, '1D', 'Aisle', 631.00, 1),
(89, 1, '1E', 'Middle', 631.00, 1),
(90, 1, '1F', 'Window', 631.00, 1),
(91, 1, '2A', 'Window', 631.00, 1),
(92, 1, '2B', 'Middle', 631.00, 1),
(93, 1, '2C', 'Aisle', 631.00, 1),
(94, 1, '2D', 'Aisle', 631.00, 1),
(95, 1, '2E', 'Middle', 631.00, 1),
(96, 1, '2F', 'Window', 631.00, 1),
(97, 1, '3A', 'Window', 631.00, 1),
(98, 1, '3B', 'Middle', 631.00, 0),
(99, 1, '3C', 'Aisle', 631.00, 0),
(100, 1, '3D', 'Aisle', 631.00, 1),
(101, 1, '3E', 'Middle', 631.00, 1),
(102, 1, '3F', 'Window', 631.00, 1),
(103, 1, '4A', 'Window', 631.00, 0),
(104, 1, '4B', 'Middle', 631.00, 0),
(105, 1, '4C', 'Aisle', 631.00, 1),
(106, 1, '4D', 'Aisle', 631.00, 1),
(107, 1, '4E', 'Middle', 631.00, 1),
(108, 1, '4F', 'Window', 631.00, 1),
(109, 1, '5A', 'Window', 631.00, 1),
(110, 1, '5B', 'Middle', 631.00, 1),
(111, 1, '5C', 'Aisle', 631.00, 1),
(112, 1, '5D', 'Aisle', 631.00, 1),
(113, 1, '5E', 'Middle', 631.00, 1),
(114, 1, '5F', 'Window', 631.00, 1),
(115, 1, '6A', 'Window', 631.00, 1),
(116, 1, '6B', 'Middle', 631.00, 1),
(117, 1, '6C', 'Aisle', 631.00, 1),
(118, 1, '6D', 'Aisle', 631.00, 1),
(119, 1, '6E', 'Middle', 631.00, 1),
(120, 1, '6F', 'Window', 631.00, 1),
(121, 1, '7A', 'Window', 631.00, 1),
(122, 1, '7B', 'Middle', 631.00, 1),
(123, 1, '7C', 'Aisle', 631.00, 1),
(124, 1, '7D', 'Aisle', 631.00, 1),
(125, 1, '7E', 'Middle', 631.00, 1),
(126, 1, '7F', 'Window', 631.00, 1),
(127, 1, '8A', 'Window', 631.00, 1),
(128, 1, '8B', 'Middle', 631.00, 1),
(129, 1, '8C', 'Aisle', 631.00, 1),
(130, 1, '8D', 'Aisle', 631.00, 0),
(131, 1, '8E', 'Middle', 631.00, 0),
(132, 1, '8F', 'Window', 631.00, 0),
(133, 1, '9A', 'Window', 631.00, 1),
(134, 1, '9B', 'Middle', 631.00, 1),
(135, 1, '9C', 'Aisle', 631.00, 1),
(136, 1, '9D', 'Aisle', 631.00, 1),
(137, 1, '9E', 'Middle', 631.00, 1),
(138, 1, '9F', 'Window', 631.00, 1),
(139, 1, '10A', 'Window', 631.00, 1),
(140, 1, '10B', 'Middle', 631.00, 1),
(141, 1, '10C', 'Aisle', 631.00, 1),
(142, 1, '10D', 'Aisle', 631.00, 1),
(143, 1, '10E', 'Middle', 631.00, 1),
(144, 1, '10F', 'Window', 631.00, 1),
(145, 1, '11A', 'Window', 631.00, 1),
(146, 1, '11B', 'Middle', 631.00, 1),
(147, 1, '11C', 'Aisle', 631.00, 1),
(148, 1, '11D', 'Aisle', 631.00, 1),
(149, 1, '11E', 'Middle', 631.00, 1),
(150, 1, '11F', 'Window', 631.00, 1),
(151, 1, '12A', 'Window', 631.00, 0),
(152, 1, '12B', 'Middle', 631.00, 0),
(153, 1, '12C', 'Aisle', 631.00, 0),
(154, 1, '12D', 'Aisle', 631.00, 0),
(155, 1, '12E', 'Middle', 631.00, 0),
(156, 1, '12F', 'Window', 631.00, 0);
GO

CREATE PROCEDURE GetSeats
    @FlightID int
AS
    SELECT SeatNumber, SeatPosition, SeatPrice, IsAvailable
    FROM SEAT
    WHERE FlightID = @FlightID
    ORDER BY SeatID;
GO

CREATE PROCEDURE ReserveSeat
    @FlightID int,
    @SeatNumber varchar(10)
AS
    UPDATE SEAT
    SET IsAvailable = 0
    WHERE FlightID = @FlightID AND SeatNumber = @SeatNumber;
GO

CREATE TABLE JakeFlightRegressionData
(
    ObservationID int IDENTITY PRIMARY KEY,
    X1 float,
    X2 float,
    Y float
);

INSERT INTO JakeFlightRegressionData (X1, X2, Y) VALUES
(67, 175, 418),
(66, 166, 418),
(65, 160, 428),
(64, 164, 428),
(63, 163, 429),
(62, 163, 429),
(61, 162, 428),
(60, 161, 428),
(59, 161, 438),
(58, 161, 438),
(57, 162, 438),
(56, 161, 448),
(55, 159, 438),
(54, 159, 438),
(53, 157, 438),
(52, 153, 438),
(51, 148, 438),
(50, 148, 438),
(49, 148, 438),
(48, 147, 438),
(47, 146, 438),
(46, 145, 438),
(45, 142, 448),
(44, 140, 453),
(43, 138, 453),
(42, 140, 453),
(41, 140, 453),
(40, 141, 438),
(39, 139, 438),
(38, 140, 448),
(37, 136, 438),
(36, 132, 438),
(35, 129, 438),
(34, 128, 438),
(33, 129, 448),
(32, 129, 458),
(31, 128, 468),
(30, 127, 488),
(29, 127, 488),
(28, 127, 488),
(27, 125, 488),
(26, 122, 488),
(25, 125, 488),
(24, 124, 488),
(23, 119, 488),
(22, 118, 488),
(21, 118, 488),
(20, 115, 538),
(19, 106, 538),
(18, 108, 538),
(17, 105, 538),
(16, 101, 538),
(15, 98, 629),
(14, 101, 669),
(13, 104, 669),
(12, 97, 626),
(11, 96, 626),
(10, 95, 631),
(9, 91, 631),
(8, 92, 641),
(7, 89, 651),
(6, 89, 651),
(5, 90, 674),
(4, 81, 636),
(3, 80, 679),
(2, 78, 727),
(1, 86, 789),
(0, 78, 820);
GO

CREATE PROCEDURE GetJakeFlightRegressionData
AS
    SELECT X1, X2, Y
    FROM JakeFlightRegressionData
    ORDER BY ObservationID;
GO

CREATE PROCEDURE InsertJakeFlightRegressionData
    @X1 float,
    @X2 float,
    @Y float
AS
    INSERT INTO JakeFlightRegressionData (X1, X2, Y)
    VALUES (@X1, @X2, @Y);
GO

CREATE TABLE RegressionCoefficients
(
    FlightID int,
    A float,
    B1 float,
    B2 float
);
GO

CREATE PROCEDURE SaveRegressionCoefficients
    @FlightID int,
    @A float,
    @B1 float,
    @B2 float
AS
    DELETE FROM RegressionCoefficients
    WHERE FlightID = @FlightID;

    INSERT INTO RegressionCoefficients (FlightID, A, B1, B2)
    VALUES (@FlightID, @A, @B1, @B2);
