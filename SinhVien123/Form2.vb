Public Class Form2
    Private Sub LoadChildForm(childForm As Form)
        Panel3.Controls.Clear()
        childForm.TopLevel = False
        childForm.FormBorderStyle = FormBorderStyle.None
        childForm.Dock = DockStyle.Fill
        Panel3.Controls.Add(childForm)
        childForm.Show()
    End Sub


    Private Sub btnQuanLySinhVien_Click(sender As Object, e As EventArgs) Handles btnQuanLySinhVien.Click
        LoadChildForm(New Form3)
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Application.Exit()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        LoadChildForm(New Form4)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        LoadChildForm(New Form5)
    End Sub
End Class