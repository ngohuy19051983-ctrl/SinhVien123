Imports System.Data.SqlClient

Public Class Form3
    Dim conn As SqlConnection
    Dim da As SqlDataAdapter
    Dim dt As DataTable

    Private Sub FormMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conn = New SqlConnection("Data Source=LAPTOP-CEL7VAFN\SQLEXPRESS;Initial Catalog=QLSinhVien;Integrated Security=True")
        LoadSinhVien()
    End Sub

    Sub LoadSinhVien()
        da = New SqlDataAdapter("SELECT * FROM SinhVien", conn)
        dt = New DataTable()
        da.Fill(dt)
        dgvSinhVien.DataSource = dt
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            conn.Open()
            Dim sql As String = "INSERT INTO SinhVien VALUES (@MaSV, @HoTen, @NgaySinh, @GioiTinh, @DiaChi, @SDT, @MaLop)"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
            cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
            cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value)
            cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text)
            cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
            cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
            cmd.Parameters.AddWithValue("@MaLop", txtMaLop.Text)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Thêm thành công!")
            LoadSinhVien()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            conn.Open()
            Dim sql As String = "UPDATE SinhVien SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh, DiaChi=@DiaChi, SDT=@SDT, MaLop=@MaLop WHERE MaSV=@MaSV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
            cmd.Parameters.AddWithValue("@HoTen", txtHoTen.Text)
            cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value)
            cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text)
            cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
            cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
            cmd.Parameters.AddWithValue("@MaLop", txtMaLop.Text)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Sửa thành công!")
            LoadSinhVien()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            conn.Open()
            Dim sql As String = "DELETE FROM SinhVien WHERE MaSV=@MaSV"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaSV", txtMaSV.Text)
            cmd.ExecuteNonQuery()
            MessageBox.Show("Xóa thành công!")
            LoadSinhVien()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub
End Class
