<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnGO = New System.Windows.Forms.Button()
        Me.txtInputofname = New System.Windows.Forms.TextBox()
        Me.lblInputInfo = New System.Windows.Forms.Label()
        Me.lblOutputresult = New System.Windows.Forms.Label()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(368, 24)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CloseToolStripMenuItem, Me.ClearToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'CloseToolStripMenuItem
        '
        Me.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        Me.CloseToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.CloseToolStripMenuItem.Text = "Exit"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'btnGO
        '
        Me.btnGO.Location = New System.Drawing.Point(12, 85)
        Me.btnGO.Name = "btnGO"
        Me.btnGO.Size = New System.Drawing.Size(75, 23)
        Me.btnGO.TabIndex = 1
        Me.btnGO.Text = "Process"
        Me.btnGO.UseVisualStyleBackColor = True
        '
        'txtInputofname
        '
        Me.txtInputofname.Location = New System.Drawing.Point(12, 59)
        Me.txtInputofname.Name = "txtInputofname"
        Me.txtInputofname.Size = New System.Drawing.Size(100, 20)
        Me.txtInputofname.TabIndex = 2
        '
        'lblInputInfo
        '
        Me.lblInputInfo.AutoSize = True
        Me.lblInputInfo.Location = New System.Drawing.Point(13, 33)
        Me.lblInputInfo.Name = "lblInputInfo"
        Me.lblInputInfo.Size = New System.Drawing.Size(307, 13)
        Me.lblInputInfo.TabIndex = 3
        Me.lblInputInfo.Text = "Please Input your name (ex FirstName, MiddleName, LastName)"
        '
        'lblOutputresult
        '
        Me.lblOutputresult.AutoSize = True
        Me.lblOutputresult.Location = New System.Drawing.Point(12, 123)
        Me.lblOutputresult.Name = "lblOutputresult"
        Me.lblOutputresult.Size = New System.Drawing.Size(0, 13)
        Me.lblOutputresult.TabIndex = 4
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGray
        Me.ClientSize = New System.Drawing.Size(368, 175)
        Me.Controls.Add(Me.lblOutputresult)
        Me.Controls.Add(Me.lblInputInfo)
        Me.Controls.Add(Me.txtInputofname)
        Me.Controls.Add(Me.btnGO)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "String Manipulation #1"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnGO As Button
    Friend WithEvents txtInputofname As TextBox
    Friend WithEvents lblInputInfo As Label
    Friend WithEvents lblOutputresult As Label
End Class
