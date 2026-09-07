<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        GroupBox1 = New GroupBox()
        TableLayoutPanel1 = New TableLayoutPanel()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        cmbDevices = New ComboBox()
        GroupBox2 = New GroupBox()
        TrackBar1 = New TrackBar()
        Label4 = New Label()
        GroupBox3 = New GroupBox()
        Button1 = New Button()
        nudRed = New NumericUpDown()
        nudGreen = New NumericUpDown()
        nudBlue = New NumericUpDown()
        GroupBox1.SuspendLayout()
        TableLayoutPanel1.SuspendLayout()
        GroupBox2.SuspendLayout()
        CType(TrackBar1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox3.SuspendLayout()
        CType(nudRed, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudGreen, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudBlue, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(TableLayoutPanel1)
        GroupBox1.Location = New Point(12, 12)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(140, 109)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "Color"
        ' 
        ' TableLayoutPanel1
        ' 
        TableLayoutPanel1.ColumnCount = 2
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50F))
        TableLayoutPanel1.Controls.Add(nudBlue, 1, 2)
        TableLayoutPanel1.Controls.Add(nudGreen, 1, 1)
        TableLayoutPanel1.Controls.Add(nudRed, 1, 0)
        TableLayoutPanel1.Controls.Add(Label3, 0, 2)
        TableLayoutPanel1.Controls.Add(Label2, 0, 1)
        TableLayoutPanel1.Controls.Add(Label1, 0, 0)
        TableLayoutPanel1.Dock = DockStyle.Fill
        TableLayoutPanel1.Location = New Point(3, 19)
        TableLayoutPanel1.Name = "TableLayoutPanel1"
        TableLayoutPanel1.RowCount = 3
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel1.RowStyles.Add(New RowStyle(SizeType.Percent, 33.3333321F))
        TableLayoutPanel1.Size = New Size(134, 87)
        TableLayoutPanel1.TabIndex = 0
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Dock = DockStyle.Right
        Label3.Location = New Point(31, 58)
        Label3.Name = "Label3"
        Label3.Size = New Size(33, 29)
        Label3.TabIndex = 7
        Label3.Text = "Blue:"
        Label3.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Dock = DockStyle.Right
        Label2.Location = New Point(23, 29)
        Label2.Name = "Label2"
        Label2.Size = New Size(41, 29)
        Label2.TabIndex = 5
        Label2.Text = "Green:"
        Label2.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Dock = DockStyle.Right
        Label1.Location = New Point(34, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(30, 29)
        Label1.TabIndex = 4
        Label1.Text = "Red:"
        Label1.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' cmbDevices
        ' 
        cmbDevices.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDevices.FormattingEnabled = True
        cmbDevices.Location = New Point(6, 24)
        cmbDevices.Name = "cmbDevices"
        cmbDevices.Size = New Size(137, 23)
        cmbDevices.TabIndex = 3
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(TrackBar1)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Location = New Point(158, 18)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(196, 71)
        GroupBox2.TabIndex = 1
        GroupBox2.TabStop = False
        GroupBox2.Text = "Brightness"
        ' 
        ' TrackBar1
        ' 
        TrackBar1.Location = New Point(6, 22)
        TrackBar1.Name = "TrackBar1"
        TrackBar1.Size = New Size(143, 45)
        TrackBar1.TabIndex = 7
        TrackBar1.TickStyle = TickStyle.Both
        TrackBar1.Value = 6
        ' 
        ' Label4
        ' 
        Label4.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Label4.AutoSize = True
        Label4.Location = New Point(161, 35)
        Label4.Name = "Label4"
        Label4.Size = New Size(29, 15)
        Label4.TabIndex = 0
        Label4.Text = "60%"
        Label4.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(cmbDevices)
        GroupBox3.Location = New Point(360, 18)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(149, 57)
        GroupBox3.TabIndex = 1
        GroupBox3.TabStop = False
        GroupBox3.Text = "Send to device"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(449, 98)
        Button1.Name = "Button1"
        Button1.Size = New Size(60, 23)
        Button1.TabIndex = 2
        Button1.Text = "Set"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' nudRed
        ' 
        nudRed.Location = New Point(70, 3)
        nudRed.Maximum = New Decimal(New Integer() {255, 0, 0, 0})
        nudRed.Name = "nudRed"
        nudRed.Size = New Size(57, 23)
        nudRed.TabIndex = 3
        nudRed.Value = New Decimal(New Integer() {50, 0, 0, 0})
        ' 
        ' nudGreen
        ' 
        nudGreen.Location = New Point(70, 32)
        nudGreen.Maximum = New Decimal(New Integer() {255, 0, 0, 0})
        nudGreen.Name = "nudGreen"
        nudGreen.Size = New Size(57, 23)
        nudGreen.TabIndex = 4
        nudGreen.Value = New Decimal(New Integer() {50, 0, 0, 0})
        ' 
        ' nudBlue
        ' 
        nudBlue.Location = New Point(70, 61)
        nudBlue.Maximum = New Decimal(New Integer() {255, 0, 0, 0})
        nudBlue.Name = "nudBlue"
        nudBlue.Size = New Size(57, 23)
        nudBlue.TabIndex = 4
        nudBlue.Value = New Decimal(New Integer() {50, 0, 0, 0})
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(521, 135)
        Controls.Add(Button1)
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Demo"
        GroupBox1.ResumeLayout(False)
        TableLayoutPanel1.ResumeLayout(False)
        TableLayoutPanel1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        CType(TrackBar1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox3.ResumeLayout(False)
        CType(nudRed, ComponentModel.ISupportInitialize).EndInit()
        CType(nudGreen, ComponentModel.ISupportInitialize).EndInit()
        CType(nudBlue, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Button1 As Button
    Friend WithEvents cmbDevices As ComboBox
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TrackBar1 As TrackBar
    Friend WithEvents nudBlue As NumericUpDown
    Friend WithEvents nudGreen As NumericUpDown
    Friend WithEvents nudRed As NumericUpDown

End Class
