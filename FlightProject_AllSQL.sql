-- By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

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

-- JetBlue B6 2029 Main seats, estimated for departure day (2026-11-15). Starts from JetBlue's live seat map on 2026-11-04 (23 open), then sold at the Oct 14 to Nov 4 pace, a bit faster as the fare rose, to 8 open middle seats. Price is the last Main fare the tracker saw, $449 on 2026-11-14.
INSERT INTO SEAT (SeatID, FlightID, SeatNumber, SeatPosition, SeatPrice, IsAvailable) VALUES
(1, 2, '14A', 'Window', 449.00, 0),
(2, 2, '14B', 'Middle', 449.00, 0),
(3, 2, '14C', 'Aisle', 449.00, 0),
(4, 2, '14D', 'Aisle', 449.00, 0),
(5, 2, '14E', 'Middle', 449.00, 0),
(6, 2, '14F', 'Window', 449.00, 0),
(7, 2, '15A', 'Window', 449.00, 0),
(8, 2, '15B', 'Middle', 449.00, 0),
(9, 2, '15C', 'Aisle', 449.00, 0),
(10, 2, '15D', 'Aisle', 449.00, 0),
(11, 2, '15E', 'Middle', 449.00, 0),
(12, 2, '15F', 'Window', 449.00, 0),
(13, 2, '16A', 'Window', 449.00, 0),
(14, 2, '16B', 'Middle', 449.00, 0),
(15, 2, '16C', 'Aisle', 449.00, 0),
(16, 2, '16D', 'Aisle', 449.00, 0),
(17, 2, '16E', 'Middle', 449.00, 0),
(18, 2, '16F', 'Window', 449.00, 0),
(19, 2, '17A', 'Window', 449.00, 0),
(20, 2, '17B', 'Middle', 449.00, 0),
(21, 2, '17C', 'Aisle', 449.00, 0),
(22, 2, '17D', 'Aisle', 449.00, 0),
(23, 2, '17E', 'Middle', 449.00, 0),
(24, 2, '17F', 'Window', 449.00, 0),
(25, 2, '18A', 'Window', 449.00, 0),
(26, 2, '18B', 'Middle', 449.00, 0),
(27, 2, '18C', 'Aisle', 449.00, 0),
(28, 2, '18D', 'Aisle', 449.00, 0),
(29, 2, '18E', 'Middle', 449.00, 1),
(30, 2, '18F', 'Window', 449.00, 0),
(31, 2, '19A', 'Window', 449.00, 0),
(32, 2, '19B', 'Middle', 449.00, 0),
(33, 2, '19C', 'Aisle', 449.00, 0),
(34, 2, '19D', 'Aisle', 449.00, 0),
(35, 2, '19E', 'Middle', 449.00, 0),
(36, 2, '19F', 'Window', 449.00, 0),
(37, 2, '20A', 'Window', 449.00, 0),
(38, 2, '20B', 'Middle', 449.00, 0),
(39, 2, '20C', 'Aisle', 449.00, 0),
(40, 2, '20D', 'Aisle', 449.00, 0),
(41, 2, '20E', 'Middle', 449.00, 0),
(42, 2, '20F', 'Window', 449.00, 0),
(43, 2, '21A', 'Window', 449.00, 0),
(44, 2, '21B', 'Middle', 449.00, 0),
(45, 2, '21C', 'Aisle', 449.00, 0),
(46, 2, '21D', 'Aisle', 449.00, 0),
(47, 2, '21E', 'Middle', 449.00, 1),
(48, 2, '21F', 'Window', 449.00, 0),
(49, 2, '22A', 'Window', 449.00, 0),
(50, 2, '22B', 'Middle', 449.00, 1),
(51, 2, '22C', 'Aisle', 449.00, 0),
(52, 2, '22D', 'Aisle', 449.00, 0),
(53, 2, '22E', 'Middle', 449.00, 1),
(54, 2, '22F', 'Window', 449.00, 0),
(55, 2, '23A', 'Window', 449.00, 0),
(56, 2, '23B', 'Middle', 449.00, 0),
(57, 2, '23C', 'Aisle', 449.00, 0),
(58, 2, '23D', 'Aisle', 449.00, 0),
(59, 2, '23E', 'Middle', 449.00, 1),
(60, 2, '23F', 'Window', 449.00, 0),
(61, 2, '24A', 'Window', 449.00, 0),
(62, 2, '24B', 'Middle', 449.00, 1),
(63, 2, '24C', 'Aisle', 449.00, 0),
(64, 2, '24D', 'Aisle', 449.00, 0),
(65, 2, '24E', 'Middle', 449.00, 1),
(66, 2, '24F', 'Window', 449.00, 0),
(67, 2, '25A', 'Window', 449.00, 0),
(68, 2, '25B', 'Middle', 449.00, 0),
(69, 2, '25C', 'Aisle', 449.00, 0),
(70, 2, '25D', 'Aisle', 449.00, 0),
(71, 2, '25E', 'Middle', 449.00, 0),
(72, 2, '25F', 'Window', 449.00, 0),
(73, 2, '26A', 'Window', 449.00, 0),
(74, 2, '26B', 'Middle', 449.00, 0),
(75, 2, '26C', 'Aisle', 449.00, 0),
(76, 2, '26D', 'Aisle', 449.00, 0),
(77, 2, '26E', 'Middle', 449.00, 1),
(78, 2, '26F', 'Window', 449.00, 0),
(79, 2, '27A', 'Window', 449.00, 0),
(80, 2, '27B', 'Middle', 449.00, 0),
(81, 2, '27C', 'Aisle', 449.00, 0),
(82, 2, '27D', 'Aisle', 449.00, 0),
(83, 2, '27E', 'Middle', 449.00, 0),
(84, 2, '27F', 'Window', 449.00, 0);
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

