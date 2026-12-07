' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Imports Microsoft.Data.SqlClient

Module SQL
    Public ConnString As String = "Data Source=localhost;Initial Catalog=FlightDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5"

    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(ConnString)
    End Function

    Public Function GetSeats(flightID As Integer) As DataTable
        Dim table As New DataTable()
        Using connection As SqlConnection = GetConnection()
            connection.Open()
            Using command As New SqlCommand("GetSeats", connection)
                command.CommandType = CommandType.StoredProcedure
                command.Parameters.AddWithValue("@FlightID", flightID)
                table.Load(command.ExecuteReader())
            End Using
        End Using
        Return table
    End Function

    Public Sub ReserveSeat(flightID As Integer, seatNumber As String)
        Using connection As SqlConnection = GetConnection()
            connection.Open()
            Using command As New SqlCommand("ReserveSeat", connection)
                command.CommandType = CommandType.StoredProcedure
                command.Parameters.AddWithValue("@FlightID", flightID)
                command.Parameters.AddWithValue("@SeatNumber", seatNumber)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Function GetRegressionData(flightID As Integer) As DataTable
        Dim procedure As String = "GetJakeFlightRegressionData"
        If flightID = 2 Then procedure = "GetDylanFlightRegressionData"

        Dim table As New DataTable()
        Using connection As SqlConnection = GetConnection()
            connection.Open()
            Using command As New SqlCommand(procedure, connection)
                command.CommandType = CommandType.StoredProcedure
                table.Load(command.ExecuteReader())
            End Using
        End Using
        Return table
    End Function

    Public Sub InsertRegressionData(flightID As Integer, x1 As Double, x2 As Double, y As Double)
        Dim procedure As String = "InsertJakeFlightRegressionData"
        If flightID = 2 Then procedure = "InsertDylanFlightRegressionData"

        Using connection As SqlConnection = GetConnection()
            connection.Open()
            Using command As New SqlCommand(procedure, connection)
                command.CommandType = CommandType.StoredProcedure
                command.Parameters.AddWithValue("@X1", x1)
                command.Parameters.AddWithValue("@X2", x2)
                command.Parameters.AddWithValue("@Y", y)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Sub SaveRegressionCoefficients(flightID As Integer, a As Double, b1 As Double, b2 As Double)
        Using connection As SqlConnection = GetConnection()
            connection.Open()
            Using command As New SqlCommand("SaveRegressionCoefficients", connection)
                command.CommandType = CommandType.StoredProcedure
                command.Parameters.AddWithValue("@FlightID", flightID)
                command.Parameters.AddWithValue("@A", a)
                command.Parameters.AddWithValue("@B1", b1)
                command.Parameters.AddWithValue("@B2", b2)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Module
