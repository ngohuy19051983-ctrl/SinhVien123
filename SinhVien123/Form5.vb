Imports System.Data.SqlClient

Public Class Form5
    ' Kết nối SQL Server (bạn thay tên server/database nếu cần)
    Dim connStr As String = "Server=LAPTOP-CEL7VAFN\SQLEXPRESS;Database=QLSinhVien;Trusted_Connection=True;"
    Dim dtSinhVien As New DataTable()

    ' Khi form được mở
    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadTatCaSinhVien()
    End Sub

    ' Load toàn bộ sinh viên từ SQL vào DataGridView
    Private Sub LoadTatCaSinhVien()
        Try
            Using conn As New SqlConnection(connStr)
                conn.Open()
                Dim query As String = "SELECT MaSV, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, MaLop FROM SinhVien"
                Dim adapter As New SqlDataAdapter(query, conn)
                dtSinhVien.Clear()
                adapter.Fill(dtSinhVien)
                dgvSinhVien.DataSource = dtSinhVien
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    ' Nút Tìm kiếm
    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        Dim tuKhoa As String = txtTuKhoa.Text.Trim().ToLower()

        Dim ketQua = dtSinhVien.AsEnumerable().
            Where(Function(row) row.Field(Of String)("HoTen").ToLower().Contains(tuKhoa) _
                              Or row.Field(Of String)("MaSV").ToLower().Contains(tuKhoa))

        If ketQua.Any() Then
            dgvSinhVien.DataSource = ketQua.CopyToDataTable()
        Else
            MessageBox.Show("Không tìm thấy sinh viên nào.")
            dgvSinhVien.DataSource = Nothing
        End If
    End Sub

    ' Nút Làm mới
    Private Sub btnLamMoi_Click(sender As Object, e As EventArgs) Handles btnLamMoi.Click
        txtTuKhoa.Text = ""
        dgvSinhVien.DataSource = dtSinhVien
    End Sub

    ' Nút Thoát
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub
End Class
