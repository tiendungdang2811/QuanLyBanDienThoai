Imports System.Data.SqlClient

Public Class QLBH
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
                da = New SqlDataAdapter("SELECT * FROM BaoHanh", conn)
                dt = New DataTable()
                da.Fill(dt)
                dgvBaoHanh.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi tải dữ liệu: " & ex.Message)
        End Try
    End Sub

    Private Sub QLBH_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Using conn As New SqlConnection("Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True")
                conn.Open()
                Dim sql As String = "INSERT INTO BaoHanh (MaBH, MaSP, MaHD, NgayBH, HanBH) VALUES (@MaBH, @MaSP, @MaHD, @NgayBH, @HanBH)"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaBH", txtMaBH.Text)
                    cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text)
                    cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
                    cmd.Parameters.AddWithValue("@NgayBH", dtpNgayBH.Value)
                    cmd.Parameters.AddWithValue("@HanBH", txtHanBH.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadData()
            MessageBox.Show("Thêm bảo hành thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            Using conn As New SqlConnection("Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True")
                conn.Open()
                Dim sql As String = "UPDATE BaoHanh SET MaSP=@MaSP, MaHD=@MaHD, NgayBH=@NgayBH, HanBH=@HanBH WHERE MaBH=@MaBH"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaBH", txtMaBH.Text)
                    cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text)
                    cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
                    cmd.Parameters.AddWithValue("@NgayBH", dtpNgayBH.Value)
                    cmd.Parameters.AddWithValue("@HanBH", txtHanBH.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadData()
            MessageBox.Show("Sửa bảo hành thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            Using conn As New SqlConnection("Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True")
                conn.Open()
                Dim sql As String = "DELETE FROM BaoHanh WHERE MaBH=@MaBH"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@MaBH", txtMaBH.Text)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LoadData()
            MessageBox.Show("Xóa bảo hành thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        End Try
    End Sub

    Private Sub dgvBaoHanh_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvBaoHanh.CellClick
        Try
            Dim i As Integer = dgvBaoHanh.CurrentRow.Index
            txtMaBH.Text = dgvBaoHanh.Item(0, i).Value.ToString()
            txtMaSP.Text = If(dgvBaoHanh.Item(1, i).Value IsNot Nothing, dgvBaoHanh.Item(1, i).Value.ToString(), "")
            txtMaHD.Text = If(dgvBaoHanh.Item(2, i).Value IsNot Nothing, dgvBaoHanh.Item(2, i).Value.ToString(), "")
            If dgvBaoHanh.Item(3, i).Value IsNot Nothing AndAlso Not String.IsNullOrEmpty(dgvBaoHanh.Item(3, i).Value.ToString()) Then
                If DateTime.TryParse(dgvBaoHanh.Item(3, i).Value.ToString(), dtpNgayBH.Value) Then
                    dtpNgayBH.Value = Date.Parse(dgvBaoHanh.Item(3, i).Value.ToString())
                Else
                    MessageBox.Show("Giá trị ngày bảo hành tại hàng " & i & " không hợp lệ, đặt mặc định là ngày hiện tại.")
                    dtpNgayBH.Value = DateTime.Now
                End If
            Else
                dtpNgayBH.Value = DateTime.Now
            End If
            txtHanBH.Text = If(dgvBaoHanh.Item(4, i).Value IsNot Nothing, dgvBaoHanh.Item(4, i).Value.ToString(), "")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi chọn hàng: " & ex.Message)
        End Try
    End Sub
End Class