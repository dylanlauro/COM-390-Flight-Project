' By Dylan Lauro, Jake Krumsiek, Jake Rosa-Chaves

Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class FormRegression
    Private ReadOnly flights As FlightData() = {FlightData.Jake, FlightData.Dylan}
    Private hasCoefficients As Boolean = False

    Private ReadOnly Property SelectedFlight As FlightData
        Get
            Return flights(cboFlight.SelectedIndex)
        End Get
    End Property

    Private Sub FormRegression_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each flight As FlightData In flights
            cboFlight.Items.Add(SQL.FlightName(flight))
        Next
        cboFlight.SelectedIndex = 0
    End Sub

    Private Sub cboFlight_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFlight.SelectedIndexChanged
        LoadFlightData()
    End Sub

    Private Sub LoadFlightData()
        lblPrediction.Text = "Predicted price (Y):"
        Try
            Dim data As DataTable = SQL.GetRegressionData(SelectedFlight)
            ShowData(data)

            Dim saved As DataTable = SQL.GetRegressionCoefficients(SelectedFlight)
            If saved.Rows.Count > 0 AndAlso Convert.ToInt32(saved.Rows(0)("DataPoints")) = data.Rows.Count Then
                Regression.a = Convert.ToDouble(saved.Rows(0)("A"))
                Regression.b1 = Convert.ToDouble(saved.Rows(0)("B1"))
                Regression.b2 = Convert.ToDouble(saved.Rows(0)("B2"))
                Regression.n = data.Rows.Count
                hasCoefficients = True
                ShowCoefficients()
                ShowStatus("Loaded " & data.Rows.Count & " data points and the saved coefficients.")
            Else
                RecalculateAndSave(data)
                ShowStatus("Loaded " & data.Rows.Count & " data points and recalculated the coefficients.")
            End If
        Catch ex As SqlException
            dgvData.DataSource = Nothing
            hasCoefficients = False
            ShowCoefficients()
            ShowStatus("Could not connect to the FlightDB database. Make sure SQL Server is running, then pick the flight again.", True)
        End Try
    End Sub

    Private Sub ShowData(data As DataTable)
        dgvData.DataSource = data
        If dgvData.Columns.Contains("X1") Then dgvData.Columns("X1").HeaderText = "X1: Days before departure"
        If dgvData.Columns.Contains("X2") Then dgvData.Columns("X2").HeaderText = "X2: Seats available"
        If dgvData.Columns.Contains("Y") Then
            dgvData.Columns("Y").HeaderText = "Y: Price"
            dgvData.Columns("Y").DefaultCellStyle.Format = "C2"
        End If
        If dgvData.Rows.Count > 0 Then dgvData.FirstDisplayedScrollingRowIndex = dgvData.Rows.Count - 1
    End Sub

    Private Function RecalculateAndSave(data As DataTable) As Boolean
        hasCoefficients = Regression.Recalculate(data)
        If hasCoefficients Then
            SQL.SaveRegressionCoefficients(SelectedFlight, Regression.a, Regression.b1, Regression.b2, Regression.n)
        End If
        ShowCoefficients()
        Return hasCoefficients
    End Function

    Private Sub ShowCoefficients()
        If hasCoefficients Then
            lblA.Text = "a  = " & Regression.a.ToString("0.0000")
            lblB1.Text = "b1 = " & Regression.b1.ToString("0.0000")
            lblB2.Text = "b2 = " & Regression.b2.ToString("0.0000")
            lblDataPoints.Text = "Calculated from " & Regression.n & " data points and saved to the database."
        Else
            lblA.Text = "a  = not calculated"
            lblB1.Text = "b1 = not calculated"
            lblB2.Text = "b2 = not calculated"
            lblDataPoints.Text = "At least 3 data points are needed."
        End If
        btnPredict.Enabled = hasCoefficients
    End Sub

    Private Sub ShowStatus(message As String, Optional isError As Boolean = False)
        lblStatus.Text = message
        lblStatus.ForeColor = If(isError, Color.Firebrick, Color.DimGray)
    End Sub

    Private Function ReadNumber(box As TextBox, fieldName As String, ByRef value As Double) As Boolean
        If Double.TryParse(box.Text.Trim(), value) AndAlso value >= 0 Then Return True

        MessageBox.Show(Me, "Enter a number that is 0 or more for " & fieldName & ".", "Check your input",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
        box.Focus()
        box.SelectAll()
        Return False
    End Function

    Private Sub btnInsert_Click(sender As Object, e As EventArgs) Handles btnInsert.Click
        Dim x1, x2, y As Double
        If Not ReadNumber(txtX1, "X1 (days before departure)", x1) Then Return
        If Not ReadNumber(txtX2, "X2 (seats available)", x2) Then Return
        If Not ReadNumber(txtY, "Y (price)", y) Then Return

        Try
            SQL.InsertRegressionData(SelectedFlight, x1, x2, y)
            Dim data As DataTable = SQL.GetRegressionData(SelectedFlight)
            ShowData(data)

            If RecalculateAndSave(data) Then
                ShowStatus("Added X1 = " & x1 & ", X2 = " & x2 & ", Y = " & y.ToString("C2") & ". The coefficients were recalculated and saved.")
            Else
                ShowStatus("Added the data point. At least 3 data points are needed to calculate the coefficients.")
            End If

            txtX1.Clear()
            txtX2.Clear()
            txtY.Clear()
            txtX1.Focus()
        Catch ex As SqlException
            ShowStatus("Could not save the data point: " & ex.Message, True)
        End Try
    End Sub

    Private Sub btnPredict_Click(sender As Object, e As EventArgs) Handles btnPredict.Click
        Dim x1, x2 As Double
        If Not ReadNumber(txtPredictX1, "X1 (days before departure)", x1) Then Return
        If Not ReadNumber(txtPredictX2, "X2 (seats available)", x2) Then Return

        lblPrediction.Text = "Predicted price (Y): " & Regression.Predict(x1, x2).ToString("C2")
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
