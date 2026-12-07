' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Module Seats
    Public flightID As Integer
    Public seatNumbers As New List(Of String)
    Public seatPositions As New List(Of String)
    Public seatPrices As New List(Of Decimal)
    Public totalPrice As Decimal

    Public Function FlightName(id As Integer) As String
        If id = 2 Then
            Return "Dylan Lauro's Flight"
        Else
            Return "Jake Krumsiek's Flight"
        End If
    End Function

    Public Sub LoadSeats(id As Integer, seatGroup As GroupBox)
        Dim table As DataTable = SQL.GetSeats(id)
        For Each row As DataRow In table.Rows
            Dim seat As CheckBox = seatGroup.Controls("chkSeat" & row("SeatNumber").ToString())
            If CBool(row("IsAvailable")) Then
                seat.Enabled = True
                seat.BackColor = Color.MediumSeaGreen
            Else
                seat.Checked = False
                seat.Enabled = False
                seat.BackColor = Color.Gray
            End If
        Next
    End Sub

    Public Sub Checkout(id As Integer, seatGroup As GroupBox)
        flightID = id
        seatNumbers.Clear()
        seatPositions.Clear()
        seatPrices.Clear()
        totalPrice = 0

        Dim table As DataTable = SQL.GetSeats(id)
            For Each row As DataRow In table.Rows
                Dim seat As CheckBox = seatGroup.Controls("chkSeat" & row("SeatNumber").ToString())
                If seat.Checked And CBool(row("IsAvailable")) Then
                    seatNumbers.Add(row("SeatNumber").ToString())
                    seatPositions.Add(row("SeatPosition").ToString())
                    seatPrices.Add(CDec(row("SeatPrice")))
                totalPrice = totalPrice + CDec(row("SeatPrice"))
            End If
            Next

            If seatNumbers.Count = 0 Then
            MessageBox.Show("Please select at least one available seat, then click the Checkout button.", "No seats selected")
            Return
        End If

        Dim confirm As New FormConfirmSeats()
        If confirm.ShowDialog() = DialogResult.OK Then
            Dim receipt As New FormReceipt()
            receipt.ShowDialog()
            LoadSeats(id, seatGroup)
        End If
    End Sub
End Module
