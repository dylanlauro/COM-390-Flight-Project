' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Public Class FormDylan
    Private Sub FormDylan_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        If Not Seats.LoadSeats(FlightData.Dylan, grpSeats) Then Seats.WarnSeatsNotLoaded(Me)
    End Sub

    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnCheckout.Click
        Seats.Checkout(Me, FlightData.Dylan, grpSeats)
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Close()
    End Sub

    Private Sub FormDylan_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        FormStart.Show()
    End Sub
End Class
