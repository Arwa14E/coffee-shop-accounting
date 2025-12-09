Imports System.Data.SqlServerCe
Public Class items
    Dim conn As SqlCeConnection = Nothing
  

    Private Sub items_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'Caffee_DBDataSet5.Item_Graphics' table. You can move, or remove it, as needed.
        Me.Item_GraphicsTableAdapter.Fill(Me.Caffee_DBDataSet5.Item_Graphics)
        'TODO: This line of code loads data into the 'Caffee_DBDataSet3.Item_Drow' table. You can move, or remove it, as needed.
        Me.Item_DrowTableAdapter.Fill(Me.Caffee_DBDataSet3.Item_Drow)
        'TODO: This line of code loads data into the 'Caffee_DBDataSet1.Item_Sweet' table. You can move, or remove it, as needed.
        Me.Item_SweetTableAdapter.Fill(Me.Caffee_DBDataSet1.Item_Sweet)

        conn = New SqlCeConnection("Data Source =D:\Head_Coffee; Password =''")
        'TODO: This line of code loads data into the 'Caffee_DBDataSet2.Item_Coffee' table. You can move, or remove it, as needed.
        Me.Item_CoffeeTableAdapter.Fill(Me.Caffee_DBDataSet2.Item_Coffee)

    End Sub

    Private Sub Item_CoffeeDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Item_CoffeeDataGridView.CellContentClick
        Dim row As DataGridViewRow = Item_CoffeeDataGridView.Rows(e.RowIndex)

        'Set the CheckBox selection.
        TextBox1.Text = row.Cells(0).Value
        TextBox2.Text = row.Cells(1).Value
        TextBox3.Text = row.Cells(2).Value

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        conn.Open()

        Dim Cmd = New SqlCeCommand("Update [Item_Coffee] SET [IC_Name] ='" + TextBox2.Text + "',[IC_Price]='" + TextBox3.Text + "' WHERE [IC_ID] ='" + TextBox1.Text + "'", conn)

        Cmd.ExecuteNonQuery()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""

        Me.Item_CoffeeTableAdapter.Fill(Me.Caffee_DBDataSet2.Item_Coffee)


        conn.Close()
        MessageBox.Show("Update Sucsess")
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        conn.Open()

        Dim command1 As New SqlCeCommand("INSERT INTO [Item_Coffee]([IC_Name],[IC_Price]) VALUES ('" + TextBox2.Text + "','" + TextBox3.Text + "')", conn)

        command1.ExecuteNonQuery()

        conn.Close()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""

        Me.Item_CoffeeTableAdapter.Fill(Me.Caffee_DBDataSet2.Item_Coffee)


        MessageBox.Show("Save New Sucsess")
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click

        conn.Open()
        Dim Cmd = New SqlCeCommand("Delete [Item_Coffee]  WHERE [IC_ID] ='" + TextBox1.Text + "'", conn)
        Cmd.ExecuteNonQuery()
        Me.Item_CoffeeTableAdapter.Fill(Me.Caffee_DBDataSet2.Item_Coffee)
        conn.Close()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
       
        MessageBox.Show("Delete Sucsess")
    End Sub

    Private Sub Item_SweetDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Item_SweetDataGridView.CellContentClick
        Dim row As DataGridViewRow = Item_SweetDataGridView.Rows(e.RowIndex)

        'Set the CheckBox selection.
        TextBox4.Text = row.Cells(0).Value
        TextBox5.Text = row.Cells(1).Value
        TextBox6.Text = row.Cells(2).Value

    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        conn.Open()

        Dim Cmd = New SqlCeCommand("Update [Item_Sweet] SET [SI_Name] ='" + TextBox5.Text + "',[SI_Price]='" + TextBox6.Text + "' WHERE [SI_ID] ='" + TextBox1.Text + "'", conn)

        Cmd.ExecuteNonQuery()
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""

        Me.Item_SweetTableAdapter.Fill(Me.Caffee_DBDataSet1.Item_Sweet)


        conn.Close()
        MessageBox.Show("Update Sucsess")
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        conn.Open()

        Dim command1 As New SqlCeCommand("INSERT INTO [Item_Sweet]([SI_Name],[SI_Price]) VALUES ('" + TextBox5.Text + "','" + TextBox6.Text + "')", conn)

        command1.ExecuteNonQuery()

        conn.Close()
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""

        Me.Item_SweetTableAdapter.Fill(Me.Caffee_DBDataSet1.Item_Sweet)


        MessageBox.Show("Save New Sucsess")
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        conn.Open()
        Dim Cmd = New SqlCeCommand("Delete [Item_Sweet]  WHERE [SI_ID] ='" + TextBox1.Text + "'", conn)
        Cmd.ExecuteNonQuery()
        conn.Close()
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""

        Me.Item_SweetTableAdapter.Fill(Me.Caffee_DBDataSet1.Item_Sweet)

        MessageBox.Show("Delete Sucsess")
    End Sub

    Private Sub Item_GraphicsDataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Item_GraphicsDataGridView.CellContentClick
        Dim row As DataGridViewRow = Item_GraphicsDataGridView.Rows(e.RowIndex)

        'Set the CheckBox selection.
        TextBox7.Text = row.Cells(0).Value
        TextBox8.Text = row.Cells(1).Value
        TextBox9.Text = row.Cells(2).Value
    End Sub
    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        conn.Open()

        Dim Cmd = New SqlCeCommand("Update [Item_Graphics] SET [IG_Name] ='" + TextBox8.Text + "',[IG_Price]='" + TextBox9.Text + "' WHERE [IG_ID] ='" + TextBox7.Text + "'", conn)

        Cmd.ExecuteNonQuery()
        TextBox7.Text = ""
        TextBox8.Text = ""
        TextBox9.Text = ""

        Me.Item_GraphicsTableAdapter.Fill(Me.Caffee_DBDataSet5.Item_Graphics)


        conn.Close()
        MessageBox.Show("Update Sucsess")
    End Sub

    
    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        conn.Open()

        Dim command1 As New SqlCeCommand("INSERT INTO [Item_Graphics]([IG_Name],[IG_Price]) VALUES ('" + TextBox8.Text + "','" + TextBox9.Text + "')", conn)

        command1.ExecuteNonQuery()

        conn.Close()
        TextBox7.Text = ""
        TextBox8.Text = ""
        TextBox9.Text = ""

        Me.Item_GraphicsTableAdapter.Fill(Me.Caffee_DBDataSet5.Item_Graphics)


        MessageBox.Show("Save New Sucsess")
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        conn.Open()
        Dim Cmd = New SqlCeCommand("Delete [Item_Graphics]  WHERE [IG_ID] ='" + TextBox7.Text + "'", conn)
        Cmd.ExecuteNonQuery()
        conn.Close()
        TextBox7.Text = ""
        TextBox8.Text = ""
        TextBox9.Text = ""

        Me.Item_GraphicsTableAdapter.Fill(Me.Caffee_DBDataSet5.Item_Graphics)

        MessageBox.Show("Delete Sucsess")
    End Sub
End Class