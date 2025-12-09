Imports System.Data.SqlServerCe
Public Class menu_casher_interface
    Dim conn As SqlCeConnection = Nothing
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Application.Exit()
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'Caffee_DBDataSet6.Item_Graphics' table. You can move, or remove it, as needed.
        Me.Item_GraphicsTableAdapter.Fill(Me.Caffee_DBDataSet6.Item_Graphics)
        'TODO: This line of code loads data into the 'Caffee_DBDataSet3.Item_Drow' table. You can move, or remove it, as needed.
        Me.Item_DrowTableAdapter.Fill(Me.Caffee_DBDataSet3.Item_Drow)
        'TODO: This line of code loads data into the 'Caffee_DBDataSet2.Item_Coffee' table. You can move, or remove it, as needed.
        Me.Item_CoffeeTableAdapter.Fill(Me.Caffee_DBDataSet2.Item_Coffee)
        'TODO: This line of code loads data into the 'Caffee_DBDataSet1.Item_Sweet' table. You can move, or remove it, as needed.
        Me.Item_SweetTableAdapter.Fill(Me.Caffee_DBDataSet1.Item_Sweet)

        ' Label6.Text = DateAndTime.Now.ToLongDateString

        conn = New SqlCeConnection("Data Source =D:\Head_Coffee; Password =''")

    End Sub

    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs)

    End Sub
    Private Sub DataGridView1_CellClick_1(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick

    End Sub

    Dim A As TextBox


    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        'Check to ensure that the row CheckBox is clicked.
        Try
            If e.RowIndex >= 0 Then

                'Reference the GridView Row.
                Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

                'Set the CheckBox selection.
                row.Cells("Check").Value = Convert.ToBoolean(row.Cells("Check").EditedFormattedValue)

                'If CheckBox is checked, display Message Box.
                If Convert.ToBoolean(row.Cells("Check").Value) Then
                    'MessageBox.Show(("Selected ID: " & row.Cells(1).Value))
                    Try
                        If Convert.ToInt32(row.Cells("COUNT").Value) > 1 Then

                        Else
                            row.Cells("COUNT").Value = "1"
                        End If
                    Catch

                    End Try


                    TextBox1.Text = ""
                    TextBox12.Text = "0"
                    For i As Integer = 0 To DataGridView1.Rows.Count() - 1 Step +1

                        ' rowAlreadyExist => if the row already exist on dataGridView2
                        Dim rowAlreadyExist As Boolean = False
                        Dim check As Boolean = DataGridView1.Rows(i).Cells("Check").Value

                        '  Dim row As DataGridViewRow = DataGridView1.Rows(i)
                        If check = True Then

                            TextBox1.Text += " *** " + DataGridView1.Rows(i).Cells(1).Value + "[ " + DataGridView1.Rows(i).Cells(4).Value + " ]"
                            TextBox12.Text = Convert.ToInt32(TextBox12.Text) + (Convert.ToInt32(DataGridView1.Rows(i).Cells(2).Value) * Convert.ToInt32(DataGridView1.Rows(i).Cells(4).Value))
                            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)
                        End If


                    Next
                Else
                    row.Cells("COUNT").Value = ""
                    TextBox1.Text = ""
                    TextBox12.Text = "0"
                    For i As Integer = 0 To DataGridView1.Rows.Count() - 1 Step +1

                        ' rowAlreadyExist => if the row already exist on dataGridView2
                        Dim rowAlreadyExist As Boolean = False
                        Dim check As Boolean = DataGridView1.Rows(i).Cells("Check").Value
                        '  Dim row As DataGridViewRow = DataGridView1.Rows(i)
                        If check = True Then

                            TextBox1.Text += " *** " + DataGridView1.Rows(i).Cells(1).Value + "[ " + DataGridView1.Rows(i).Cells(4).Value + " ]"
                            TextBox12.Text = Convert.ToInt32(TextBox12.Text) + (Convert.ToInt32(DataGridView1.Rows(i).Cells(2).Value) * Convert.ToInt32(DataGridView1.Rows(i).Cells(4).Value))
                            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)
                        End If


                    Next
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)


    End Sub



    Private Sub Receipt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)



    End Sub

    Private Sub txtnumbers(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)

    End Sub




    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        ' loop to check if the checkbox cell is checked

    End Sub

    Private Sub DataGridView1_CellLeave(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellLeave

    End Sub

    Private Sub DataGridView1_CellBeginEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellCancelEventArgs) Handles DataGridView1.CellBeginEdit

    End Sub

    Private Sub DataGridView1_CellEndEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellEndEdit
        'Check to ensure that the row CheckBox is clicked.
        Try
            If e.RowIndex >= 0 Then

                'Reference the GridView Row.
                Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

                'Set the CheckBox selection.
                row.Cells("Check").Value = Convert.ToBoolean(row.Cells("Check").EditedFormattedValue)

                'If CheckBox is checked, display Message Box.
                If Convert.ToBoolean(row.Cells("Check").Value) Then
                    'MessageBox.Show(("Selected ID: " & row.Cells(1).Value))
                    Try
                        If Convert.ToInt32(row.Cells("COUNT").Value) > 1 Then

                        Else
                            row.Cells("COUNT").Value = "1"
                        End If
                    Catch

                    End Try


                    TextBox1.Text = ""
                    TextBox12.Text = "0"
                    TextBox14.Text = "0"
                    For i As Integer = 0 To DataGridView1.Rows.Count() - 1 Step +1

                        ' rowAlreadyExist => if the row already exist on dataGridView2
                        Dim rowAlreadyExist As Boolean = False
                        Dim check As Boolean = DataGridView1.Rows(i).Cells("Check").Value

                        '  Dim row As DataGridViewRow = DataGridView1.Rows(i)
                        If check = True Then

                            TextBox1.Text += " *** " + DataGridView1.Rows(i).Cells(1).Value + "[ " + DataGridView1.Rows(i).Cells(4).Value + " ]"
                            TextBox12.Text = Convert.ToInt32(TextBox12.Text) + (Convert.ToInt32(DataGridView1.Rows(i).Cells(2).Value) * Convert.ToInt32(DataGridView1.Rows(i).Cells(4).Value))
                            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)
                        End If


                    Next
                Else
                    row.Cells("COUNT").Value = ""
                    TextBox1.Text = ""
                    TextBox12.Text = "0"
                    TextBox14.Text = "0"
                    For i As Integer = 0 To DataGridView1.Rows.Count() - 1 Step +1

                        ' rowAlreadyExist => if the row already exist on dataGridView2
                        Dim rowAlreadyExist As Boolean = False
                        Dim check As Boolean = DataGridView1.Rows(i).Cells("Check").Value
                        '  Dim row As DataGridViewRow = DataGridView1.Rows(i)
                        If check = True Then

                            TextBox1.Text += " *** " + DataGridView1.Rows(i).Cells(1).Value + "[ " + DataGridView1.Rows(i).Cells(4).Value + " ]"
                            TextBox12.Text = Convert.ToInt32(TextBox12.Text) + (Convert.ToInt32(DataGridView1.Rows(i).Cells(2).Value) * Convert.ToInt32(DataGridView1.Rows(i).Cells(4).Value))
                            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)
                        End If


                    Next
                End If
            End If
        Catch

        End Try
    End Sub

    Private Sub DataGridView2_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick
        Try
            If e.RowIndex >= 0 Then

                'Reference the GridView Row.
                Dim row As DataGridViewRow = DataGridView2.Rows(e.RowIndex)

                'Set the CheckBox selection.
                row.Cells("Check1").Value = Convert.ToBoolean(row.Cells("Check1").EditedFormattedValue)

                'If CheckBox is checked, display Message Box.
                If Convert.ToBoolean(row.Cells("Check1").Value) Then
                    'MessageBox.Show(("Selected ID: " & row.Cells(1).Value))
                    Try
                        If Convert.ToInt32(row.Cells("COUNT1").Value) > 1 Then

                        Else
                            row.Cells("COUNT1").Value = "1"
                        End If
                    Catch

                    End Try


                    TextBox2.Text = ""
                    TextBox11.Text = "0"
                    TextBox14.Text = "0"
                    For i As Integer = 0 To DataGridView2.Rows.Count() - 1 Step +1

                        ' rowAlreadyExist => if the row already exist on dataGridView2
                        Dim rowAlreadyExist As Boolean = False
                        Dim check As Boolean = DataGridView2.Rows(i).Cells("Check1").Value

                        '  Dim row As DataGridViewRow = DataGridView2.Rows(i)
                        If check = True Then

                            TextBox2.Text += " *** " + DataGridView2.Rows(i).Cells(1).Value + "[ " + DataGridView2.Rows(i).Cells(4).Value + " ]"
                            TextBox11.Text = Convert.ToInt32(TextBox11.Text) + (Convert.ToInt32(DataGridView2.Rows(i).Cells(2).Value) * Convert.ToInt32(DataGridView2.Rows(i).Cells(4).Value))
                            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)
                        End If


                    Next
                Else
                    row.Cells("COUNT1").Value = ""
                    TextBox2.Text = ""
                    TextBox11.Text = "0"
                    TextBox14.Text = "0"
                    For i As Integer = 0 To DataGridView2.Rows.Count() - 1 Step +1

                        ' rowAlreadyExist => if the row already exist on dataGridView2
                        Dim rowAlreadyExist As Boolean = False
                        Dim check As Boolean = DataGridView2.Rows(i).Cells("Check1").Value
                        '  Dim row As DataGridViewRow = DataGridView2.Rows(i)
                        If check = True Then

                            TextBox2.Text += " *** " + DataGridView2.Rows(i).Cells(1).Value + "[ " + DataGridView2.Rows(i).Cells(4).Value + " ]"
                            TextBox11.Text = Convert.ToInt32(TextBox11.Text) + (Convert.ToInt32(DataGridView2.Rows(i).Cells(2).Value) * Convert.ToInt32(DataGridView2.Rows(i).Cells(4).Value))
                            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)
                        End If


                    Next
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DataGridView2_CellEndEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView2.CellEndEdit
        Try
            If e.RowIndex >= 0 Then

                'Reference the GridView Row.
                Dim row As DataGridViewRow = DataGridView2.Rows(e.RowIndex)

                'Set the CheckBox selection.
                row.Cells("Check1").Value = Convert.ToBoolean(row.Cells("Check1").EditedFormattedValue)

                'If CheckBox is checked, display Message Box.
                If Convert.ToBoolean(row.Cells("Check1").Value) Then
                    'MessageBox.Show(("Selected ID: " & row.Cells(1).Value))
                    Try
                        If Convert.ToInt32(row.Cells("COUNT1").Value) > 1 Then

                        Else
                            row.Cells("COUNT1").Value = "1"
                        End If
                    Catch

                    End Try


                    TextBox2.Text = ""
                    TextBox11.Text = "0"
                    TextBox14.Text = "0"
                    For i As Integer = 0 To DataGridView2.Rows.Count() - 1 Step +1

                        ' rowAlreadyExist => if the row already exist on dataGridView2
                        Dim rowAlreadyExist As Boolean = False
                        Dim check As Boolean = DataGridView2.Rows(i).Cells("Check1").Value

                        '  Dim row As DataGridViewRow = DataGridView2.Rows(i)
                        If check = True Then

                            TextBox2.Text += " *** " + DataGridView2.Rows(i).Cells(1).Value + "[ " + DataGridView2.Rows(i).Cells(4).Value + " ]"
                            TextBox11.Text = Convert.ToInt32(TextBox11.Text) + (Convert.ToInt32(DataGridView2.Rows(i).Cells(2).Value) * Convert.ToInt32(DataGridView2.Rows(i).Cells(4).Value))
                            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)
                        End If


                    Next
                Else
                    row.Cells("COUNT1").Value = ""
                    TextBox2.Text = ""
                    TextBox11.Text = "0"
                    TextBox14.Text = "0"
                    For i As Integer = 0 To DataGridView2.Rows.Count() - 1 Step +1

                        ' rowAlreadyExist => if the row already exist on dataGridView2
                        Dim rowAlreadyExist As Boolean = False
                        Dim check As Boolean = DataGridView2.Rows(i).Cells("Check1").Value
                        '  Dim row As DataGridViewRow = DataGridView2.Rows(i)
                        If check = True Then

                            TextBox2.Text += " *** " + DataGridView2.Rows(i).Cells(1).Value + "[ " + DataGridView2.Rows(i).Cells(4).Value + " ]"
                            TextBox11.Text = Convert.ToInt32(TextBox11.Text) + (Convert.ToInt32(DataGridView2.Rows(i).Cells(2).Value) * Convert.ToInt32(DataGridView2.Rows(i).Cells(4).Value))
                            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)
                        End If


                    Next
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DataGridView3_CellEndEdit(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView3.CellEndEdit
        Try
            If e.RowIndex >= 0 Then

                'Reference the GridView Row.
                Dim row As DataGridViewRow = DataGridView3.Rows(e.RowIndex)

                'Set the CheckBox selection.
                row.Cells("Check2").Value = Convert.ToBoolean(row.Cells("Check2").EditedFormattedValue)

                'If CheckBox is checked, display Message Box.
                If Convert.ToBoolean(row.Cells("Check2").Value) Then
                    'MessageBox.Show(("Selected ID: " & row.Cells(1).Value))
                    Try
                        If Convert.ToInt32(row.Cells("COUNT2").Value) > 1 Then

                        Else
                            row.Cells("COUNT2").Value = "1"
                        End If
                    Catch

                    End Try


                    TextBox3.Text = ""
                    TextBox4.Text = "0"
                    TextBox14.Text = "0"
                    For i As Integer = 0 To DataGridView3.Rows.Count() - 1 Step +1

                        ' rowAlreadyExist => if the row already exist on DataGridView3
                        Dim rowAlreadyExist As Boolean = False
                        Dim check As Boolean = DataGridView3.Rows(i).Cells("Check2").Value

                        '  Dim row As DataGridViewRow = DataGridView3.Rows(i)
                        If check = True Then

                            TextBox3.Text += " *** " + DataGridView3.Rows(i).Cells(1).Value + "[ " + DataGridView3.Rows(i).Cells(4).Value + " ]"
                            TextBox4.Text = Convert.ToInt32(TextBox4.Text) + (Convert.ToInt32(DataGridView3.Rows(i).Cells(2).Value) * Convert.ToInt32(DataGridView3.Rows(i).Cells(4).Value))
                            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)
                        End If


                    Next
                Else
                    row.Cells("COUNT2").Value = ""
                    TextBox3.Text = ""
                    TextBox4.Text = "0"
                    TextBox14.Text = "0"
                    For i As Integer = 0 To DataGridView3.Rows.Count() - 1 Step +1

                        ' rowAlreadyExist => if the row already exist on DataGridView3
                        Dim rowAlreadyExist As Boolean = False
                        Dim check As Boolean = DataGridView3.Rows(i).Cells("Check2").Value
                        '  Dim row As DataGridViewRow = DataGridView3.Rows(i)
                        If check = True Then

                            TextBox3.Text += " *** " + DataGridView3.Rows(i).Cells(1).Value + "[ " + DataGridView3.Rows(i).Cells(4).Value + " ]"
                            TextBox4.Text = Convert.ToInt32(TextBox4.Text) + (Convert.ToInt32(DataGridView3.Rows(i).Cells(2).Value) * Convert.ToInt32(DataGridView3.Rows(i).Cells(4).Value))
                            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)
                        End If


                    Next
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DataGridView3_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView3.CellContentClick
        Try
            If e.RowIndex >= 0 Then

                'Reference the GridView Row.
                Dim row As DataGridViewRow = DataGridView3.Rows(e.RowIndex)

                'Set the CheckBox selection.
                row.Cells("Check2").Value = Convert.ToBoolean(row.Cells("Check2").EditedFormattedValue)

                'If CheckBox is checked, display Message Box.
                If Convert.ToBoolean(row.Cells("Check2").Value) Then
                    'MessageBox.Show(("Selected ID: " & row.Cells(1).Value))
                    Try
                        If Convert.ToInt32(row.Cells("COUNT2").Value) > 1 Then

                        Else
                            row.Cells("COUNT2").Value = "1"
                        End If
                    Catch

                    End Try


                    TextBox3.Text = ""
                    TextBox4.Text = "0"
                    TextBox14.Text = "0"
                    For i As Integer = 0 To DataGridView3.Rows.Count() - 1 Step +1

                        ' rowAlreadyExist => if the row already exist on DataGridView3
                        Dim rowAlreadyExist As Boolean = False
                        Dim check As Boolean = DataGridView3.Rows(i).Cells("Check2").Value

                        '  Dim row As DataGridViewRow = DataGridView3.Rows(i)
                        If check = True Then

                            TextBox3.Text += " *** " + DataGridView3.Rows(i).Cells(1).Value + "[ " + DataGridView3.Rows(i).Cells(4).Value + " ]"
                            TextBox4.Text = Convert.ToInt32(TextBox4.Text) + (Convert.ToInt32(DataGridView3.Rows(i).Cells(2).Value) * Convert.ToInt32(DataGridView3.Rows(i).Cells(4).Value))
                            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)
                        End If


                    Next
                Else
                    row.Cells("COUNT2").Value = ""
                    TextBox3.Text = ""
                    TextBox4.Text = "0"
                    TextBox14.Text = "0"
                    For i As Integer = 0 To DataGridView3.Rows.Count() - 1 Step +1

                        ' rowAlreadyExist => if the row already exist on DataGridView3
                        Dim rowAlreadyExist As Boolean = False
                        Dim check As Boolean = DataGridView3.Rows(i).Cells("Check2").Value
                        '  Dim row As DataGridViewRow = DataGridView3.Rows(i)
                        If check = True Then

                            TextBox3.Text += " *** " + DataGridView3.Rows(i).Cells(1).Value + "[ " + DataGridView3.Rows(i).Cells(4).Value + " ]"
                            TextBox4.Text = Convert.ToInt32(TextBox4.Text) + (Convert.ToInt32(DataGridView3.Rows(i).Cells(2).Value) * Convert.ToInt32(DataGridView3.Rows(i).Cells(4).Value))
                            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)

                        End If


                    Next
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub


    Private Sub TextBox14_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox14.TextChanged

    End Sub

    Private Sub TextBox13_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TextBox13.TextChanged

        Try
            If Convert.ToInt32(TextBox13.Text) > 100 Then
                TextBox13.Text = "100"
            End If
            If Convert.ToInt32(TextBox13.Text) < 0 Then
                TextBox13.Text = "0"
            End If
            TextBox14.Text = Convert.ToInt32(TextBox11.Text) + Convert.ToInt32(TextBox12.Text) + Convert.ToInt32(TextBox4.Text)

            TextBox14.Text = Convert.ToString(Convert.ToInt32(TextBox14.Text) - ((Convert.ToInt32(TextBox13.Text) * Convert.ToInt32(TextBox14.Text) / 100)))
        Catch

        End Try

    End Sub

    Private Sub Receipt_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Receipt.Click
        conn.Open()

        Dim command1 As New SqlCeCommand("INSERT INTO [Bills]([B_Items_C],[B_Price_C],[B_Items_S],[B_Price_S],[B_Price_G],[B_Items_G],[B_Date],[B_Total]) VALUES ('" + TextBox2.Text + "','" + TextBox11.Text + "','" + TextBox1.Text + "','" + TextBox12.Text + "','" + TextBox4.Text + "','" + TextBox3.Text + "',@data,'" + TextBox14.Text + "')", conn)
        command1.Parameters.Add("@data", DateTime.Now)

        command1.ExecuteNonQuery()

        conn.Close()
    End Sub

    Private Sub Button3_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click

        Me.Item_GraphicsTableAdapter.Fill(Me.Caffee_DBDataSet6.Item_Graphics)
        'TODO: This line of code loads data into the 'Caffee_DBDataSet3.Item_Drow' table. You can move, or remove it, as needed.
        Me.Item_DrowTableAdapter.Fill(Me.Caffee_DBDataSet3.Item_Drow)
        'TODO: This line of code loads data into the 'Caffee_DBDataSet2.Item_Coffee' table. You can move, or remove it, as needed.
        Me.Item_CoffeeTableAdapter.Fill(Me.Caffee_DBDataSet2.Item_Coffee)
        'TODO: This line of code loads data into the 'Caffee_DBDataSet1.Item_Sweet' table. You can move, or remove it, as needed.
        Me.Item_SweetTableAdapter.Fill(Me.Caffee_DBDataSet1.Item_Sweet)

        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = "0"
        TextBox14.Text = "0"
        TextBox13.Text = "0"
        TextBox11.Text = "0"
        TextBox12.Text = "0"
    End Sub

    Private Sub TabPage6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TabPage6.Click

    End Sub
End Class