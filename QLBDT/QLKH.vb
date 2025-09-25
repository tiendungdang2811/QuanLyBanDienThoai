Imports System.Data.SqlClient

Public Class QLKH
    Dim conn As SqlConnection
    Dim cmd As SqlCommand
    Dim da As SqlDataAdapter
    Dim dt As DataTable

    Private Sub KetNoi()
        Dim strConn As String = "Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True"
        conn = New SqlConnection(strConn)
        conn.Open()
    End Sub

    Private Sub LoadData()
        Try
            Using conn As New SqlConnection("Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True")
                conn.Open()
                da = New SqlDataAdapter("SELECT * FROM KhachHang", conn)
                dt = New DataTable()
                da.Fill(dt)
                dgvKhachHang.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub QLKH_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Using conn As New SqlConnection("Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True")
                conn.Open()
                Dim sql As String = "INSERT INTO KhachHang (MaKH, TenKH, SDT) VALUES (@MaKH, @TenKH, @SDT)"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text)
                    cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text)
                    cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadData()
            MessageBox.Show("Thêm khách hàng thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            Using conn As New SqlConnection("Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True")
                conn.Open()
                Dim sql As String = "UPDATE KhachHang SET TenKH=@TenKH, SDT=@SDT WHERE MaKH=@MaKH"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text)
                    cmd.Parameters.AddWithValue("@TenKH", txtTenKH.Text)
                    cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadData()
            MessageBox.Show("Sửa khách hàng thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            Using conn As New SqlConnection("Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True")
                conn.Open()
                Dim sql As String = "DELETE FROM KhachHang WHERE MaKH=@MaKH"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadData()
            MessageBox.Show("Xóa khách hàng thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvKhachHang_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKhachHang.CellClick
        Try
            Dim i As Integer = dgvKhachHang.CurrentRow.Index
            txtMaKH.Text = dgvKhachHang.Item(0, i).Value.ToString()
            txtTenKH.Text = If(dgvKhachHang.Item(1, i).Value IsNot Nothing, dgvKhachHang.Item(1, i).Value.ToString(), "")
            txtSDT.Text = If(dgvKhachHang.Item(2, i).Value IsNot Nothing, dgvKhachHang.Item(2, i).Value.ToString(), "")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi chọn hàng: " & ex.Message)
        End Try
    End Sub
End Class