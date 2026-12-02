<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormJakeR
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
        pnlSeatLegend = New Panel()
        btnCheckout = New Button()
        btnBack = New Button()
        lblAvailable = New Label()
        lblSelected = New Label()
        lblTaken = New Label()
        pnlAvailableColor = New Panel()
        pnlSelectedColor = New Panel()
        pnlTakenColor = New Panel()
        pnlSeatLegend.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlSeatLegend
        ' 
        pnlSeatLegend.BackColor = Color.White
        pnlSeatLegend.BorderStyle = BorderStyle.FixedSingle
        pnlSeatLegend.Controls.Add(lblAvailable)
        pnlSeatLegend.Controls.Add(lblSelected)
        pnlSeatLegend.Controls.Add(lblTaken)
        pnlSeatLegend.Controls.Add(pnlAvailableColor)
        pnlSeatLegend.Controls.Add(pnlSelectedColor)
        pnlSeatLegend.Controls.Add(pnlTakenColor)
        pnlSeatLegend.Location = New Point(12, 12)
        pnlSeatLegend.Name = "pnlSeatLegend"
        pnlSeatLegend.Size = New Size(140, 100)
        pnlSeatLegend.TabIndex = 102
        ' 
        ' lblAvailable
        ' 
        lblAvailable.AutoSize = True
        lblAvailable.Location = New Point(36, 12)
        lblAvailable.Name = "lblAvailable"
        lblAvailable.Size = New Size(55, 15)
        lblAvailable.TabIndex = 102
        lblAvailable.Text = "Available"
        ' 
        ' lblSelected
        ' 
        lblSelected.AutoSize = True
        lblSelected.Location = New Point(36, 42)
        lblSelected.Name = "lblSelected"
        lblSelected.Size = New Size(51, 15)
        lblSelected.TabIndex = 103
        lblSelected.Text = "Selected"
        ' 
        ' lblTaken
        ' 
        lblTaken.AutoSize = True
        lblTaken.Location = New Point(36, 72)
        lblTaken.Name = "lblTaken"
        lblTaken.Size = New Size(37, 15)
        lblTaken.TabIndex = 104
        lblTaken.Text = "Taken"
        ' 
        ' pnlAvailableColor
        ' 
        pnlAvailableColor.BackColor = Color.MediumSeaGreen
        pnlAvailableColor.BorderStyle = BorderStyle.FixedSingle
        pnlAvailableColor.Location = New Point(10, 10)
        pnlAvailableColor.Name = "pnlAvailableColor"
        pnlAvailableColor.Size = New Size(18, 18)
        pnlAvailableColor.TabIndex = 105
        ' 
        ' pnlSelectedColor
        ' 
        pnlSelectedColor.BackColor = Color.DeepSkyBlue
        pnlSelectedColor.BorderStyle = BorderStyle.FixedSingle
        pnlSelectedColor.Location = New Point(10, 40)
        pnlSelectedColor.Name = "pnlSelectedColor"
        pnlSelectedColor.Size = New Size(18, 18)
        pnlSelectedColor.TabIndex = 106
        ' 
        ' pnlTakenColor
        ' 
        pnlTakenColor.BackColor = Color.Gray
        pnlTakenColor.BorderStyle = BorderStyle.FixedSingle
        pnlTakenColor.Location = New Point(10, 70)
        pnlTakenColor.Name = "pnlTakenColor"
        pnlTakenColor.Size = New Size(18, 18)
        pnlTakenColor.TabIndex = 107
        ' 
        ' btnCheckout
        ' 
        btnCheckout.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnCheckout.Location = New Point(564, 648)
        btnCheckout.Name = "btnCheckout"
        btnCheckout.Size = New Size(140, 40)
        btnCheckout.TabIndex = 410
        btnCheckout.Text = "Checkout"
        btnCheckout.UseVisualStyleBackColor = True
        ' 
        ' btnBack
        ' 
        btnBack.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnBack.Location = New Point(12, 648)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(140, 40)
        btnBack.TabIndex = 411
        btnBack.Text = "Back to Main Menu"
        btnBack.UseVisualStyleBackColor = True
        ' 
        ' FormJakeR
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(716, 700)
        Controls.Add(pnlSeatLegend)
        Controls.Add(btnCheckout)
        Controls.Add(btnBack)
        Name = "FormJakeR"
        Text = "Jake R"
        pnlSeatLegend.ResumeLayout(False)
        pnlSeatLegend.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSeatLegend As Panel
    Friend WithEvents btnCheckout As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents lblAvailable As Label
    Friend WithEvents lblSelected As Label
    Friend WithEvents lblTaken As Label
    Friend WithEvents pnlAvailableColor As Panel
    Friend WithEvents pnlSelectedColor As Panel
    Friend WithEvents pnlTakenColor As Panel
End Class