CREATE TABLE DylanFlightRegressionData
(
    ObservationID int IDENTITY PRIMARY KEY,
    X1 float,
    X2 float,
    Y float
);

INSERT INTO DylanFlightRegressionData (X1, X2, Y) VALUES
(67, 66, 194),
(67, 66, 194),
(67, 66, 194),
(66, 66, 194),
(65, 66, 204),
(65, 66, 145),
(64, 66, 145),
(64, 64, 145),
(64, 64, 145),
(63, 64, 145),
(63, 64, 145),
(62, 64, 145),
(62, 64, 145),
(61, 64, 145),
(61, 63, 145),
(60, 63, 145),
(60, 63, 145),
(59, 63, 249),
(59, 63, 145),
(58, 63, 249),
(58, 63, 145),
(57, 63, 145),
(57, 63, 145),
(56, 63, 249),
(56, 63, 145),
(56, 63, 145),
(55, 63, 249),
(55, 62, 145),
(54, 62, 249),
(54, 62, 145),
(53, 62, 145),
(53, 59, 145),
(52, 59, 145),
(52, 59, 145),
(51, 59, 249),
(51, 59, 145),
(50, 59, 249),
(50, 59, 249),
(49, 59, 249),
(49, 59, 249),
(48, 59, 249),
(48, 55, 249),
(47, 55, 249),
(47, 55, 249),
(46, 55, 249),
(46, 55, 249),
(45, 55, 249),
(45, 55, 249),
(44, 55, 249),
(44, 55, 249),
(43, 55, 249),
(43, 55, 249),
(42, 55, 249),
(42, 55, 249),
(41, 55, 249),
(41, 54, 249),
(40, 54, 249),
(40, 54, 249),
(39, 54, 249),
(39, 54, 249),
(38, 53, 249),
(38, 53, 249),
(37, 53, 249),
(37, 53, 249),
(37, 53, 249),
(36, 53, 249),
(36, 53, 249),
(35, 53, 249),
(35, 53, 249),
(34, 53, 249),
(34, 50, 249),
(33, 50, 249),
(33, 50, 249),
(32, 49, 249);

-- Oct 14 evening to Nov 14: prices are real tracker readings. JetBlue stopped publishing seat counts, so seats (X2) are estimated, going from the last tracked count (49 on Oct 14) through JetBlue's seat map on Nov 4 (23 open) down to 10 the day before the flight.
INSERT INTO DylanFlightRegressionData (X1, X2, Y) VALUES
(32, 49, 204),
(31, 48, 214),
(31, 48, 214),
(30, 47, 214),
(30, 47, 214),
(29, 46, 214),
(29, 46, 239),
(28, 44, 214),
(28, 44, 214),
(27, 43, 214),
(27, 43, 214),
(26, 42, 214),
(26, 42, 214),
(25, 41, 214),
(25, 41, 224),
(24, 39, 224),
(24, 39, 224),
(23, 38, 224),
(23, 38, 224),
(22, 37, 224),
(22, 37, 224),
(21, 36, 224),
(21, 36, 224),
(20, 34, 249),
(20, 34, 249),
(19, 33, 249),
(19, 33, 249),
(18, 32, 249),
(18, 32, 249),
(17, 31, 249),
(17, 31, 249),
(16, 29, 249),
(16, 29, 249),
(15, 28, 249),
(15, 28, 249),
(14, 27, 249),
(14, 27, 249),
(13, 26, 289),
(13, 26, 289),
(12, 24, 289),
(12, 24, 289),
(11, 23, 289),
(11, 23, 294),
(10, 22, 294),
(10, 22, 334),
(9, 21, 294),
(9, 21, 334),
(8, 19, 294),
(8, 19, 334),
(7, 18, 294),
(7, 18, 334),
(6, 17, 394),
(6, 17, 394),
(5, 16, 394),
(5, 16, 394),
(4, 14, 384),
(4, 14, 384),
(3, 13, 384),
(3, 13, 384),
(2, 12, 449),
(2, 12, 449),
(1, 10, 449);
GO

CREATE PROCEDURE GetDylanFlightRegressionData
AS
    SELECT X1, X2, Y
    FROM DylanFlightRegressionData
    ORDER BY ObservationID;
GO

CREATE PROCEDURE InsertDylanFlightRegressionData
    @X1 float,
    @X2 float,
    @Y float
AS
    INSERT INTO DylanFlightRegressionData (X1, X2, Y)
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
