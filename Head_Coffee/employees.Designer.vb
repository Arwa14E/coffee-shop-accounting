<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class employees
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
        Me.components = New System.ComponentModel.Container()
        Dim C_fnameLabel As System.Windows.Forms.Label
        Dim C_lnameLabel As System.Windows.Forms.Label
        Dim C_salaryLabel As System.Windows.Forms.Label
        Dim C_NumberLabel As System.Windows.Forms.Label
        Dim C_PassLabel As System.Windows.Forms.Label
        Dim Label1 As System.Windows.Forms.Label
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.TextBox5 = New System.Windows.Forms.TextBox()
        Me.TextBox6 = New System.Windows.Forms.TextBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.CIdDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CfnameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ClnameDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CsalaryDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CPassDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CNumberDataGridViewTextBoxColumn = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CasherBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Caffee_DBDataSet4 = New Head_Coffee.Caffee_DBDataSet4()
        Me.CasherTableAdapter = New Head_Coffee.Caffee_DBDataSet4TableAdapters.CasherTableAdapter()
        C_fnameLabel = New System.Windows.Forms.Label()
        C_lnameLabel = New System.Windows.Forms.Label()
        C_salaryLabel = New System.Windows.Forms.Label()
        C_NumberLabel = New System.Windows.Forms.Label()
        C_PassLabel = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CasherBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Caffee_DBDataSet4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'C_fnameLabel
        '
        C_fnameLabel.AutoSize = True
        C_fnameLabel.Font = New System.Drawing.Font("Tahoma", 14.0!)
        C_fnameLabel.Location = New System.Drawing.Point(33, 69)
        C_fnameLabel.Name = "C_fnameLabel"
        C_fnameLabel.Size = New System.Drawing.Size(101, 23)
        C_fnameLabel.TabIndex = 4
        C_fnameLabel.Text = "first name:"
        '
        'C_lnameLabel
        '
        C_lnameLabel.AutoSize = True
        C_lnameLabel.Font = New System.Drawing.Font("Tahoma", 14.0!)
        C_lnameLabel.Location = New System.Drawing.Point(36, 110)
        C_lnameLabel.Name = "C_lnameLabel"
        C_lnameLabel.Size = New System.Drawing.Size(98, 23)
        C_lnameLabel.TabIndex = 6
        C_lnameLabel.Text = "last name:"
        '
        'C_salaryLabel
        '
        C_salaryLabel.AutoSize = True
        C_salaryLabel.Font = New System.Drawing.Font("Tahoma", 14.0!)
        C_salaryLabel.Location = New System.Drawing.Point(69, 150)
        C_salaryLabel.Name = "C_salaryLabel"
        C_salaryLabel.Size = New System.Drawing.Size(65, 23)
        C_salaryLabel.TabIndex = 8
        C_salaryLabel.Text = "salary:"
        '
        'C_NumberLabel
        '
        C_NumberLabel.AutoSize = True
        C_NumberLabel.Font = New System.Drawing.Font("Tahoma", 14.0!)
        C_NumberLabel.Location = New System.Drawing.Point(47, 230)
        C_NumberLabel.Name = "C_NumberLabel"
        C_NumberLabel.Size = New System.Drawing.Size(85, 23)
        C_NumberLabel.TabIndex = 12
        C_NumberLabel.Text = "Number:"
        '
        'C_PassLabel
        '
        C_PassLabel.AutoSize = True
        C_PassLabel.Font = New System.Drawing.Font("Tahoma", 14.0!)
        C_PassLabel.Location = New System.Drawing.Point(81, 190)
        C_PassLabel.Name = "C_PassLabel"
        C_PassLabel.Size = New System.Drawing.Size(53, 23)
        C_PassLabel.TabIndex = 10
        C_PassLabel.Text = "Pass:"
        '
        'Label1
        '
        Label1.AutoSize = True
        Label1.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Label1.Location = New System.Drawing.Point(97, 30)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(37, 23)
        Label1.TabIndex = 4
        Label1.Text = "ID:"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(109, 287)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(117, 37)
        Me.Button1.TabIndex = 14
        Me.Button1.Text = "Save Edit"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(109, 330)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(117, 37)
        Me.Button2.TabIndex = 14
        Me.Button2.Text = "Save new"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(109, 373)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(117, 37)
        Me.Button3.TabIndex = 14
        Me.Button3.Text = "Delete"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'TextBox1
        '
        Me.TextBox1.Enabled = False
        Me.TextBox1.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.TextBox1.Location = New System.Drawing.Point(144, 27)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(137, 30)
        Me.TextBox1.TabIndex = 5
        '
        'TextBox2
        '
        Me.TextBox2.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.TextBox2.Location = New System.Drawing.Point(144, 66)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(137, 30)
        Me.TextBox2.TabIndex = 5
        '
        'TextBox3
        '
        Me.TextBox3.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.TextBox3.Location = New System.Drawing.Point(144, 107)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(137, 30)
        Me.TextBox3.TabIndex = 5
        '
        'TextBox4
        '
        Me.TextBox4.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.TextBox4.Location = New System.Drawing.Point(144, 145)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(137, 30)
        Me.TextBox4.TabIndex = 5
        '
        'TextBox5
        '
        Me.TextBox5.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.TextBox5.Location = New System.Drawing.Point(144, 186)
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.Size = New System.Drawing.Size(137, 30)
        Me.TextBox5.TabIndex = 5
        '
        'TextBox6
        '
        Me.TextBox6.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.TextBox6.Location = New System.Drawing.Point(144, 227)
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.Size = New System.Drawing.Size(137, 30)
        Me.TextBox6.TabIndex = 5
        '
        'DataGridView1
        '
        Me.DataGridView1.AutoGenerateColumns = False
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.CIdDataGridViewTextBoxColumn, Me.CfnameDataGridViewTextBoxColumn, Me.ClnameDataGridViewTextBoxColumn, Me.CsalaryDataGridViewTextBoxColumn, Me.CPassDataGridViewTextBoxColumn, Me.CNumberDataGridViewTextBoxColumn})
        Me.DataGridView1.DataSource = Me.CasherBindingSource
        Me.DataGridView1.Location = New System.Drawing.Point(301, 30)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(665, 399)
        Me.DataGridView1.TabIndex = 15
        '
        'CIdDataGridViewTextBoxColumn
        '
        Me.CIdDataGridViewTextBoxColumn.DataPropertyName = "C-Id"
        Me.CIdDataGridViewTextBoxColumn.HeaderText = "C-Id"
        Me.CIdDataGridViewTextBoxColumn.Name = "CIdDataGridViewTextBoxColumn"
        Me.CIdDataGridViewTextBoxColumn.ReadOnly = True
        '
        'CfnameDataGridViewTextBoxColumn
        '
        Me.CfnameDataGridViewTextBoxColumn.DataPropertyName = "C-fname"
        Me.CfnameDataGridViewTextBoxColumn.HeaderText = "C-fname"
        Me.CfnameDataGridViewTextBoxColumn.Name = "CfnameDataGridViewTextBoxColumn"
        '
        'ClnameDataGridViewTextBoxColumn
        '
        Me.ClnameDataGridViewTextBoxColumn.DataPropertyName = "C-lname"
        Me.ClnameDataGridViewTextBoxColumn.HeaderText = "C-lname"
        Me.ClnameDataGridViewTextBoxColumn.Name = "ClnameDataGridViewTextBoxColumn"
        '
        'CsalaryDataGridViewTextBoxColumn
        '
        Me.CsalaryDataGridViewTextBoxColumn.DataPropertyName = "C-salary"
        Me.CsalaryDataGridViewTextBoxColumn.HeaderText = "C-salary"
        Me.CsalaryDataGridViewTextBoxColumn.Name = "CsalaryDataGridViewTextBoxColumn"
        '
        'CPassDataGridViewTextBoxColumn
        '
        Me.CPassDataGridViewTextBoxColumn.DataPropertyName = "C-Pass"
        Me.CPassDataGridViewTextBoxColumn.HeaderText = "C-Pass"
        Me.CPassDataGridViewTextBoxColumn.Name = "CPassDataGridViewTextBoxColumn"
        '
        'CNumberDataGridViewTextBoxColumn
        '
        Me.CNumberDataGridViewTextBoxColumn.DataPropertyName = "C-Number"
        Me.CNumberDataGridViewTextBoxColumn.HeaderText = "C-Number"
        Me.CNumberDataGridViewTextBoxColumn.Name = "CNumberDataGridViewTextBoxColumn"
        '
        'CasherBindingSource
        '
        Me.CasherBindingSource.DataMember = "Casher"
        Me.CasherBindingSource.DataSource = Me.Caffee_DBDataSet4
        '
        'Caffee_DBDataSet4
        '
        Me.Caffee_DBDataSet4.DataSetName = "Caffee_DBDataSet4"
        Me.Caffee_DBDataSet4.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        '
        'CasherTableAdapter
        '
        Me.CasherTableAdapter.ClearBeforeFill = True
        '
        'employees
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Head_Coffee.My.Resources.Resources.BACKGRAUND
        Me.ClientSize = New System.Drawing.Size(978, 441)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Label1)
        Me.Controls.Add(C_fnameLabel)
        Me.Controls.Add(Me.TextBox6)
        Me.Controls.Add(Me.TextBox5)
        Me.Controls.Add(Me.TextBox3)
        Me.Controls.Add(Me.TextBox4)
        Me.Controls.Add(Me.TextBox2)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(C_lnameLabel)
        Me.Controls.Add(C_salaryLabel)
        Me.Controls.Add(C_PassLabel)
        Me.Controls.Add(C_NumberLabel)
        Me.Name = "employees"
        Me.Text = "employees"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CasherBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Caffee_DBDataSet4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox3 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox4 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox5 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox6 As System.Windows.Forms.TextBox
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents Caffee_DBDataSet4 As Head_Coffee.Caffee_DBDataSet4
    Friend WithEvents CasherBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents CasherTableAdapter As Head_Coffee.Caffee_DBDataSet4TableAdapters.CasherTableAdapter
    Friend WithEvents CIdDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CfnameDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents ClnameDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CsalaryDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CPassDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents CNumberDataGridViewTextBoxColumn As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
