Imports System.Data.SqlServerCe
Public Class login

    Dim conn As SqlCeConnection = Nothing
    Private Sub login_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        conn = New SqlCeConnection("Data Source =D:\Head_Coffee; Password =''")

        casher_RadioButton2.Checked = False
        manager_RadioButton1.Checked = True

        PASS_TextBox2.PasswordChar = "*"
        'شرط اذا كانت القيم تطابق اللي بالداتابيس؟ وتنعرض ليبل اذا كان فيه خطا
        'اذا صحيحه راح يشتغل البوتون ويتم الانتقال اذا لا راح يبقى طافي
    End Sub

    Private Sub casher_RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles casher_RadioButton2.CheckedChanged
        C_login_Button2.Visible = True
        M_login_Button1.Visible = False

        ID_TextBox1.Clear()
        PASS_TextBox2.Clear()

    End Sub

    Private Sub manager_RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles manager_RadioButton1.CheckedChanged

        M_login_Button1.Visible = True
        C_login_Button2.Visible = False
    End Sub
    Private Sub M_login_Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles M_login_Button1.Click
        conn.Open()
        Dim command As New SqlCeCommand("SELECT * FROM [Manger] where [M-Number] ='" + ID_TextBox1.Text + "'And [M-Pass] ='" + PASS_TextBox2.Text + "'  ", conn)
        Dim reader As SqlCeDataReader = command.ExecuteReader()
        Dim A As Boolean = True
        While reader.Read
            A = False
            Me.Hide()
            manager_main_interface.Show()


        End While
        If A = True Then
            Label1.Text = "Please enter your information before login"
        End If
        conn.Close()

       
    End Sub

    Private Sub C_login_Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles C_login_Button2.Click
        conn.Open()
        Dim command As New SqlCeCommand("SELECT * FROM [Casher] where [C-Number] ='" + ID_TextBox1.Text + "'And [C-Pass] ='" + PASS_TextBox2.Text + "'  ", conn)
        Dim reader As SqlCeDataReader = command.ExecuteReader()

        Dim A As Boolean = True
        While reader.Read
            A = False
            Me.Hide()
            menu_casher_interface.Show()


        End While
        If A = True Then
            Label1.Text = "Please enter your information before login"
        End If
        
        conn.Close()


    End Sub

    Private Sub MID_TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ID_TextBox1.TextChanged
        'id = TextBox1.Text
        'القيم اللي تدخل اخزنها في فاريبل عشان اطابقها في البوتون
    End Sub

    Private Sub MPASS_TextBox2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PASS_TextBox2.TextChanged
        ' password = TextBox3.Text
    End Sub
End Class