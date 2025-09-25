Imports System.Data.SqlClient
Public Class dangnhap
        Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
            Try
                Using conn As New SqlConnection("Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True")
                    conn.Open()
                    Dim query As String = "SELECT VaiTro FROM NguoiDung WHERE Username = @Username AND Password = @Password"
                    Using cmd As New SqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text)
                        cmd.Parameters.AddWithValue("@Password", txtPassword.Text)
                        Dim vaiTro As Object = cmd.ExecuteScalar()

                        If vaiTro IsNot Nothing Then
                            MessageBox.Show("Đăng nhập thành công! Vai trò: " & vaiTro.ToString())
                            Me.DialogResult = DialogResult.OK   ' ✅ báo cho Form1 biết là login thành công
                            Me.Close()
                        Else
                            MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Me.DialogResult = DialogResult.None
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Lỗi kết nối: " & ex.Message)
                Me.DialogResult = DialogResult.None
            End Try
        End Sub

        Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
            Me.DialogResult = DialogResult.Cancel  ' ❌ Thoát nếu nhấn Cancel
            Me.Close()
        End Sub
    End Class
