<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormConfirmSeats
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
        lblInstructions = New Label()
        lvSeats = New ListView()
        colSeat = New ColumnHeader()
        colPosition = New ColumnHeader()
        colPrice = New ColumnHeader()
        lblSeatCount = New Label()
        lblTotal = New Label()
        btnChangeSeats = New Button()
        btnPay = New Button()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(20, 16)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(183, 25)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Confirm Your Seats"
        ' 
        ' lblFlight
        ' 
        lblFlight.AutoSize = True
        lblFlight.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblFlight.Location = New Point(21, 50)
        lblFlight.Name = "lblFlight"
        lblFlight.Size = New Size(43, 19)
        lblFlight.TabIndex = 1
        lblFlight.Text = "Flight"
        ' 
        ' lblInstructions
        ' 
        lblInstructions.AutoSize = True
        lblInstructions.ForeColor = Color.DimGray
        lblInstructions.Location = New Point(21, 74)
        lblInstructions.Name = "lblInstructions"
        lblInstructions.Size = New Size(273, 15)
        lblInstructions.TabIndex = 2
        lblInstructions.Text = "Check your seats below. Click Pay to reserve them."
        ' 
        ' lvSeats
        ' 
        lvSeats.Columns.AddRange(New ColumnHeader() {colSeat, colPosition, colPrice})
        lvSeats.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lvSeats.FullRowSelect = True
        lvSeats.GridLines = True
        lvSeats.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lvSeats.Location = New Point(20, 100)
        lvSeats.MultiSelect = False
        lvSeats.Name = "lvSeats"
        lvSeats.Size = New Size(400, 230)
        lvSeats.TabIndex = 3
        lvSeats.UseCompatibleStateImageBehavior = False
        lvSeats.View = View.Details
        ' 
        ' colSeat
        ' 
        colSeat.Text = "Seat"
        colSeat.Width = 100
        ' 
        ' colPosition
        ' 
        colPosition.Text = "Position"
        colPosition.Width = 160
        ' 
        ' colPrice
        ' 
        colPrice.Text = "Price"
        colPrice.TextAlign = HorizontalAlignment.Right
        colPrice.Width = 115
        ' 
        ' lblSeatCount
        ' 
        lblSeatCount.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSeatCount.Location = New Point(20, 340)
        lblSeatCount.Name = "lblSeatCount"
        lblSeatCount.Size = New Size(150, 25)
        lblSeatCount.TabIndex = 4
        lblSeatCount.Text = "0 seats"
        lblSeatCount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblTotal
        ' 
        lblTotal.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotal.Location = New Point(170, 340)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(250, 25)
        lblTotal.TabIndex = 5
        lblTotal.Text = "Total: $0.00"
        lblTotal.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' btnChangeSeats
        ' 
        btnChangeSeats.DialogResult = DialogResult.Cancel
        btnChangeSeats.Location = New Point(20, 384)
        btnChangeSeats.Name = "btnChangeSeats"
        btnChangeSeats.Size = New Size(150, 40)
        btnChangeSeats.TabIndex = 7
        btnChangeSeats.Text = "Change Seats"
        btnChangeSeats.UseVisualStyleBackColor = True
        ' 
        ' btnPay
        ' 
        btnPay.BackColor = Color.MediumSeaGreen
        btnPay.FlatStyle = FlatStyle.Flat
        btnPay.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnPay.ForeColor = Color.White
        btnPay.Location = New Point(250, 384)
        btnPay.Name = "btnPay"
        btnPay.Size = New Size(170, 40)
        btnPay.TabIndex = 6
        btnPay.Text = "Pay"
        btnPay.UseVisualStyleBackColor = False
        ' 
        ' FormConfirmSeats
        ' 
        AcceptButton = btnPay
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = btnChangeSeats
        ClientSize = New Size(440, 444)
        Controls.Add(lblTitle)
        Controls.Add(lblFlight)
        Controls.Add(lblInstructions)
        Controls.Add(lvSeats)
        Controls.Add(lblSeatCount)
        Controls.Add(lblTotal)
        Controls.Add(btnChangeSeats)
        Controls.Add(btnPay)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormConfirmSeats"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Confirm Seats"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblFlight As Label
    Friend WithEvents lblInstructions As Label
    Friend WithEvents lvSeats As ListView
    Friend WithEvents colSeat As ColumnHeader
    Friend WithEvents colPosition As ColumnHeader
    Friend WithEvents colPrice As ColumnHeader
    Friend WithEvents lblSeatCount As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents btnChangeSeats As Button
    Friend WithEvents btnPay As Button
End Class
