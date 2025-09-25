
Imports System.Data.SqlClient
Public Class QLSP
    Private conn As SqlConnection
    Private cmd As SqlCommand
    Private da As SqlDataAdapter
    Private dt As DataTable
    Private ReadOnly strConn As String = "Data Source=DESKTOP-TPDE7GN;Initial Catalog=QLDienThoai;Integrated Security=True"

    Private Sub KetNoi()
        If conn Is Nothing Then
            conn = New SqlConnection(strConn)
        End If
        If conn.State <> ConnectionState.Open Then
            conn.Open()
        End If
    End Sub

    Private Sub DongKetNoi()
        If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then
            conn.Close()
        End If
    End Sub

    Private Sub LoadData()
        Try
            KetNoi()
            da = New SqlDataAdapter("SELECT * FROM SanPham", conn)
            dt = New DataTable()
            da.Fill(dt)
            dgvSanPham.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Lỗi tải dữ liệu: " & ex.Message)
        Finally
            DongKetNoi()
        End Try
    End Sub

    Private Sub QLSP_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            KetNoi()
            Dim sql As String = "INSERT INTO SanPham (MaSP, TenSP, Hang, Gia, SoLuong) VALUES (@MaSP, @TenSP, @Hang, @Gia, @SoLuong)"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text)
                cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text)
                cmd.Parameters.AddWithValue("@Hang", txtHang.Text)
                Dim giaValue As Decimal
                If Decimal.TryParse(txtGia.Text, giaValue) Then
                    cmd.Parameters.AddWithValue("@Gia", giaValue)
                Else
                    MessageBox.Show("Giá không hợp lệ. Vui lòng nhập số hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
                Dim soLuongValue As Integer
                If Integer.TryParse(txtSoLuong.Text, soLuongValue) Then
                    cmd.Parameters.AddWithValue("@SoLuong", soLuongValue)
                Else
                    MessageBox.Show("Số lượng không hợp lệ. Vui lòng nhập số nguyên.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
                cmd.ExecuteNonQuery()
            End Using
            LoadData()
            MessageBox.Show("Thêm sản phẩm thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            DongKetNoi()
        End Try
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            KetNoi()
            Dim sql As String = "UPDATE SanPham SET TenSP=@TenSP, Hang=@Hang, Gia=@Gia, SoLuong=@SoLuong WHERE MaSP=@MaSP"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text)
                cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text)
                cmd.Parameters.AddWithValue("@Hang", txtHang.Text)
                Dim giaValue As Decimal
                If Decimal.TryParse(txtGia.Text, giaValue) Then
                    cmd.Parameters.AddWithValue("@Gia", giaValue)
                Else
                    MessageBox.Show("Giá không hợp lệ. Vui lòng nhập số hợp lệ.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
                Dim soLuongValue As Integer
                If Integer.TryParse(txtSoLuong.Text, soLuongValue) Then
                    cmd.Parameters.AddWithValue("@SoLuong", soLuongValue)
                Else
                    MessageBox.Show("Số lượng không hợp lệ. Vui lòng nhập số nguyên.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
                cmd.ExecuteNonQuery()
            End Using
            LoadData()
            MessageBox.Show("Sửa sản phẩm thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            DongKetNoi()
        End Try
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Try
            KetNoi()
            Dim sql As String = "DELETE FROM SanPham WHERE MaSP=@MaSP"
            Using cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text)
                cmd.ExecuteNonQuery()
            End Using
            LoadData()
            MessageBox.Show("Xóa sản phẩm thành công!")
        Catch ex As Exception
            MessageBox.Show("Lỗi: " & ex.Message)
        Finally
            DongKetNoi()
        End Try
    End Sub

    Private Sub dgvSanPham_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvSanPham.CellClick
        Try
            Dim i As Integer = dgvSanPham.CurrentRow.Index
            txtMaSP.Text = If(dgvSanPham.Item(0, i).Value IsNot Nothing, dgvSanPham.Item(0, i).Value.ToString(), "")
            txtTenSP.Text = If(dgvSanPham.Item(1, i).Value IsNot Nothing, dgvSanPham.Item(1, i).Value.ToString(), "")
            txtHang.Text = If(dgvSanPham.Item(2, i).Value IsNot Nothing, dgvSanPham.Item(2, i).Value.ToString(), "")
            txtGia.Text = If(dgvSanPham.Item(3, i).Value IsNot Nothing, dgvSanPham.Item(3, i).Value.ToString(), "")
            txtSoLuong.Text = If(dgvSanPham.Item(4, i).Value IsNot Nothing, dgvSanPham.Item(4, i).Value.ToString(), "")
        Catch ex As Exception
            MessageBox.Show("Lỗi khi chọn hàng: " & ex.Message)
        End Try
    End Sub
End Class