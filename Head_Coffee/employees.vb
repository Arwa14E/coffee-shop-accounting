Imports System.Data.SqlServerCe

Public Class employees

    Dim conn As SqlCeConnection = Nothing



    Private Sub employees_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'Caffee_DBDataSet4.Casher' table. You can move, or remove it, as needed.
        Me.CasherTableAdapter.Fill(Me.Caffee_DBDataSet4.Casher)
        'TODO: This line of code loads data into the 'Caffee_DBDataSet4.Casher' table. You can move, or remove it, as needed.

        conn = New SqlCeConnection("Data Source =D:\Head_Coffee; Password =''")
    End Sub


    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click

        conn.Open()

        Dim command1 As New SqlCeCommand("INSERT INTO [Casher]([C-fname],[C-lname],[C-salary],[C-Pass],[C-Number]) VALUES ('" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + TextBox5.Text + "','" + TextBox6.Text + "')", conn)

        command1.ExecuteNonQuery()

        conn.Close()
        Me.CasherTableAdapter.Fill(Me.Caffee_DBDataSet4.Casher)
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        MessageBox.Show("Save New Sucsess")

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        conn.Open()

        Dim Cmd = New SqlCeCommand("Update [Casher] SET [C-fname] ='" + TextBox2.Text + "',[C-lname]='" + TextBox3.Text + "',[C-salary]='" + TextBox4.Text + "',[C-Pass]='" + TextBox5.Text + "',[C-Number]='" + TextBox6.Text + "' WHERE [C-Id] ='" + TextBox1.Text + "'", conn)
        
        Cmd.ExecuteNonQuery()
        Me.CasherTableAdapter.Fill(Me.Caffee_DBDataSet4.Casher)


        conn.Close()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        MessageBox.Show("Update Sucsess")
    End Sub


    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

        'Set the CheckBox selection.
        TextBox1.Text = row.Cells(0).Value
        TextBox2.Text = row.Cells(1).Value
        TextBox3.Text = row.Cells(2).Value
        TextBox4.Text = row.Cells(3).Value
        TextBox5.Text = row.Cells(4).Value
        TextBox6.Text = row.Cells(5).Value


    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        conn.Open()

        Dim Cmd = New SqlCeCommand("Delete [Casher]  WHERE [C-Id] ='" + TextBox1.Text + "'", conn)

        Cmd.ExecuteNonQuery()
        Me.CasherTableAdapter.Fill(Me.Caffee_DBDataSet4.Casher)


        conn.Close()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        MessageBox.Show("Delete Sucsess")

    End Sub
End Class