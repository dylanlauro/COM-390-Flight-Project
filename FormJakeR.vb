' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Public Class FormJakeR
    Private Sub btnCheckout_Click(sender As Object, e As EventArgs) Handles btnCheckout.Click
        MessageBox.Show("Select at least one green seat, then click Checkout.", "No seats selected")
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Close()
    End Sub

    Private Sub FormJakeR_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        FormStart.Show()
    End Sub
End Class
