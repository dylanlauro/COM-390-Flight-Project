' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Public Class FormReceipt
    Friend Sub New(flight As FlightData, choices As List(Of SeatChoice))
        InitializeComponent()

        lblConfirmationCode.Text = NewConfirmationCode()
        lblFlight.Text = SQL.FlightName(flight)
        lblPaidAt.Text = "Paid " & DateTime.Now.ToString("MMMM d, yyyy 'at' h:mm tt")

        For Each choice As SeatChoice In choices
            lvReceipt.Items.Add(New ListViewItem({choice.SeatNumber, choice.Position, choice.Price.ToString("C2")}))
        Next

        Dim total As Decimal = choices.Sum(Function(choice) choice.Price)
        lblTotal.Text = "Total paid: " & total.ToString("C2")
    End Sub

    Private Function NewConfirmationCode() As String
        Const letters As String = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"
        Dim random As New Random()
        Dim code As New System.Text.StringBuilder()
        For i As Integer = 1 To 6
            code.Append(letters(random.Next(letters.Length)))
        Next
        Return code.ToString()
    End Function
End Class
