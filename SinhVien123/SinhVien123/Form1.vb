Imports System.Data.SqlClient

Public Class Form1
    Dim conn As SqlConnection
    Dim cmd As SqlCommand
    Dim sql As String

    Private Sub FormDangNhap_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conn = New SqlConnection("Data Source=LAPTOP-CEL7VAFN\SQLEXPRESS;Initial Catalog=QLSinhVien;Integrated Security=True")
    End Sub

    Private Sub btnDangNhap_Click(sender As Object, e As EventArgs) Handles btnDangNhap.Click
        If txtUser.Text = "admin" And txtPass.Text = "123" Then
            Me.Hide()
            Form2.Show()
        Else
            MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Thông báo")
        End If
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Application.Exit()
    End Sub
End Class
