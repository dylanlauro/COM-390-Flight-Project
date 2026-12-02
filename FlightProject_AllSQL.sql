-- By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

IF DB_ID(N'FlightDB') IS NULL
    CREATE DATABASE FlightDB;
GO

USE [FlightDB];
GO

IF OBJECT_ID(N'dbo.FLIGHT', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.FLIGHT
    (
        FlightID int NOT NULL PRIMARY KEY,
        Airline nvarchar(50) NOT NULL,
        FlightNumber nvarchar(10) NOT NULL,
        Origin char(3) NOT NULL,
        Destination char(3) NOT NULL,
        DepartureDate date NOT NULL,
        Cabin nvarchar(20) NOT NULL
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.FLIGHT)
BEGIN
    INSERT INTO dbo.FLIGHT (FlightID, Airline, FlightNumber, Origin, Destination, DepartureDate, Cabin)
    VALUES
        (1, 'American Airlines', 'AA 2831', 'ATL', 'LAX', '2026-11-15', 'Main Plus'),
        (2, 'JetBlue', 'B6 2029', 'JFK', 'RSW', '2026-11-15', 'Main');
END;
GO

IF OBJECT_ID(N'dbo.SEAT', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SEAT
    (
        SeatID int NOT NULL PRIMARY KEY,
        FlightID int NOT NULL,
        SeatNumber nvarchar(10) NOT NULL,
        SeatPosition nvarchar(10) NOT NULL,
        SeatPrice decimal(8, 2) NOT NULL,
        IsAvailable bit NOT NULL,
        UNIQUE (FlightID, SeatNumber),
        FOREIGN KEY (FlightID) REFERENCES dbo.FLIGHT (FlightID)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.SEAT WHERE FlightID = 1)
BEGIN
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
END;
GO

-- JetBlue B6 2029 Main seats, estimated for departure day (2026-11-15). Starts from JetBlue's live seat map on 2026-11-04 (23 open), then sold at the Oct 14 to Nov 4 pace, a bit faster as the fare rose, to 8 open middle seats. Price is the last Main fare the tracker saw, $449 on 2026-11-14.
IF NOT EXISTS (SELECT 1 FROM dbo.SEAT WHERE FlightID = 2)
BEGIN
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
END;
GO

IF OBJECT_ID(N'dbo.JakeFlightRegressionData', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.JakeFlightRegressionData
    (
        FlightID int NOT NULL,
        ObservationID int NOT NULL,
        X1 float NOT NULL,
        X2 float NOT NULL,
        Y float NOT NULL,
        PRIMARY KEY (FlightID, ObservationID),
        FOREIGN KEY (FlightID) REFERENCES dbo.FLIGHT (FlightID)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.JakeFlightRegressionData WHERE FlightID = 1)
BEGIN
    INSERT INTO dbo.JakeFlightRegressionData (FlightID, ObservationID, X1, X2, Y)
    VALUES
        (1, 1, 67, 175, 418),
        (1, 2, 66, 166, 418),
        (1, 3, 65, 160, 428),
        (1, 4, 64, 164, 428),
        (1, 5, 63, 163, 429),
        (1, 6, 62, 163, 429),
        (1, 7, 61, 162, 428),
        (1, 8, 60, 161, 428),
        (1, 9, 59, 161, 438),
        (1, 10, 58, 161, 438),
        (1, 11, 57, 162, 438),
        (1, 12, 56, 161, 448),
        (1, 13, 55, 159, 438),
        (1, 14, 54, 159, 438),
        (1, 15, 53, 157, 438),
        (1, 16, 52, 153, 438),
        (1, 17, 51, 148, 438),
        (1, 18, 50, 148, 438),
        (1, 19, 49, 148, 438),
        (1, 20, 48, 147, 438),
        (1, 21, 47, 146, 438),
        (1, 22, 46, 145, 438),
        (1, 23, 45, 142, 448),
        (1, 24, 44, 140, 453),
        (1, 25, 43, 138, 453),
        (1, 26, 42, 140, 453),
        (1, 27, 41, 140, 453),
        (1, 28, 40, 141, 438),
        (1, 29, 39, 139, 438),
        (1, 30, 38, 140, 448),
        (1, 31, 37, 136, 438),
        (1, 32, 36, 132, 438),
        (1, 33, 35, 129, 438),
        (1, 34, 34, 128, 438),
        (1, 35, 33, 129, 448),
        (1, 36, 32, 129, 458),
        (1, 37, 31, 128, 468),
        (1, 38, 30, 127, 488),
        (1, 39, 29, 127, 488),
        (1, 40, 28, 127, 488),
        (1, 41, 27, 125, 488),
        (1, 42, 26, 122, 488),
        (1, 43, 25, 125, 488),
        (1, 44, 24, 124, 488),
        (1, 45, 23, 119, 488),
        (1, 46, 22, 118, 488),
        (1, 47, 21, 118, 488),
        (1, 48, 20, 115, 538),
        (1, 49, 19, 106, 538),
        (1, 50, 18, 108, 538),
        (1, 51, 17, 105, 538),
        (1, 52, 16, 101, 538),
        (1, 53, 15, 98, 629),
        (1, 54, 14, 101, 669),
        (1, 55, 13, 104, 669),
        (1, 56, 12, 97, 626),
        (1, 57, 11, 96, 626),
        (1, 58, 10, 95, 631),
        (1, 59, 9, 91, 631);
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetJakeFlightRegressionData
AS
BEGIN
    SELECT X1, X2, Y
    FROM dbo.JakeFlightRegressionData
    WHERE FlightID = 1
    ORDER BY ObservationID;
END;
GO

IF OBJECT_ID(N'dbo.DylanFlightRegressionData', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DylanFlightRegressionData
    (
        FlightID int NOT NULL,
        ObservationID int NOT NULL,
        X1 float NOT NULL,
        X2 float NOT NULL,
        Y float NOT NULL,
        PRIMARY KEY (FlightID, ObservationID),
        FOREIGN KEY (FlightID) REFERENCES dbo.FLIGHT (FlightID)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.DylanFlightRegressionData WHERE FlightID = 2)
BEGIN
    INSERT INTO dbo.DylanFlightRegressionData (FlightID, ObservationID, X1, X2, Y)
    VALUES
        (2, 1, 67, 66, 194),
        (2, 2, 67, 66, 194),
        (2, 3, 67, 66, 194),
        (2, 4, 66, 66, 194),
        (2, 5, 65, 66, 204),
        (2, 6, 65, 66, 145),
        (2, 7, 64, 66, 145),
        (2, 8, 64, 64, 145),
        (2, 9, 64, 64, 145),
        (2, 10, 63, 64, 145),
        (2, 11, 63, 64, 145),
        (2, 12, 62, 64, 145),
        (2, 13, 62, 64, 145),
        (2, 14, 61, 64, 145),
        (2, 15, 61, 63, 145),
        (2, 16, 60, 63, 145),
        (2, 17, 60, 63, 145),
        (2, 18, 59, 63, 249),
        (2, 19, 59, 63, 145),
        (2, 20, 58, 63, 249),
        (2, 21, 58, 63, 145),
        (2, 22, 57, 63, 145),
        (2, 23, 57, 63, 145),
        (2, 24, 56, 63, 249),
        (2, 25, 56, 63, 145),
        (2, 26, 56, 63, 145),
        (2, 27, 55, 63, 249),
        (2, 28, 55, 62, 145),
        (2, 29, 54, 62, 249),
        (2, 30, 54, 62, 145),
        (2, 31, 53, 62, 145),
        (2, 32, 53, 59, 145),
        (2, 33, 52, 59, 145),
        (2, 34, 52, 59, 145),
        (2, 35, 51, 59, 249),
        (2, 36, 51, 59, 145),
        (2, 37, 50, 59, 249),
        (2, 38, 50, 59, 249),
        (2, 39, 49, 59, 249),
        (2, 40, 49, 59, 249),
        (2, 41, 48, 59, 249),
        (2, 42, 48, 55, 249),
        (2, 43, 47, 55, 249),
        (2, 44, 47, 55, 249),
        (2, 45, 46, 55, 249),
        (2, 46, 46, 55, 249),
        (2, 47, 45, 55, 249),
        (2, 48, 45, 55, 249),
        (2, 49, 44, 55, 249),
        (2, 50, 44, 55, 249),
        (2, 51, 43, 55, 249),
        (2, 52, 43, 55, 249),
        (2, 53, 42, 55, 249),
        (2, 54, 42, 55, 249),
        (2, 55, 41, 55, 249),
        (2, 56, 41, 54, 249),
        (2, 57, 40, 54, 249),
        (2, 58, 40, 54, 249),
        (2, 59, 39, 54, 249),
        (2, 60, 39, 54, 249),
        (2, 61, 38, 53, 249),
        (2, 62, 38, 53, 249),
        (2, 63, 37, 53, 249),
        (2, 64, 37, 53, 249),
        (2, 65, 37, 53, 249),
        (2, 66, 36, 53, 249),
        (2, 67, 36, 53, 249),
        (2, 68, 35, 53, 249),
        (2, 69, 35, 53, 249),
        (2, 70, 34, 53, 249),
        (2, 71, 34, 50, 249),
        (2, 72, 33, 50, 249),
        (2, 73, 33, 50, 249),
        (2, 74, 32, 49, 249);
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetDylanFlightRegressionData
AS
BEGIN
    SELECT X1, X2, Y
    FROM dbo.DylanFlightRegressionData
    WHERE FlightID = 2
    ORDER BY ObservationID;
END;
GO

IF OBJECT_ID(N'dbo.RegressionCoefficients', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RegressionCoefficients
    (
        FlightID int NOT NULL PRIMARY KEY,
        A float NOT NULL,
        B1 float NOT NULL,
        B2 float NOT NULL,
        DataPoints int NOT NULL,
        CalculatedAt datetime2 NOT NULL DEFAULT SYSDATETIME(),
        FOREIGN KEY (FlightID) REFERENCES dbo.FLIGHT (FlightID)
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.InsertJakeFlightRegressionData
    @X1 float,
    @X2 float,
    @Y float
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.JakeFlightRegressionData (FlightID, ObservationID, X1, X2, Y)
    SELECT 1, ISNULL(MAX(ObservationID), 0) + 1, @X1, @X2, @Y
    FROM dbo.JakeFlightRegressionData WITH (UPDLOCK, HOLDLOCK)
    WHERE FlightID = 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.InsertDylanFlightRegressionData
    @X1 float,
    @X2 float,
    @Y float
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.DylanFlightRegressionData (FlightID, ObservationID, X1, X2, Y)
    SELECT 2, ISNULL(MAX(ObservationID), 0) + 1, @X1, @X2, @Y
    FROM dbo.DylanFlightRegressionData WITH (UPDLOCK, HOLDLOCK)
    WHERE FlightID = 2;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SaveRegressionCoefficients
    @FlightID int,
    @A float,
    @B1 float,
    @B2 float,
    @DataPoints int
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.RegressionCoefficients
    SET A = @A, B1 = @B1, B2 = @B2, DataPoints = @DataPoints, CalculatedAt = SYSDATETIME()
    WHERE FlightID = @FlightID;

    IF @@ROWCOUNT = 0
        INSERT INTO dbo.RegressionCoefficients (FlightID, A, B1, B2, DataPoints)
        VALUES (@FlightID, @A, @B1, @B2, @DataPoints);
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetRegressionCoefficients
    @FlightID int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT A, B1, B2, DataPoints, CalculatedAt
    FROM dbo.RegressionCoefficients
    WHERE FlightID = @FlightID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetSeats
    @FlightID int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SeatID, SeatNumber, SeatPosition, SeatPrice, IsAvailable
    FROM dbo.SEAT
    WHERE FlightID = @FlightID
    ORDER BY SeatID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.ReserveSeat
    @FlightID int,
    @SeatNumber nvarchar(10)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.SEAT
    SET IsAvailable = 0
    WHERE FlightID = @FlightID
      AND SeatNumber = @SeatNumber
      AND IsAvailable = 1;

    SELECT @@ROWCOUNT AS SeatsReserved;
END;
GO
