' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Public Class FormReceipt
    Private Sub FormReceipt_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim letters As String = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"
        Dim random As New Random()
        Dim code As String = ""
        For i As Integer = 1 To 6
            code = code & letters(random.Next(letters.Length))
        Next

        lblConfirmationCode.Text = code
        lblFlight.Text = Seats.FlightName(Seats.flightID)
        lblPaidAt.Text = "Paid " & DateTime.Now.ToString("MMMM d, yyyy 'at' h:mm tt")

        For i As Integer = 0 To Seats.seatNumbers.Count - 1
            Dim item As New ListViewItem(Seats.seatNumbers(i))
            item.SubItems.Add(Seats.seatPositions(i))
            item.SubItems.Add(Seats.seatPrices(i).ToString("C2"))
            lvReceipt.Items.Add(item)
        Next

        lblTotal.Text = "Total paid: " & Seats.totalPrice.ToString("C2")
    End Sub
End Class
