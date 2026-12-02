' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Imports System.Data
Imports Microsoft.Data.SqlClient

Module SQL
    Public ConnString As String = "Data Source=localhost;Initial Catalog=FlightDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5"

    Public Enum FlightData
        Jake
        Dylan
    End Enum

    Public Function FlightID(flight As FlightData) As Integer
        Select Case flight
            Case FlightData.Dylan
                Return 2
            Case Else
                Return 1
        End Select
    End Function

    Public Function FlightName(flight As FlightData) As String
        Select Case flight
            Case FlightData.Dylan
                Return "Dylan Lauro's flight (JetBlue B6 2029)"
            Case Else
                Return "Jake Krumsiek's flight"
        End Select
    End Function

    Public Function RegressionSetting(flight As FlightData) As String
        Select Case flight
            Case FlightData.Dylan
                Return "dbo.GetDylanFlightRegressionData"
            Case Else
                Return "dbo.GetJakeFlightRegressionData"
        End Select
    End Function

    Public Function InsertRegressionSetting(flight As FlightData) As String
        Select Case flight
            Case FlightData.Dylan
                Return "dbo.InsertDylanFlightRegressionData"
            Case Else
                Return "dbo.InsertJakeFlightRegressionData"
        End Select
    End Function

    Public Function GetConnection() As SqlConnection
        Return New SqlConnection(ConnString)
    End Function

    Private Function Param(name As String, value As Object) As SqlParameter
        Return New SqlParameter(name, value)
    End Function

    Private Function NewProcedure(name As String, connection As SqlConnection, Optional transaction As SqlTransaction = Nothing) As SqlCommand
        Dim command As New SqlCommand(name, connection, transaction)
        command.CommandType = CommandType.StoredProcedure
        Return command
    End Function

    Private Function RunQueryProcedure(name As String, ParamArray parameters() As SqlParameter) As DataTable
        Dim table As New DataTable()
        Using connection As SqlConnection = GetConnection()
            connection.Open()
            Using command As SqlCommand = NewProcedure(name, connection)
                command.Parameters.AddRange(parameters)
                Using reader As SqlDataReader = command.ExecuteReader()
                    table.Load(reader)
                End Using
            End Using
        End Using
        Return table
    End Function

    Private Sub RunProcedure(name As String, ParamArray parameters() As SqlParameter)
        Using connection As SqlConnection = GetConnection()
            connection.Open()
            Using command As SqlCommand = NewProcedure(name, connection)
                command.Parameters.AddRange(parameters)
                command.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Function GetRegressionData(flight As FlightData) As DataTable
        Return RunQueryProcedure(RegressionSetting(flight))
    End Function

    Public Sub InsertRegressionData(flight As FlightData, x1 As Double, x2 As Double, y As Double)
        RunProcedure(InsertRegressionSetting(flight), Param("@X1", x1), Param("@X2", x2), Param("@Y", y))
    End Sub

    Public Function GetRegressionCoefficients(flight As FlightData) As DataTable
        Return RunQueryProcedure("dbo.GetRegressionCoefficients", Param("@FlightID", FlightID(flight)))
    End Function

    Public Sub SaveRegressionCoefficients(flight As FlightData, a As Double, b1 As Double, b2 As Double, dataPoints As Integer)
        RunProcedure("dbo.SaveRegressionCoefficients",
                     Param("@FlightID", FlightID(flight)),
                     Param("@A", a),
                     Param("@B1", b1),
                     Param("@B2", b2),
                     Param("@DataPoints", dataPoints))
    End Sub

    Public Function GetSeats(flight As FlightData) As DataTable
        Return RunQueryProcedure("dbo.GetSeats", Param("@FlightID", FlightID(flight)))
    End Function

    Public Function ReserveSeats(flight As FlightData, seatNumbers As IEnumerable(Of String)) As String
        Using connection As SqlConnection = GetConnection()
            connection.Open()
            Using transaction As SqlTransaction = connection.BeginTransaction()
                For Each seatNumber As String In seatNumbers
                    Using command As SqlCommand = NewProcedure("dbo.ReserveSeat", connection, transaction)
                        command.Parameters.Add(Param("@FlightID", FlightID(flight)))
                        command.Parameters.Add(Param("@SeatNumber", seatNumber))
                        If Convert.ToInt32(command.ExecuteScalar()) = 0 Then
                            transaction.Rollback()
                            Return seatNumber
                        End If
                    End Using
                Next
                transaction.Commit()
            End Using
        End Using
        Return ""
    End Function
End Module
