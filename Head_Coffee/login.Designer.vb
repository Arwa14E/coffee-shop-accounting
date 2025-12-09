<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class login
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
        Me.PASS_TextBox2 = New System.Windows.Forms.TextBox()
        Me.ID_TextBox1 = New System.Windows.Forms.TextBox()
        Me.M_login_Button1 = New System.Windows.Forms.Button()
        Me.casher_RadioButton2 = New System.Windows.Forms.RadioButton()
        Me.manager_RadioButton1 = New System.Windows.Forms.RadioButton()
        Me.logo = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.C_login_Button2 = New System.Windows.Forms.Button()
        CType(Me.logo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PASS_TextBox2
        '
        Me.PASS_TextBox2.Location = New System.Drawing.Point(406, 203)
        Me.PASS_TextBox2.Multiline = True
        Me.PASS_TextBox2.Name = "PASS_TextBox2"
        Me.PASS_TextBox2.Size = New System.Drawing.Size(396, 25)
        Me.PASS_TextBox2.TabIndex = 12
        '
        'ID_TextBox1
        '
        Me.ID_TextBox1.Location = New System.Drawing.Point(406, 172)
        Me.ID_TextBox1.Multiline = True
        Me.ID_TextBox1.Name = "ID_TextBox1"
        Me.ID_TextBox1.Size = New System.Drawing.Size(396, 25)
        Me.ID_TextBox1.TabIndex = 11
        '
        'M_login_Button1
        '
        Me.M_login_Button1.BackColor = System.Drawing.Color.Bisque
        Me.M_login_Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.M_login_Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.M_login_Button1.Font = New System.Drawing.Font("Times New Roman", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.M_login_Button1.ForeColor = System.Drawing.Color.Black
        Me.M_login_Button1.Location = New System.Drawing.Point(406, 234)
        Me.M_login_Button1.Name = "M_login_Button1"
        Me.M_login_Button1.Size = New System.Drawing.Size(195, 72)
        Me.M_login_Button1.TabIndex = 10
        Me.M_login_Button1.Text = "LOG IN"
        Me.M_login_Button1.UseVisualStyleBackColor = False
        '
        'casher_RadioButton2
        '
        Me.casher_RadioButton2.AutoSize = True
        Me.casher_RadioButton2.BackColor = System.Drawing.Color.Transparent
        Me.casher_RadioButton2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.casher_RadioButton2.Font = New System.Drawing.Font("Wide Latin", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.casher_RadioButton2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.casher_RadioButton2.Location = New System.Drawing.Point(639, 104)
        Me.casher_RadioButton2.Name = "casher_RadioButton2"
        Me.casher_RadioButton2.Size = New System.Drawing.Size(202, 37)
        Me.casher_RadioButton2.TabIndex = 9
        Me.casher_RadioButton2.TabStop = True
        Me.casher_RadioButton2.Text = "Casher"
        Me.casher_RadioButton2.UseVisualStyleBackColor = False
        '
        'manager_RadioButton1
        '
        Me.manager_RadioButton1.AutoSize = True
        Me.manager_RadioButton1.BackColor = System.Drawing.Color.Transparent
        Me.manager_RadioButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.manager_RadioButton1.Font = New System.Drawing.Font("Wide Latin", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.manager_RadioButton1.Location = New System.Drawing.Point(372, 104)
        Me.manager_RadioButton1.Name = "manager_RadioButton1"
        Me.manager_RadioButton1.Size = New System.Drawing.Size(235, 37)
        Me.manager_RadioButton1.TabIndex = 8
        Me.manager_RadioButton1.TabStop = True
        Me.manager_RadioButton1.Text = "Manager"
        Me.manager_RadioButton1.UseVisualStyleBackColor = False
        '
        'logo
        '
        Me.logo.BackgroundImage = Global.Head_Coffee.My.Resources.Resources.head_coffee_logo
        Me.logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.logo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.logo.Location = New System.Drawing.Point(43, 82)
        Me.logo.Name = "logo"
        Me.logo.Size = New System.Drawing.Size(285, 213)
        Me.logo.TabIndex = 7
        Me.logo.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Red
        Me.Label1.Location = New System.Drawing.Point(415, 314)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(0, 18)
        Me.Label1.TabIndex = 13
        '
        'C_login_Button2
        '
        Me.C_login_Button2.BackColor = System.Drawing.Color.Bisque
        Me.C_login_Button2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.C_login_Button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.C_login_Button2.Font = New System.Drawing.Font("Times New Roman", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.C_login_Button2.ForeColor = System.Drawing.Color.Black
        Me.C_login_Button2.Location = New System.Drawing.Point(607, 234)
        Me.C_login_Button2.Name = "C_login_Button2"
        Me.C_login_Button2.Size = New System.Drawing.Size(195, 72)
        Me.C_login_Button2.TabIndex = 14
        Me.C_login_Button2.Text = "LOG IN"
        Me.C_login_Button2.UseVisualStyleBackColor = False
        '
        'login
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Head_Coffee.My.Resources.Resources.BACKGRAUND
        Me.ClientSize = New System.Drawing.Size(884, 441)
        Me.Controls.Add(Me.C_login_Button2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PASS_TextBox2)
        Me.Controls.Add(Me.ID_TextBox1)
        Me.Controls.Add(Me.M_login_Button1)
        Me.Controls.Add(Me.casher_RadioButton2)
        Me.Controls.Add(Me.manager_RadioButton1)
        Me.Controls.Add(Me.logo)
        Me.Name = "login"
        Me.Text = "login"
        CType(Me.logo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents PASS_TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents ID_TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents M_login_Button1 As System.Windows.Forms.Button
    Friend WithEvents casher_RadioButton2 As System.Windows.Forms.RadioButton
    Friend WithEvents manager_RadioButton1 As System.Windows.Forms.RadioButton
    Friend WithEvents logo As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents C_login_Button2 As System.Windows.Forms.Button
End Class
