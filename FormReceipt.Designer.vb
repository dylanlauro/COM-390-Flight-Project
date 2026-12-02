<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormReceipt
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
        pnlReceipt = New Panel()
        lblTitle = New Label()
        lblThanks = New Label()
        lblConfirmationCaption = New Label()
        lblConfirmationCode = New Label()
        lblFlight = New Label()
        lblPaidAt = New Label()
        lvReceipt = New ListView()
        colSeat = New ColumnHeader()
        colPosition = New ColumnHeader()
        colPrice = New ColumnHeader()
        lblTotal = New Label()
        btnDone = New Button()
        pnlReceipt.SuspendLayout()
        SuspendLayout()
        '
        ' pnlReceipt
        '
        pnlReceipt.BackColor = Color.White
        pnlReceipt.BorderStyle = BorderStyle.FixedSingle
        pnlReceipt.Controls.Add(lblTitle)
        pnlReceipt.Controls.Add(lblThanks)
        pnlReceipt.Controls.Add(lblConfirmationCaption)
        pnlReceipt.Controls.Add(lblConfirmationCode)
        pnlReceipt.Controls.Add(lblFlight)
        pnlReceipt.Controls.Add(lblPaidAt)
        pnlReceipt.Controls.Add(lvReceipt)
        pnlReceipt.Controls.Add(lblTotal)
        pnlReceipt.Location = New Point(20, 20)
        pnlReceipt.Name = "pnlReceipt"
        pnlReceipt.Size = New Size(400, 452)
        pnlReceipt.TabIndex = 0
        '
        ' lblTitle
        '
        lblTitle.Font = New Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.SeaGreen
        lblTitle.Location = New Point(0, 16)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(398, 32)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Payment Complete"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblThanks
        '
        lblThanks.ForeColor = Color.DimGray
        lblThanks.Location = New Point(0, 50)
        lblThanks.Name = "lblThanks"
        lblThanks.Size = New Size(398, 20)
        lblThanks.TabIndex = 1
        lblThanks.Text = "Thank you! Your seats are reserved."
        lblThanks.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblConfirmationCaption
        '
        lblConfirmationCaption.Location = New Point(0, 84)
        lblConfirmationCaption.Name = "lblConfirmationCaption"
        lblConfirmationCaption.Size = New Size(398, 18)
        lblConfirmationCaption.TabIndex = 2
        lblConfirmationCaption.Text = "Confirmation code"
        lblConfirmationCaption.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblConfirmationCode
        '
        lblConfirmationCode.Font = New Font("Consolas", 20F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblConfirmationCode.Location = New Point(0, 104)
        lblConfirmationCode.Name = "lblConfirmationCode"
        lblConfirmationCode.Size = New Size(398, 36)
        lblConfirmationCode.TabIndex = 3
        lblConfirmationCode.Text = "ABC123"
        lblConfirmationCode.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblFlight
        '
        lblFlight.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFlight.Location = New Point(18, 156)
        lblFlight.Name = "lblFlight"
        lblFlight.Size = New Size(362, 20)
        lblFlight.TabIndex = 4
        lblFlight.Text = "Flight"
        '
        ' lblPaidAt
        '
        lblPaidAt.ForeColor = Color.DimGray
        lblPaidAt.Location = New Point(18, 178)
        lblPaidAt.Name = "lblPaidAt"
        lblPaidAt.Size = New Size(362, 18)
        lblPaidAt.TabIndex = 5
        lblPaidAt.Text = "Paid"
        '
        ' lvReceipt
        '
        lvReceipt.BorderStyle = BorderStyle.FixedSingle
        lvReceipt.Columns.AddRange(New ColumnHeader() {colSeat, colPosition, colPrice})
        lvReceipt.Font = New Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lvReceipt.FullRowSelect = True
        lvReceipt.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lvReceipt.Location = New Point(18, 206)
        lvReceipt.MultiSelect = False
        lvReceipt.Name = "lvReceipt"
        lvReceipt.Size = New Size(362, 180)
        lvReceipt.TabIndex = 6
        lvReceipt.UseCompatibleStateImageBehavior = False
        lvReceipt.View = View.Details
        '
        ' colSeat
        '
        colSeat.Text = "Seat"
        colSeat.Width = 90
        '
        ' colPosition
        '
        colPosition.Text = "Position"
        colPosition.Width = 140
        '
        ' colPrice
        '
        colPrice.Text = "Price"
        colPrice.TextAlign = HorizontalAlignment.Right
        colPrice.Width = 110
        '
        ' lblTotal
        '
        lblTotal.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotal.Location = New Point(18, 400)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(362, 30)
        lblTotal.TabIndex = 7
        lblTotal.Text = "Total paid: $0.00"
        lblTotal.TextAlign = ContentAlignment.MiddleRight
        '
        ' btnDone
        '
        btnDone.DialogResult = DialogResult.OK
        btnDone.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnDone.Location = New Point(270, 488)
        btnDone.Name = "btnDone"
        btnDone.Size = New Size(150, 40)
        btnDone.TabIndex = 1
        btnDone.Text = "Done"
        btnDone.UseVisualStyleBackColor = True
        '
        ' FormReceipt
        '
        AcceptButton = btnDone
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        CancelButton = btnDone
        ClientSize = New Size(440, 548)
        Controls.Add(pnlReceipt)
        Controls.Add(btnDone)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "FormReceipt"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Receipt"
        pnlReceipt.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlReceipt As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblThanks As Label
    Friend WithEvents lblConfirmationCaption As Label
    Friend WithEvents lblConfirmationCode As Label
    Friend WithEvents lblFlight As Label
    Friend WithEvents lblPaidAt As Label
    Friend WithEvents lvReceipt As ListView
    Friend WithEvents colSeat As ColumnHeader
    Friend WithEvents colPosition As ColumnHeader
    Friend WithEvents colPrice As ColumnHeader
    Friend WithEvents lblTotal As Label
    Friend WithEvents btnDone As Button
End Class
