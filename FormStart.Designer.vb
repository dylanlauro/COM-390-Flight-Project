<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormStart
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
        lblSubtitle = New Label()
        grpMembers = New GroupBox()
        btnShowDylan = New Button()
        btnShowJakeK = New Button()
        btnShowJakeR = New Button()
        btnShowRegression = New Button()
        grpMembers.SuspendLayout()
        SuspendLayout()
        '
        ' lblTitle
        '
        lblTitle.Font = New Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(0, 18)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(420, 34)
        lblTitle.TabIndex = 0
        lblTitle.Text = "COM 390 Flight Project"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblSubtitle
        '
        lblSubtitle.ForeColor = Color.DimGray
        lblSubtitle.Location = New Point(0, 54)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(420, 20)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Pick a group member to book seats on their flight"
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter
        '
        ' grpMembers
        '
        grpMembers.Controls.Add(btnShowDylan)
        grpMembers.Controls.Add(btnShowJakeK)
        grpMembers.Controls.Add(btnShowJakeR)
        grpMembers.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        grpMembers.Location = New Point(40, 88)
        grpMembers.Name = "grpMembers"
        grpMembers.Size = New Size(340, 196)
        grpMembers.TabIndex = 2
        grpMembers.TabStop = False
        grpMembers.Text = "Group Members"
        '
        ' btnShowDylan
        '
        btnShowDylan.Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnShowDylan.Location = New Point(20, 30)
        btnShowDylan.Name = "btnShowDylan"
        btnShowDylan.Size = New Size(300, 44)
        btnShowDylan.TabIndex = 0
        btnShowDylan.Text = "Dylan Lauro"
        btnShowDylan.UseVisualStyleBackColor = True
        '
        ' btnShowJakeK
        '
        btnShowJakeK.Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnShowJakeK.Location = New Point(20, 84)
        btnShowJakeK.Name = "btnShowJakeK"
        btnShowJakeK.Size = New Size(300, 44)
        btnShowJakeK.TabIndex = 1
        btnShowJakeK.Text = "Jake Krumsiek"
        btnShowJakeK.UseVisualStyleBackColor = True
        '
        ' btnShowJakeR
        '
        btnShowJakeR.Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnShowJakeR.Location = New Point(20, 138)
        btnShowJakeR.Name = "btnShowJakeR"
        btnShowJakeR.Size = New Size(300, 44)
        btnShowJakeR.TabIndex = 2
        btnShowJakeR.Text = "Jake Rosa-Chaves"
        btnShowJakeR.UseVisualStyleBackColor = True
        '
        ' btnShowRegression
        '
        btnShowRegression.BackColor = Color.SteelBlue
        btnShowRegression.FlatStyle = FlatStyle.Flat
        btnShowRegression.Font = New Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnShowRegression.ForeColor = Color.White
        btnShowRegression.Location = New Point(40, 300)
        btnShowRegression.Name = "btnShowRegression"
        btnShowRegression.Size = New Size(340, 48)
        btnShowRegression.TabIndex = 3
        btnShowRegression.Text = "Regression Analysis"
        btnShowRegression.UseVisualStyleBackColor = False
        '
        ' FormStart
        '
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(420, 372)
        Controls.Add(lblTitle)
        Controls.Add(lblSubtitle)
        Controls.Add(grpMembers)
        Controls.Add(btnShowRegression)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "FormStart"
        StartPosition = FormStartPosition.CenterScreen
        Text = "COM 390 Flight Project"
        grpMembers.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents grpMembers As GroupBox
    Friend WithEvents btnShowDylan As Button
    Friend WithEvents btnShowJakeK As Button
    Friend WithEvents btnShowJakeR As Button
    Friend WithEvents btnShowRegression As Button
End Class
