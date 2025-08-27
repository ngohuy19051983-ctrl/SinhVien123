Imports System.Data.SqlClient

Public Class Form4
    ' Chuỗi kết nối SQL Server – bạn có thể chỉnh sửa tên server nếu cần
    Dim conn As New SqlConnection("Data Source=LAPTOP-CEL7VAFN\SQLEXPRESS;Initial Catalog=QLSinhVien;Integrated Security=True")

    ' Load dữ liệu từ bảng Diem
    Private Sub LoadData()
        Dim cmd As New SqlCommand("SELECT * FROM Diem", conn)
        Dim adapter As New SqlDataAdapter(cmd)
        Dim table As New DataTable()
        adapter.Fill(table)
        DataGridView1.DataSource = table
    End Sub

    ' Khi form mở
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' Nút Thêm
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            conn.Open()
            Dim query As String = "INSERT INTO Diem (MaSV, MonHoc, Diem) VALUES (@masv, @monhoc, @diem)"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@masv", txtMaSV.Text)
            cmd.Parameters.AddWithValue("@monhoc", txtMaMon.Text)
            cmd.Parameters.AddWithValue("@diem", txtDiem.Text)
            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("Thêm thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    ' Nút Sửa
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            conn.Open()

            ' Kiểm tra tồn tại dòng cần sửa
            Dim checkQuery As String = "SELECT COUNT(*) FROM Diem WHERE MaSV = @masv AND MonHoc = @monhoc"
            Dim checkCmd As New SqlCommand(checkQuery, conn)
            checkCmd.Parameters.AddWithValue("@masv", txtMaSV.Text)
            checkCmd.Parameters.AddWithValue("@monhoc", txtMaMon.Text)

            Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

            Dim query As String
            If count > 0 Then
                ' Nếu có rồi → cập nhật điểm
                query = "UPDATE Diem SET Diem = @diem WHERE MaSV = @masv AND MonHoc = @monhoc"
            Else
                ' Nếu chưa có → thêm mới
                query = "INSERT INTO Diem (MaSV, MonHoc, Diem) VALUES (@masv, @monhoc, @diem)"
            End If

            ' Thực thi lệnh
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@masv", txtMaSV.Text)
            cmd.Parameters.AddWithValue("@monhoc", txtMaMon.Text)
            cmd.Parameters.AddWithValue("@diem", txtDiem.Text) ' Nhập tự do
            cmd.ExecuteNonQuery()

            conn.Close()
            MessageBox.Show("Đã cập nhật thành công!", "Thông báo")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub



    ' Nút Xóa
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            conn.Open()
            Dim query As String = "DELETE FROM Diem WHERE MaSV = @masv AND MonHoc = @monhoc"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@masv", txtMaSV.Text)
            cmd.Parameters.AddWithValue("@monhoc", txtMaMon.Text)
            cmd.ExecuteNonQuery()
            conn.Close()

            MessageBox.Show("Xóa thành công!")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
            conn.Close()
        End Try
    End Sub

    ' Nút Thoát
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub

    ' Click vào DataGridView để lấy dữ liệu ra TextBox
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Dim i As Integer = e.RowIndex
        If i >= 0 Then
            txtMaSV.Text = DataGridView1.Rows(i).Cells("MaSV").Value.ToString()
            txtMaMon.Text = DataGridView1.Rows(i).Cells("MonHoc").Value.ToString()
            txtDiem.Text = DataGridView1.Rows(i).Cells("Diem").Value.ToString()
        End If
    End Sub
End Class
