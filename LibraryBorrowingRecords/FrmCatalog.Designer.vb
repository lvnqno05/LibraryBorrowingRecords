<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCatalog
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
        Button10 = New Button()
        Button9 = New Button()
        Button8 = New Button()
        TextBox1 = New TextBox()
        TabControl1 = New TabControl()
        TabPage1 = New TabPage()
        TabPage2 = New TabPage()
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
        Panel2.SuspendLayout()
        TabControl1.SuspendLayout()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(Button10)
        Panel2.Controls.Add(Button9)
        Panel2.Controls.Add(Button8)
        Panel2.Controls.Add(TextBox1)
        Panel2.Controls.Add(TabControl1)
        Panel2.Location = New Point(249, 41)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(933, 626)
        Panel2.TabIndex = 4
        ' 
        ' Button10
        ' 
        Button10.BackColor = Color.DarkGray
        Button10.Location = New Point(604, 9)
        Button10.Name = "Button10"
        Button10.Size = New Size(94, 29)
        Button10.TabIndex = 4
        Button10.Text = "Update"
        Button10.UseVisualStyleBackColor = False
        ' 
        ' Button9
        ' 
        Button9.BackColor = Color.LightGray
        Button9.Location = New Point(504, 9)
        Button9.Name = "Button9"
        Button9.Size = New Size(94, 29)
        Button9.TabIndex = 3
        Button9.Text = "Add"
        Button9.UseVisualStyleBackColor = False
        ' 
        ' Button8
        ' 
        Button8.BackColor = Color.FromArgb(CByte(211), CByte(207), CByte(195))
        Button8.Location = New Point(375, 8)
        Button8.Name = "Button8"
        Button8.Size = New Size(123, 29)
        Button8.TabIndex = 2
        Button8.Text = "Filter by Status"
        Button8.UseVisualStyleBackColor = False
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(705, 10)
        TextBox1.Name = "TextBox1"
        TextBox1.PlaceholderText = "Search "
        TextBox1.Size = New Size(219, 27)
        TextBox1.TabIndex = 1
        ' 
        ' TabControl1
        ' 
        TabControl1.Controls.Add(TabPage1)
        TabControl1.Controls.Add(TabPage2)
        TabControl1.Dock = DockStyle.Bottom
        TabControl1.Location = New Point(0, 17)
        TabControl1.Name = "TabControl1"
        TabControl1.SelectedIndex = 0
        TabControl1.Size = New Size(931, 607)
        TabControl1.TabIndex = 0
        ' 
        ' TabPage1
        ' 
        TabPage1.BorderStyle = BorderStyle.FixedSingle
        TabPage1.Font = New Font("STKaiti", 13.7999992F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        TabPage1.Location = New Point(4, 29)
        TabPage1.Name = "TabPage1"
        TabPage1.Padding = New Padding(3)
        TabPage1.Size = New Size(923, 574)
        TabPage1.TabIndex = 0
        TabPage1.Text = "Book List"
        TabPage1.UseVisualStyleBackColor = True
        ' 
        ' TabPage2
        ' 
        TabPage2.Location = New Point(4, 29)
        TabPage2.Name = "TabPage2"
        TabPage2.Padding = New Padding(3)
        TabPage2.Size = New Size(923, 574)
        TabPage2.TabIndex = 1
        TabPage2.Text = "Book Copies"
        TabPage2.UseVisualStyleBackColor = True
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
        ' FrmCatalog
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1222, 701)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(PictureBox1)
        Name = "FrmCatalog"
        Text = "FrmCatalog"
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        TabControl1.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel2 As Panel
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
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
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Button10 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents Button8 As Button
End Class
