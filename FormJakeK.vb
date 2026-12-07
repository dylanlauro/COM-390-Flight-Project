' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Public Class FormJakeK
    Private Sub FormJakeK_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Seats.LoadSeats(1, grpSeats)
    End Sub

    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnCheckout.Click
        Seats.Checkout(1, grpSeats)
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Close()
    End Sub

    Private Sub FormJakeK_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        FormStart.Show()
    End Sub
End Class
