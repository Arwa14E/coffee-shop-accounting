Imports System.Data.SqlServerCe

Public Class manager_main_interface
    Dim conn As SqlCeConnection = Nothing
    Private Sub manager_main_interface_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        conn = New SqlCeConnection("Data Source =D:\Head_Coffee; Password =''")
        'TODO: This line of code loads data into the 'Caffee_DBDataSet7.Bills' table. You can move, or remove it, as needed.
        DateTimePicker1.Value = DateTime.Now

        Dim command As New SqlCeDataAdapter("SELECT * FROM [Bills] where [B_Date] = '" + DateTimePicker1.Value.ToShortDateString + "' ", conn)
        command.Fill(Me.Caffee_DBDataSet7.Bills)
        ' Me.BillsTableAdapter.Fill(Me.Caffee_DBDataSet7.Bills)
        Dim sum As Int32 = 0
        For i As Integer = 0 To DataGridView1.Rows.Count() - 1 Step +1

            sum += Convert.ToInt32(DataGridView1.Rows(i).Cells(8).Value)
         
        Next
       
        TextBox4.Text = sum.ToString()


    End Sub
    Private Sub Employees_Button1_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Employees_Button1.Click

        employees.Show()
    End Sub

    Private Sub Menu_items_Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Menu_items_Button2.Click

        items.Show()
    End Sub
    Private Sub Log_out_Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Log_out_Button3.Click
        Application.Exit()
    End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

        'Set the CheckBox selection.

        TextBox2.Text = row.Cells(1).Value
        TextBox11.Text = row.Cells(2).Value
        TextBox1.Text = row.Cells(3).Value
        TextBox12.Text = row.Cells(4).Value
        TextBox5.Text = row.Cells(5).Value
        TextBox3.Text = row.Cells(6).Value
        TextBox14.Text = row.Cells(8).Value

    End Sub

    Private Sub DateTimePicker1_ValueChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DateTimePicker1.ValueChanged
        Me.Caffee_DBDataSet7.Bills.Clear()
        'TODO: This line of code loads data into the 'Caffee_DBDataSet7.Bills' table. You can move, or remove it, as needed.
        conn = New SqlCeConnection("Data Source =D:\Head_Coffee; Password =''")
        conn.Open()
        Dim command As New SqlCeDataAdapter("SELECT * FROM [Bills] where [B_Date] = '" + DateTimePicker1.Value.ToShortDateString + "' ", conn)
        command.Fill(Me.Caffee_DBDataSet7.Bills)
        ' Me.BillsTableAdapter.Fill(Me.Caffee_DBDataSet7.Bills)

        Dim sum As Int32 = 0
        For i As Integer = 0 To DataGridView1.Rows.Count() - 1 Step +1

            sum += Convert.ToInt32(DataGridView1.Rows(i).Cells(8).Value)

        Next

        TextBox4.Text = sum.ToString()

    End Sub
End Class