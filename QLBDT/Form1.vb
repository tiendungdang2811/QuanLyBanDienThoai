Public Class Form1
    Private Sub btnSanPham_Click(sender As Object, e As EventArgs) Handles btnSanPham.Click
        Dim f As New QLSP()
        f.ShowDialog()
    End Sub

    Private Sub btnKhachHang_Click(sender As Object, e As EventArgs) Handles btnKhachHang.Click
        Dim f As New QLKH()
        f.ShowDialog()
    End Sub

    Private Sub btnHoaDon_Click(sender As Object, e As EventArgs) Handles btnHoaDon.Click
        Dim f As New QLHĐ()
        f.ShowDialog()
    End Sub

    Private Sub btnBaoHanh_Click(sender As Object, e As EventArgs) Handles btnBaoHanh.Click
        Dim f As New QLBH()
        f.ShowDialog()
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim f As New dangnhap()               'tao form dang nhap
        If f.ShowDialog() <> DialogResult.OK Then
            Me.Close()                        ' Nếu không đăng nhập được thì thoát chương trình
        End If
    End Sub

    ' Nút Thoát
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Dim result As DialogResult = MessageBox.Show(
        "Bạn có chắc chắn muốn thoát chương trình không?",
        "Xác nhận thoát",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If result = DialogResult.Yes Then
            Application.Exit()   ' Thoát toàn bộ chương trình
        End If
    End Sub

    ' Hỏi khi nhấn nút X 
    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Dim result As DialogResult = MessageBox.Show(
        "Bạn có chắc chắn muốn thoát chương trình không?",
        "Xác nhận thoát",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    )

        If result = DialogResult.No Then
            e.Cancel = True   ' Hủy thao tác đóng form
        End If
    End Sub
End Class
