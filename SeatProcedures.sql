USE [FlightDB];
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
