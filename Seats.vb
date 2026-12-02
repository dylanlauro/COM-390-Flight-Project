' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class SeatChoice
    Public Property SeatNumber As String
    Public Property Position As String
    Public Property Price As Decimal
End Class

Module Seats
    Public ReadOnly AvailableColor As Color = Color.MediumSeaGreen
    Public ReadOnly TakenColor As Color = Color.Gray

    Public Function SeatButtons(seatGroup As Control) As List(Of CheckBox)
        Return seatGroup.Controls.OfType(Of CheckBox)().Where(Function(seat) seat.Name.StartsWith("chkSeat")).ToList()
    End Function

    Public Function SeatNumber(seat As CheckBox) As String
        Return seat.Name.Substring("chkSeat".Length)
    End Function

    Public Function LoadSeats(flight As FlightData, seatGroup As Control) As Boolean
        Dim buttons As List(Of CheckBox) = SeatButtons(seatGroup)
        Try
            Dim seatRows As New Dictionary(Of String, DataRow)(StringComparer.OrdinalIgnoreCase)
            For Each row As DataRow In SQL.GetSeats(flight).Rows
                seatRows(Convert.ToString(row("SeatNumber")).Trim()) = row
            Next

            For Each seat As CheckBox In buttons
                Dim row As DataRow = Nothing
                If seatRows.TryGetValue(SeatNumber(seat), row) AndAlso Convert.ToBoolean(row("IsAvailable")) Then
                    seat.Tag = New SeatChoice With {
                        .SeatNumber = SeatNumber(seat),
                        .Position = Convert.ToString(row("SeatPosition")),
                        .Price = Convert.ToDecimal(row("SeatPrice"))
                    }
                    SetSeatState(seat, True)
                Else
                    seat.Tag = Nothing
                    SetSeatState(seat, False)
                End If
            Next
            Return True
        Catch ex As SqlException
            For Each seat As CheckBox In buttons
                seat.Tag = Nothing
                SetSeatState(seat, seat.BackColor <> TakenColor)
            Next
            Return False
        End Try
    End Function

    Private Sub SetSeatState(seat As CheckBox, available As Boolean)
        If Not available Then seat.Checked = False
        seat.Enabled = available
        seat.BackColor = If(available, AvailableColor, TakenColor)
    End Sub

    Public Sub WarnSeatsNotLoaded(owner As Form)
        MessageBox.Show(owner,
                        "The seat chart could not be loaded from the FlightDB database, so it may be out of date and checkout will not work. Make sure SQL Server is running, then reopen this flight.",
                        "Database not available", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Public Sub WarnNoSeatsSelected(owner As Form)
        MessageBox.Show(owner, "Select at least one available (green) seat, then click Checkout.",
                        "No seats selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Public Sub Checkout(owner As Form, flight As FlightData, seatGroup As Control)
        Dim selected As List(Of CheckBox) = SeatButtons(seatGroup).Where(Function(seat) seat.Checked).ToList()
        If selected.Count = 0 Then
            WarnNoSeatsSelected(owner)
            Return
        End If

        If selected.Any(Function(seat) seat.Tag Is Nothing) Then
            WarnSeatsNotLoaded(owner)
            Return
        End If

        Dim choices As List(Of SeatChoice) = selected.Select(Function(seat) DirectCast(seat.Tag, SeatChoice)).ToList()
        Dim result As DialogResult
        Using confirm As New FormConfirmSeats(flight, choices)
            result = confirm.ShowDialog(owner)
        End Using

        If result = DialogResult.OK Then
            Using receipt As New FormReceipt(flight, choices)
                receipt.ShowDialog(owner)
            End Using
        End If

        If result <> DialogResult.Cancel Then
            LoadSeats(flight, seatGroup)
        End If
    End Sub
End Module
