Imports System.Data.SqlClient

Public Class QLHĐ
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
                da = New SqlDataAdapter("SELECT * FROM HoaDon", conn)
                dt = New DataTable()
                da.Fill(dt)
                dgvHoaDon.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub QLHĐ_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Using conn As New SqlConnection("Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True")
                conn.Open()
                Dim sql As String = "INSERT INTO HoaDon (MaHD, MaKH, NgayLap, TongTien) VALUES (@MaHD, @MaKH, @NgayLap, @TongTien)"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text)
                    cmd.Parameters.AddWithValue("@NgayLap", dtpNgayLap.Value)
                    Dim tongTienValue As Decimal
                    If Decimal.TryParse(txtTongTien.Text, tongTienValue) Then
                        cmd.Parameters.AddWithValue("@TongTien", tongTienValue)
                    Else
                        MessageBox.Show("Tổng tiền không hợp lệ. Vui lòng nhập số hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadData()
            MessageBox.Show("Thêm hóa đơn thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            Using conn As New SqlConnection("Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True")
                conn.Open()
                Dim sql As String = "UPDATE HoaDon SET MaKH=@MaKH, NgayLap=@NgayLap, TongTien=@TongTien WHERE MaHD=@MaHD"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text)
                    cmd.Parameters.AddWithValue("@NgayLap", dtpNgayLap.Value)
                    Dim tongTienValue As Decimal
                    If Decimal.TryParse(txtTongTien.Text, tongTienValue) Then
                        cmd.Parameters.AddWithValue("@TongTien", tongTienValue)
                    Else
                        MessageBox.Show("Tổng tiền không hợp lệ. Vui lòng nhập số hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Exit Sub
                    End If
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadData()
            MessageBox.Show("Sửa hóa đơn thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            Using conn As New SqlConnection("Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True")
                Dim sql As String = "DELETE FROM HoaDon WHERE MaHD=@MaHD"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadData()
            MessageBox.Show("Xóa hóa đơn thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvHoaDon_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHoaDon.CellClick
        Try
            Dim i As Integer = dgvHoaDon.CurrentRow.Index
            txtMaHD.Text = dgvHoaDon.Item(0, i).Value.ToString()
            txtMaKH.Text = If(dgvHoaDon.Item(1, i).Value IsNot Nothing, dgvHoaDon.Item(1, i).Value.ToString(), "")
            If dgvHoaDon.Item(2, i).Value IsNot Nothing AndAlso Not String.IsNullOrEmpty(dgvHoaDon.Item(2, i).Value.ToString()) Then
                If DateTime.TryParse(dgvHoaDon.Item(2, i).Value.ToString(), dtpNgayLap.Value) Then
                    dtpNgayLap.Value = Date.Parse(dgvHoaDon.Item(2, i).Value.ToString())
                Else
                    MessageBox.Show("Giá trị ngày lập tại hàng " & i & " không hợp lệ, đặt mặc định là ngày hiện tại.")
                    dtpNgayLap.Value = DateTime.Now
                End If
            Else
                dtpNgayLap.Value = DateTime.Now
            End If
            txtTongTien.Text = If(dgvHoaDon.Item(3, i).Value IsNot Nothing, dgvHoaDon.Item(3, i).Value.ToString(), "")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi chọn hàng: " & ex.Message)
        End Try
    End Sub
End Class
