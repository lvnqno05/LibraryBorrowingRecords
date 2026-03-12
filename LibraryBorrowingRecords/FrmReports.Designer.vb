<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmReports
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel2 = New Panel()
        Panel1 = New Panel()
        Label1 = New Label()
        Button6 = New Button()
        Button7 = New Button()
        Button5 = New Button()
        Button4 = New Button()
        Button3 = New Button()
        Button2 = New Button()
        Button1 = New Button()
        PictureBox1 = New PictureBox()
        DateTimePicker1 = New DateTimePicker()
        DateTimePicker2 = New DateTimePicker()
        Label2 = New Label()
        ComboBox1 = New ComboBox()
        Button8 = New Button()
        DataGridView1 = New DataGridView()
        Label4 = New Label()
        Label5 = New Label()
        Label3 = New Label()
        Panel3 = New Panel()
        Panel2.SuspendLayout()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(Panel3)
        Panel2.Controls.Add(Label3)
        Panel2.Controls.Add(Label5)
        Panel2.Controls.Add(Label4)
        Panel2.Controls.Add(Button8)
        Panel2.Controls.Add(ComboBox1)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(DateTimePicker2)
        Panel2.Controls.Add(DateTimePicker1)
        Panel2.Location = New Point(249, 41)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(933, 626)
        Panel2.TabIndex = 4
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Cornsilk
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(Button6)
        Panel1.Controls.Add(Button7)
        Panel1.Controls.Add(Button5)
        Panel1.Controls.Add(Button4)
        Panel1.Controls.Add(Button3)
        Panel1.Controls.Add(Button2)
        Panel1.Controls.Add(Button1)
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(206, 701)
        Panel1.TabIndex = 3
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("STFangsong", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(40, 42)
        Label1.Name = "Label1"
        Label1.Size = New Size(133, 34)
        Label1.TabIndex = 1
        Label1.Text = "Welcome"
        ' 
        ' Button6
        ' 
        Button6.BackColor = Color.LightGray
        Button6.Font = New Font("STFangsong", 11.999999F)
        Button6.Location = New Point(24, 629)
        Button6.Name = "Button6"
        Button6.Size = New Size(160, 39)
        Button6.TabIndex = 2
        Button6.Text = "Logout"
        Button6.UseVisualStyleBackColor = False
        ' 
        ' Button7
        ' 
        Button7.BackColor = Color.FromArgb(CByte(211), CByte(207), CByte(195))
        Button7.Font = New Font("STFangsong", 11.999999F)
        Button7.Location = New Point(24, 566)
        Button7.Name = "Button7"
        Button7.Size = New Size(160, 57)
        Button7.TabIndex = 3
        Button7.Text = "Sync to Central"
        Button7.UseVisualStyleBackColor = False
        ' 
        ' Button5
        ' 
        Button5.BackColor = Color.White
        Button5.Font = New Font("STFangsong", 11.999999F)
        Button5.Location = New Point(24, 430)
        Button5.Name = "Button5"
        Button5.Size = New Size(160, 57)
        Button5.TabIndex = 5
        Button5.Text = "Audit Logs"
        Button5.UseVisualStyleBackColor = False
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.White
        Button4.Font = New Font("STFangsong", 11.999999F)
        Button4.Location = New Point(24, 351)
        Button4.Name = "Button4"
        Button4.Size = New Size(160, 57)
        Button4.TabIndex = 4
        Button4.Text = "Reports"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.White
        Button3.Font = New Font("STFangsong", 11.999999F)
        Button3.Location = New Point(24, 274)
        Button3.Name = "Button3"
        Button3.Size = New Size(160, 57)
        Button3.TabIndex = 3
        Button3.Text = "Circulation"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.White
        Button2.Font = New Font("STFangsong", 11.999999F)
        Button2.Location = New Point(24, 198)
        Button2.Name = "Button2"
        Button2.Size = New Size(160, 57)
        Button2.TabIndex = 2
        Button2.Text = "Catalog"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.White
        Button1.Font = New Font("STFangsong", 11.999999F)
        Button1.Location = New Point(24, 123)
        Button1.Name = "Button1"
        Button1.Size = New Size(160, 57)
        Button1.TabIndex = 1
        Button1.Text = "Users"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BorderStyle = BorderStyle.FixedSingle
        PictureBox1.Dock = DockStyle.Fill
        PictureBox1.Image = My.Resources.Resources.dl
        PictureBox1.Location = New Point(0, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1222, 701)
        PictureBox1.TabIndex = 5
        PictureBox1.TabStop = False
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Font = New Font("STKaiti", 11.999999F)
        DateTimePicker1.Location = New Point(123, 91)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(250, 34)
        DateTimePicker1.TabIndex = 0
        ' 
        ' DateTimePicker2
        ' 
        DateTimePicker2.Font = New Font("STKaiti", 11.999999F)
        DateTimePicker2.Location = New Point(441, 91)
        DateTimePicker2.Name = "DateTimePicker2"
        DateTimePicker2.Size = New Size(250, 34)
        DateTimePicker2.TabIndex = 1
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("STKaiti", 11.999999F)
        Label2.Location = New Point(64, 99)
        Label2.Name = "Label2"
        Label2.Size = New Size(53, 22)
        Label2.TabIndex = 2
        Label2.Text = "From"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.Font = New Font("STKaiti", 11.999999F)
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(177, 154)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(196, 30)
        ComboBox1.TabIndex = 3
        ' 
        ' Button8
        ' 
        Button8.BackColor = Color.LightGray
        Button8.Font = New Font("STKaiti", 11.999999F)
        Button8.Location = New Point(729, 158)
        Button8.Name = "Button8"
        Button8.Size = New Size(130, 39)
        Button8.TabIndex = 4
        Button8.Text = "Generate"
        Button8.UseVisualStyleBackColor = False
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(3, 3)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(789, 380)
        DataGridView1.TabIndex = 5
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("STKaiti", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(415, 30)
        Label4.Name = "Label4"
        Label4.Size = New Size(107, 34)
        Label4.TabIndex = 7
        Label4.Text = "Reports"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("STKaiti", 11.999999F)
        Label5.Location = New Point(403, 99)
        Label5.Name = "Label5"
        Label5.Size = New Size(32, 22)
        Label5.TabIndex = 8
        Label5.Text = "To"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("STKaiti", 11.999999F)
        Label3.Location = New Point(64, 157)
        Label3.Name = "Label3"
        Label3.Size = New Size(107, 22)
        Label3.TabIndex = 9
        Label3.Text = "Report Type"
        ' 
        ' Panel3
        ' 
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(DataGridView1)
        Panel3.Location = New Point(64, 203)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(795, 386)
        Panel3.TabIndex = 10
        ' 
        ' FrmReports
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1222, 701)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(PictureBox1)
        Name = "FrmReports"
        Text = "FrmReports"
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Button6 As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents DateTimePicker2 As DateTimePicker
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Button8 As Button
    Friend WithEvents Panel3 As Panel
End Class
