<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormRegression
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblTitle = New Label()
        lblFlight = New Label()
        cboFlight = New ComboBox()
        dgvData = New DataGridView()
        grpInsert = New GroupBox()
        lblX1 = New Label()
        txtX1 = New TextBox()
        lblX2 = New Label()
        txtX2 = New TextBox()
        lblY = New Label()
        txtY = New TextBox()
        btnInsert = New Button()
        grpCoefficients = New GroupBox()
        lblEquation = New Label()
        lblA = New Label()
        lblB1 = New Label()
        lblB2 = New Label()
        lblDataPoints = New Label()
        grpPredict = New GroupBox()
        lblPredictX1 = New Label()
        txtPredictX1 = New TextBox()
        lblPredictX2 = New Label()
        txtPredictX2 = New TextBox()
        btnPredict = New Button()
        lblPrediction = New Label()
        btnBack = New Button()
        lblStatus = New Label()
        CType(dgvData, System.ComponentModel.ISupportInitialize).BeginInit()
        grpInsert.SuspendLayout()
        grpCoefficients.SuspendLayout()
        grpPredict.SuspendLayout()
        SuspendLayout()
        '
        ' lblTitle
        '
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(14, 12)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(196, 25)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Regression Analysis"
        '
        ' lblFlight
        '
        lblFlight.AutoSize = True
        lblFlight.Location = New Point(16, 56)
        lblFlight.Name = "lblFlight"
        lblFlight.Size = New Size(66, 15)
        lblFlight.TabIndex = 1
        lblFlight.Text = "Flight data:"
        '
        ' cboFlight
        '
        cboFlight.DropDownStyle = ComboBoxStyle.DropDownList
        cboFlight.FormattingEnabled = True
        cboFlight.Location = New Point(96, 52)
        cboFlight.Name = "cboFlight"
        cboFlight.Size = New Size(300, 23)
        cboFlight.TabIndex = 2
        '
        ' dgvData
        '
        dgvData.AllowUserToAddRows = False
        dgvData.AllowUserToDeleteRows = False
        dgvData.AllowUserToResizeRows = False
        dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvData.BackgroundColor = Color.White
        dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvData.Location = New Point(16, 88)
        dgvData.MultiSelect = False
        dgvData.Name = "dgvData"
        dgvData.ReadOnly = True
        dgvData.RowHeadersVisible = False
        dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvData.Size = New Size(380, 470)
        dgvData.TabIndex = 7
        '
        ' grpInsert
        '
        grpInsert.Controls.Add(lblX1)
        grpInsert.Controls.Add(txtX1)
        grpInsert.Controls.Add(lblX2)
        grpInsert.Controls.Add(txtX2)
        grpInsert.Controls.Add(lblY)
        grpInsert.Controls.Add(txtY)
        grpInsert.Controls.Add(btnInsert)
        grpInsert.Location = New Point(412, 82)
        grpInsert.Name = "grpInsert"
        grpInsert.Size = New Size(392, 172)
        grpInsert.TabIndex = 3
        grpInsert.TabStop = False
        grpInsert.Text = "Add a data point"
        '
        ' lblX1
        '
        lblX1.AutoSize = True
        lblX1.Location = New Point(16, 32)
        lblX1.Name = "lblX1"
        lblX1.Size = New Size(145, 15)
        lblX1.TabIndex = 0
        lblX1.Text = "X1: Days before departure"
        '
        ' txtX1
        '
        txtX1.Location = New Point(220, 29)
        txtX1.Name = "txtX1"
        txtX1.Size = New Size(150, 23)
        txtX1.TabIndex = 1
        '
        ' lblX2
        '
        lblX2.AutoSize = True
        lblX2.Location = New Point(16, 64)
        lblX2.Name = "lblX2"
        lblX2.Size = New Size(110, 15)
        lblX2.TabIndex = 2
        lblX2.Text = "X2: Seats available"
        '
        ' txtX2
        '
        txtX2.Location = New Point(220, 61)
        txtX2.Name = "txtX2"
        txtX2.Size = New Size(150, 23)
        txtX2.TabIndex = 3
        '
        ' lblY
        '
        lblY.AutoSize = True
        lblY.Location = New Point(16, 96)
        lblY.Name = "lblY"
        lblY.Size = New Size(64, 15)
        lblY.TabIndex = 4
        lblY.Text = "Y: Price ($)"
        '
        ' txtY
        '
        txtY.Location = New Point(220, 93)
        txtY.Name = "txtY"
        txtY.Size = New Size(150, 23)
        txtY.TabIndex = 5
        '
        ' btnInsert
        '
        btnInsert.Location = New Point(220, 126)
        btnInsert.Name = "btnInsert"
        btnInsert.Size = New Size(150, 32)
        btnInsert.TabIndex = 6
        btnInsert.Text = "Insert Data"
        btnInsert.UseVisualStyleBackColor = True
        '
        ' grpCoefficients
        '
        grpCoefficients.Controls.Add(lblEquation)
        grpCoefficients.Controls.Add(lblA)
        grpCoefficients.Controls.Add(lblB1)
        grpCoefficients.Controls.Add(lblB2)
        grpCoefficients.Controls.Add(lblDataPoints)
        grpCoefficients.Location = New Point(412, 262)
        grpCoefficients.Name = "grpCoefficients"
        grpCoefficients.Size = New Size(392, 134)
        grpCoefficients.TabIndex = 4
        grpCoefficients.TabStop = False
        grpCoefficients.Text = "Regression equation"
        '
        ' lblEquation
        '
        lblEquation.AutoSize = True
        lblEquation.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblEquation.Location = New Point(16, 24)
        lblEquation.Name = "lblEquation"
        lblEquation.Size = New Size(150, 15)
        lblEquation.TabIndex = 0
        lblEquation.Text = "Y = a + b1(X1) + b2(X2)"
        '
        ' lblA
        '
        lblA.AutoSize = True
        lblA.Font = New Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblA.Location = New Point(16, 46)
        lblA.Name = "lblA"
        lblA.Size = New Size(56, 17)
        lblA.TabIndex = 1
        lblA.Text = "a  ="
        '
        ' lblB1
        '
        lblB1.AutoSize = True
        lblB1.Font = New Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblB1.Location = New Point(16, 66)
        lblB1.Name = "lblB1"
        lblB1.Size = New Size(56, 17)
        lblB1.TabIndex = 2
        lblB1.Text = "b1 ="
        '
        ' lblB2
        '
        lblB2.AutoSize = True
        lblB2.Font = New Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblB2.Location = New Point(16, 86)
        lblB2.Name = "lblB2"
        lblB2.Size = New Size(56, 17)
        lblB2.TabIndex = 3
        lblB2.Text = "b2 ="
        '
        ' lblDataPoints
        '
        lblDataPoints.ForeColor = Color.DimGray
        lblDataPoints.Location = New Point(16, 108)
        lblDataPoints.Name = "lblDataPoints"
        lblDataPoints.Size = New Size(360, 18)
        lblDataPoints.TabIndex = 4
        lblDataPoints.Text = "Not calculated yet."
        '
        ' grpPredict
        '
        grpPredict.Controls.Add(lblPredictX1)
        grpPredict.Controls.Add(txtPredictX1)
        grpPredict.Controls.Add(lblPredictX2)
        grpPredict.Controls.Add(txtPredictX2)
        grpPredict.Controls.Add(btnPredict)
        grpPredict.Controls.Add(lblPrediction)
        grpPredict.Location = New Point(412, 404)
        grpPredict.Name = "grpPredict"
        grpPredict.Size = New Size(392, 154)
        grpPredict.TabIndex = 5
        grpPredict.TabStop = False
        grpPredict.Text = "Predict a price"
        '
        ' lblPredictX1
        '
        lblPredictX1.AutoSize = True
        lblPredictX1.Location = New Point(16, 32)
        lblPredictX1.Name = "lblPredictX1"
        lblPredictX1.Size = New Size(145, 15)
        lblPredictX1.TabIndex = 0
        lblPredictX1.Text = "X1: Days before departure"
        '
        ' txtPredictX1
        '
        txtPredictX1.Location = New Point(220, 29)
        txtPredictX1.Name = "txtPredictX1"
        txtPredictX1.Size = New Size(150, 23)
        txtPredictX1.TabIndex = 1
        '
        ' lblPredictX2
        '
        lblPredictX2.AutoSize = True
        lblPredictX2.Location = New Point(16, 64)
        lblPredictX2.Name = "lblPredictX2"
        lblPredictX2.Size = New Size(110, 15)
        lblPredictX2.TabIndex = 2
        lblPredictX2.Text = "X2: Seats available"
        '
        ' txtPredictX2
        '
        txtPredictX2.Location = New Point(220, 61)
        txtPredictX2.Name = "txtPredictX2"
        txtPredictX2.Size = New Size(150, 23)
        txtPredictX2.TabIndex = 3
        '
        ' btnPredict
        '
        btnPredict.Location = New Point(220, 94)
        btnPredict.Name = "btnPredict"
        btnPredict.Size = New Size(150, 32)
        btnPredict.TabIndex = 4
        btnPredict.Text = "Predict"
        btnPredict.UseVisualStyleBackColor = True
        '
        ' lblPrediction
        '
        lblPrediction.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPrediction.Location = New Point(16, 128)
        lblPrediction.Name = "lblPrediction"
        lblPrediction.Size = New Size(360, 20)
        lblPrediction.TabIndex = 5
        lblPrediction.Text = "Predicted price (Y):"
        '
        ' btnBack
        '
        btnBack.Location = New Point(16, 572)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(170, 36)
        btnBack.TabIndex = 8
        btnBack.Text = "Back to Main Menu"
        btnBack.UseVisualStyleBackColor = True
        '
        ' lblStatus
        '
        lblStatus.ForeColor = Color.DimGray
        lblStatus.Location = New Point(200, 572)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(604, 36)
        lblStatus.TabIndex = 9
        lblStatus.TextAlign = ContentAlignment.MiddleLeft
        '
        ' FormRegression
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(820, 622)
        Controls.Add(lblTitle)
        Controls.Add(lblFlight)
        Controls.Add(cboFlight)
        Controls.Add(dgvData)
        Controls.Add(grpInsert)
        Controls.Add(grpCoefficients)
        Controls.Add(grpPredict)
        Controls.Add(btnBack)
        Controls.Add(lblStatus)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "FormRegression"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Regression Analysis"
        CType(dgvData, System.ComponentModel.ISupportInitialize).EndInit()
        grpInsert.ResumeLayout(False)
        grpInsert.PerformLayout()
        grpCoefficients.ResumeLayout(False)
        grpCoefficients.PerformLayout()
        grpPredict.ResumeLayout(False)
        grpPredict.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblFlight As Label
    Friend WithEvents cboFlight As ComboBox
    Friend WithEvents dgvData As DataGridView
    Friend WithEvents grpInsert As GroupBox
    Friend WithEvents lblX1 As Label
    Friend WithEvents txtX1 As TextBox
    Friend WithEvents lblX2 As Label
    Friend WithEvents txtX2 As TextBox
    Friend WithEvents lblY As Label
    Friend WithEvents txtY As TextBox
    Friend WithEvents btnInsert As Button
    Friend WithEvents grpCoefficients As GroupBox
    Friend WithEvents lblEquation As Label
    Friend WithEvents lblA As Label
    Friend WithEvents lblB1 As Label
    Friend WithEvents lblB2 As Label
    Friend WithEvents lblDataPoints As Label
    Friend WithEvents grpPredict As GroupBox
    Friend WithEvents lblPredictX1 As Label
    Friend WithEvents txtPredictX1 As TextBox
    Friend WithEvents lblPredictX2 As Label
    Friend WithEvents txtPredictX2 As TextBox
    Friend WithEvents btnPredict As Button
    Friend WithEvents lblPrediction As Label
    Friend WithEvents btnBack As Button
    Friend WithEvents lblStatus As Label
End Class
