' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Imports Microsoft.Data.SqlClient

Public Class FormConfirmSeats
    Private ReadOnly flight As FlightData
    Private ReadOnly choices As List(Of SeatChoice)

    Friend Sub New(flight As FlightData, choices As List(Of SeatChoice))
        InitializeComponent()
        Me.flight = flight
        Me.choices = choices

        lblFlight.Text = SQL.FlightName(flight)
        For Each choice As SeatChoice In choices
            lvSeats.Items.Add(New ListViewItem({choice.SeatNumber, choice.Position, choice.Price.ToString("C2")}))
        Next

        Dim total As Decimal = choices.Sum(Function(choice) choice.Price)
        lblSeatCount.Text = choices.Count & If(choices.Count = 1, " seat", " seats")
        lblTotal.Text = "Total: " & total.ToString("C2")
        btnPay.Text = "Pay " & total.ToString("C2")
    End Sub

    Private Sub btnPay_Click(sender As Object, e As EventArgs) Handles btnPay.Click
        Try
            Cursor = Cursors.WaitCursor
            Dim takenSeat As String = SQL.ReserveSeats(flight, choices.Select(Function(choice) choice.SeatNumber))
            Cursor = Cursors.Default

            If takenSeat = "" Then
                DialogResult = DialogResult.OK
            Else
                MessageBox.Show(Me, "Seat " & takenSeat & " was just taken by someone else, so nothing was charged. Please pick your seats again.",
                                "Seat no longer available", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                DialogResult = DialogResult.Abort
            End If
        Catch ex As SqlException
            Cursor = Cursors.Default
            MessageBox.Show(Me, "Payment could not be completed because the FlightDB database is not available. Nothing was charged." & vbCrLf & vbCrLf & ex.Message,
                            "Payment failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
