' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Public Class FormRegression
    Dim flightID As Integer = 1

    Private Sub FormRegression_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboFlight.Items.Add(Seats.FlightName(1))
        cboFlight.Items.Add(Seats.FlightName(2))
        cboFlight.SelectedIndex = 0
    End Sub

    Private Sub cboFlight_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFlight.SelectedIndexChanged
        If cboFlight.SelectedIndex = 1 Then
            flightID = 2
        Else
            flightID = 1
        End If
        lblPrediction.Text = "Predicted price (Y):"
        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Dim data As DataTable = SQL.GetRegressionData(flightID)
            dgvData.DataSource = data
            dgvData.Columns("X1").HeaderText = "X1: Days before departure"
            dgvData.Columns("X2").HeaderText = "X2: Seats available"
            dgvData.Columns("Y").HeaderText = "Y: Price"
            dgvData.Columns("Y").DefaultCellStyle.Format = "C2"
            dgvData.FirstDisplayedScrollingRowIndex = dgvData.Rows.Count - 1

            Regression.Calculate(data)
            SQL.SaveRegressionCoefficients(flightID, Regression.a, Regression.b1, Regression.b2)

            lblA.Text = "a  = " & Regression.a.ToString("0.0000")
            lblB1.Text = "b1 = " & Regression.b1.ToString("0.0000")
            lblB2.Text = "b2 = " & Regression.b2.ToString("0.0000")
            lblDataPoints.Text = "Calculated from " & Regression.n & " data points and saved to the database."
            lblStatus.Text = "Loaded " & Regression.n & " data points."
            btnPredict.Enabled = True
        Catch ex As Exception
            dgvData.DataSource = Nothing
            btnPredict.Enabled = False
            lblStatus.Text = "Could not connect to the FlightDB database. Make sure SQL Server is running, then pick the flight again."
        End Try
    End Sub

    Private Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        If Not IsNumeric(txtX1.Text) Or Not IsNumeric(txtX2.Text) Or Not IsNumeric(txtY.Text) Then
            MessageBox.Show("Enter a number for X1, X2 and Y.", "Check your input")
            Return
        End If

        Dim x1 As Double = CDbl(txtX1.Text)
        Dim x2 As Double = CDbl(txtX2.Text)
        Dim y As Double = CDbl(txtY.Text)

        Try
            SQL.InsertRegressionData(flightID, x1, x2, y)
            LoadData()
            lblStatus.Text = "Added X1 = " & x1 & ", X2 = " & x2 & ", Y = " & y.ToString("C2") & ". The coefficients were recalculated and saved."
            txtX1.Clear()
            txtX2.Clear()
            txtY.Clear()
            txtX1.Focus()
        Catch ex As Exception
            lblStatus.Text = "Could not save the data point: " & ex.Message
        End Try
    End Sub

    Private Sub btnPredict_Click(sender As Object, e As EventArgs) Handles btnPredict.Click
        If Not IsNumeric(txtPredictX1.Text) Or Not IsNumeric(txtPredictX2.Text) Then
            MessageBox.Show("Enter a number for X1 and X2.", "Check your input")
            Return
        End If

        Dim x1 As Double = CDbl(txtPredictX1.Text)
        Dim x2 As Double = CDbl(txtPredictX2.Text)
        Dim y As Double = Regression.a + Regression.b1 * x1 + Regression.b2 * x2
        lblPrediction.Text = "Predicted price (Y): " & y.ToString("C2")
    End Sub

    Private Sub grpInsert_Enter(sender As Object, e As EventArgs) Handles grpInsert.Enter
        AcceptButton = btnInsert
    End Sub

    Private Sub grpPredict_Enter(sender As Object, e As EventArgs) Handles grpPredict.Enter
        AcceptButton = btnPredict
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Close()
    End Sub

    Private Sub FormRegression_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        FormStart.Show()
    End Sub
End Class
