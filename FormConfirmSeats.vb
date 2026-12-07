' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Public Class FormConfirmSeats
    Private Sub FormConfirmSeats_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblFlight.Text = Seats.FlightName(Seats.flightID)

        For i As Integer = 0 To Seats.seatNumbers.Count - 1
            Dim item As New ListViewItem(Seats.seatNumbers(i))
            item.SubItems.Add(Seats.seatPositions(i))
            item.SubItems.Add(Seats.seatPrices(i).ToString("C2"))
            lvSeats.Items.Add(item)
        Next

        If Seats.seatNumbers.Count = 1 Then
            lblSeatCount.Text = "1 seat"
        Else
            lblSeatCount.Text = Seats.seatNumbers.Count & " seats"
        End If
        lblTotal.Text = "Total: " & Seats.totalPrice.ToString("C2")
        btnPay.Text = "Pay " & Seats.totalPrice.ToString("C2")
    End Sub

    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        For i As Integer = 0 To Seats.seatNumbers.Count - 1
            SQL.ReserveSeat(Seats.flightID, Seats.seatNumbers(i))
        Next
        DialogResult = DialogResult.OK
    End Sub
End Class
