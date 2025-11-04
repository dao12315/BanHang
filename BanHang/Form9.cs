using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;
using Excel = Microsoft.Office.Interop.Excel;

namespace BanHang
{
    public partial class Form9 : Form
    {
        string strConnection = "Data Source=QUANG\\SQLEXPRESS;Initial Catalog=demoo;Integrated Security=True";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;

        private Form1 frmGoc;

        // Constructor có tham số
        public Form9(Form1 frm)
        {
            InitializeComponent();
            frmGoc = frm;
        }
        public Form9()
        {
            InitializeComponent();
            LoadMaSP(); // Gọi hàm để tải mã sản phẩm vào ComboBox
            LoadMaKH();
            // Gọi hàm để tải mã khách hàng vào ComboBox
            cboMaSP.SelectedIndexChanged += cboMaSP_SelectedIndexChanged;
            txtSL.TextChanged += txtSL_TextChanged;


        }
        private void cboMaSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maSP = cboMaSP.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maSP) || maSP == "---Chọn mã sản phẩm---")
            {
                txtDG.Text = "";
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnection))
                {
                    conn.Open();
                    string sql = "SELECT DonGia FROM SanPham WHERE MaSP = @MaSP";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaSP", maSP);
                        object result = cmd.ExecuteScalar();
                        txtDG.Text = result != null ? result.ToString() : "";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy đơn giá: " + ex.Message);
            }
        }
        private void txtSL_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtSL.Text, out int soLuongValue) &&
                decimal.TryParse(txtDG.Text.Replace(".", "").Replace(",", ""), out decimal donGiaValue))
            {
                decimal tongtien = soLuongValue * donGiaValue;
                txtTT.Text = tongtien.ToString("N0");
            }
            else
            {
                txtTT.Text = "";
            }
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            LoadHoaDon(); // Gọi hàm để tải dữ liệu hóa đơn khi form được tải
            LoadMaKH(); // Gọi hàm để tải mã khách hàng vào ComboBox
            LoadMaSP();
        }
        void LoadMaSP()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                string sql = "SELECT MaSP FROM SanPham";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter daNV = new SqlDataAdapter(cmd);
                DataTable dtNV = new DataTable();
                daNV.Fill(dtNV);
                cmd.Dispose();

                DataRow row = dtNV.NewRow();
                row["MaSP"] = "---Chọn mã sản phẩm---"; // Thêm dòng đầu tiên với giá trị mặc định
                dtNV.Rows.InsertAt(row, 0); // Chèn dòng đầu tiên vào DataTable

                // Gán dữ liệu vào ComboBox
                cboMaSP.DataSource = dtNV;
                cboMaSP.DisplayMember = "MaSP";  // Cột hiển thị
                cboMaSP.ValueMember = "MaSP";    // Giá trị thực tế

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải mã nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        void LoadMaKH()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                string sql = "SELECT MaKH FROM KhachHang";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter daKH = new SqlDataAdapter(cmd);
                DataTable dtKH = new DataTable();
                daKH.Fill(dtKH);
                cmd.Dispose();

                DataRow row = dtKH.NewRow();
                row["MaKH"] = "---Chọn mã khách hàng---"; // Thêm dòng đầu tiên với giá trị mặc định
                dtKH.Rows.InsertAt(row, 0); // Chèn dòng đầu tiên vào DataTable
                // Gán dữ liệu vào ComboBox
                cboMaKH.DataSource = dtKH;
                cboMaKH.DisplayMember = "MaKH";   // Cột hiển thị
                cboMaKH.ValueMember = "MaKH";     // Giá trị lưu trữ

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải mã khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            string maKH = cboMaKH.SelectedValue?.ToString();
            string maSP = cboMaSP.SelectedValue?.ToString();
            string hinhThucTT = cboThanhToan.Text.Trim();
            string trangThai = cboTrangThai.Text.Trim();
            string ghiChu = txtGhiChu.Text.Trim();
            string NgayLapHD = dtpNgayLapHD.Value.ToString("yyyy-MM-dd");
            string Sl = txtSL.Text.Trim();
            string DG = txtDG.Text.Trim();
            

            if (string.IsNullOrEmpty(maHD) ||
                string.IsNullOrEmpty(maKH) ||
                string.IsNullOrEmpty(maSP) ||
                string.IsNullOrEmpty(hinhThucTT) ||
                string.IsNullOrEmpty(trangThai) ||
                string.IsNullOrEmpty(Sl) ||
                string.IsNullOrEmpty(DG))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(Sl, out int soLuongValue) || soLuongValue <= 10)
            {
                MessageBox.Show("Số lượng phải là số nguyên và lớn hơn 10.");
                return;
            }


            if (!decimal.TryParse(DG.Replace(".", "").Replace(",", ""), out decimal donGiaValue) || donGiaValue < 0)
            {
                MessageBox.Show("Đơn giá phải là số và không âm.");
                return;
            }

            decimal tongtien = soLuongValue * donGiaValue;
            txtTT.Text = tongtien.ToString("N0");

            try
            {
                using (SqlConnection conn = new SqlConnection(strConnection))
                {
                    conn.Open();

                    // ✅ Kiểm tra mã hóa đơn đã tồn tại chưa
                    string checkQuery = "SELECT COUNT(*) FROM HoaDon WHERE MaHD = @MaHD";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@MaHD", maHD);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("❌ Mã hóa đơn đã tồn tại. Vui lòng nhập mã khác !", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return; // ❌ Không thực hiện lệnh INSERT
                    }

                    // ✅ Mã hợp lệ, tiến hành thêm
                    string sql = "INSERT INTO HoaDon (MaHD, MaKH, MaSP, HinhThucTT, TrangThai, NgayLapHD, SoLuong, TongTien, GhiChu) " +
                                 "VALUES (@MaHD, @MaKH, @MaSP, @HinhThucTT, @TrangThai,@NgayLapHD, @SoLuong, @TongTien, @GhiChu)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaHD", maHD);
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    cmd.Parameters.AddWithValue("@MaSP", maSP);
                    cmd.Parameters.AddWithValue("@HinhThucTT", hinhThucTT);
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                    cmd.Parameters.AddWithValue("@NgayLapHD", dtpNgayLapHD.Value);
                    cmd.Parameters.AddWithValue("@SoLuong", soLuongValue);
                    cmd.Parameters.AddWithValue("@TongTien", tongtien);
                    cmd.Parameters.AddWithValue("@GhiChu", ghiChu);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("✅ Thêm hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadHoaDon();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvHD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem có hàng nào được chọn không
            if (e.RowIndex >= 0 && e.RowIndex < dgvHD.Rows.Count)
            {
                // Lấy dữ liệu từ hàng đã chọn
                DataGridViewRow row = dgvHD.Rows[e.RowIndex];
                txtMaHD.Text = row.Cells["MaHD"].Value.ToString();
                cboMaKH.SelectedValue = row.Cells["MaKH"].Value.ToString();
                cboMaSP.SelectedValue = row.Cells["MaSP"].Value.ToString();
                dtpNgayLapHD.Value = Convert.ToDateTime(row.Cells["NgayLapHD"].Value);
                cboThanhToan.Text = row.Cells["HinhThucTT"].Value.ToString();
                cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();
                txtSL.Text = row.Cells["SoLuong"].Value.ToString();
                txtTT.Text = Convert.ToDecimal(row.Cells["TongTien"].Value).ToString("N0");
                txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString(); // Hiển thị ghi chú nếu có
                txtMaHD.Enabled = false; // Không cho phép sửa mã hóa đơn
                cboMaKH.Enabled = false;
                cboMaSP.Enabled = false;
                txtDG.Enabled = false; // Không cho phép sửa đơn giá
                txtTT.Enabled = false; // Không cho phép sửa tổng tiền
            }
        }
        void LoadHoaDon()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "SELECT * FROM HoaDon";
                daTable = new SqlDataAdapter(sql, conn);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvHD.DataSource = dtTable; // Gán dữ liệu cho DataGridView
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dgvHD.Columns["TongTien"].DefaultCellStyle.Format = "N0";  // Để hiển thị gọn
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            // Xóa nội dung các trường nhập
            txtMaHD.Clear();
            cboMaSP.SelectedIndex = 0;
            cboMaKH.SelectedIndex = 0;
            cboThanhToan.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
            txtGhiChu.Clear();
            dtpNgayLapHD.Value = DateTime.Now;
            txtSL.Clear();
            txtTT.Clear();
            LoadHoaDon(); // Tải lại danh sách hóa đơn
            txtMaHD.Enabled = true; // Cho phép nhập lại mã hóa đơn mới
            cboMaKH.Enabled = true; // Cho phép chọn lại mã khách hàng
            cboMaSP.Enabled = true; // Cho phép chọn lại mã sản phẩm

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            string maKH = cboMaKH.SelectedValue?.ToString();
            string maSP = cboMaSP.SelectedValue?.ToString();
            string hinhThucTT = cboThanhToan.Text.Trim();
            string trangThai = cboTrangThai.Text.Trim();
            string ghiChu = txtGhiChu.Text.Trim(); // Lấy giá trị ghi chú từ TextBox
            string NgayLapHD = dtpNgayLapHD.Value.ToString("yyyy-MM-dd"); // Định dạng ngày tháng
            string Sl = txtSL.Text.Trim();
            string DG = txtDG.Text.Trim();
            if (string.IsNullOrEmpty(maHD) ||
                string.IsNullOrEmpty(maKH) ||
                string.IsNullOrEmpty(maSP) ||
                string.IsNullOrEmpty(hinhThucTT) ||
                string.IsNullOrEmpty(trangThai) ||
                string.IsNullOrEmpty(Sl) ||
                string.IsNullOrEmpty(DG)) // Kiểm tra các trường bắt buộc

            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(Sl, out int soLuongValue) || soLuongValue <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương.");
                return;
            }
            if (!decimal.TryParse(DG.Replace(".", "").Replace(",", ""), out decimal donGiaValue) || donGiaValue < 0)
            {
                MessageBox.Show("Đơn giá phải là số và không âm.");
                return;
            }
            decimal tongtien = soLuongValue * donGiaValue;
            txtTT.Text = tongtien.ToString("N0"); // Hiển thị tổng tiền với định dạng số nguyên

            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "UPDATE HoaDon SET MaKH = @MaKH, MaSP = @MaSP, HinhThucTT = @HinhThucTT, TrangThai = @TrangThai, NgayLapHD = @NgayLapHD, SoLuong = @SoLuong, TongTien = @TongTien, GhiChu = @GhiChu " +
                             "WHERE MaHD = @MaHD";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                cmd.Parameters.AddWithValue("@HinhThucTT", hinhThucTT);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.Parameters.AddWithValue("@NgayLapHD", dtpNgayLapHD.Value);
                cmd.Parameters.AddWithValue("@SoLuong", soLuongValue);
                cmd.Parameters.AddWithValue("@TongTien", tongtien);
                cmd.Parameters.AddWithValue("@GhiChu", ghiChu); // Thêm tham số ghi chú
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sửa chi tiết hóa đơn thành công.");
                LoadHoaDon();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            conn.Dispose();
        }


        private void btnTroVe_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide(); // Ẩn Form9 khi mở Form1
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra mã hóa đơn có được chọn không
            if (string.IsNullOrWhiteSpace(txtMaHD.Text))
            {
                MessageBox.Show("Vui lòng chọn mã hóa đơn cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Hỏi lại người dùng trước khi xóa
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                string sql = "DELETE FROM HoaDon WHERE MaHD = @MaHD";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text.Trim());

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Xóa hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadHoaDon(); // Tải lại danh sách sau khi xóa

                    // Xóa nội dung các trường nhập
                    txtMaHD.Clear();
                    cboMaSP.SelectedIndex = 0;
                    cboMaKH.SelectedIndex = 0;
                    cboThanhToan.SelectedIndex = 0;
                    cboTrangThai.SelectedIndex = 0;
                    txtGhiChu.Clear();
                    dtpNgayLapHD.Value = DateTime.Now;
                   
                    
                }
                else
                {
                    MessageBox.Show("Không tìm thấy hóa đơn để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                cmd.Dispose();
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTK_Click(object sender, EventArgs e)
        {
            string trangThai = cboTrangThai.Text.Trim();
            string hinhThucTT = cboThanhToan.Text.Trim();
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            string sql = "SELECT * FROM HoaDon WHERE 1=1";

            if (!string.IsNullOrEmpty(trangThai) && trangThai != "---Chọn trạng thái---")
                sql += " AND TrangThai = @TrangThai";

            if (!string.IsNullOrEmpty(hinhThucTT) && hinhThucTT != "---Chọn hình thức---")
                sql += " AND HinhThucTT = @HinhThucTT";

            sql += " AND CAST(NgayLapHD AS DATE) BETWEEN @TuNgay AND @DenNgay";

            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                SqlCommand cmd = new SqlCommand(sql, conn);

                if (!string.IsNullOrEmpty(trangThai) && trangThai != "---Chọn trạng thái---")
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);

                if (!string.IsNullOrEmpty(hinhThucTT) && hinhThucTT != "---Chọn hình thức---")
                    cmd.Parameters.AddWithValue("@HinhThucTT", hinhThucTT);

                cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvHD.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }







        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                var excelApp = new Microsoft.Office.Interop.Excel.Application();
                excelApp.Application.Workbooks.Add(Type.Missing);
                excelApp.Visible = true;

                Microsoft.Office.Interop.Excel._Worksheet worksheet = (Microsoft.Office.Interop.Excel._Worksheet)excelApp.ActiveSheet;
                worksheet.Name = "HoaDon";

                int columnCount = dgvHD.Columns.Count;
                int rowCount = dgvHD.Rows.Count;

                worksheet.Cells[1, 1] = "DANH SÁCH HÓA ĐƠN";
                var titleRange = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, columnCount]];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.Font.Size = 16;
                titleRange.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;

                // Tiêu đề cột
                for (int i = 0; i < columnCount; i++)
                {
                    worksheet.Cells[3, i + 1] = dgvHD.Columns[i].HeaderText;
                    var headerCell = worksheet.Cells[3, i + 1];
                    headerCell.Font.Bold = true;
                    headerCell.Interior.Color = ColorTranslator.ToOle(Color.LightGray);
                    headerCell.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                }

                decimal tongCong = 0;
                for (int i = 0; i < rowCount; i++)
                {
                    for (int j = 0; j < columnCount; j++)
                    {
                        var value = dgvHD.Rows[i].Cells[j].Value;
                        worksheet.Cells[i + 4, j + 1] = value;

                        var dataCell = worksheet.Cells[i + 4, j + 1];
                        dataCell.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                    }

                    // Cộng dồn tổng tiền
                    object cellValue = dgvHD.Rows[i].Cells["TongTien"].Value;
                    if (decimal.TryParse(cellValue?.ToString(), out decimal val))
                    {
                        tongCong += val;
                    }
                }

                // Ghi dòng tổng cộng
                int footerRow = rowCount + 4;
                worksheet.Cells[footerRow, columnCount - 1] = "Tổng cộng:";
                worksheet.Cells[footerRow, columnCount] = tongCong;
                var totalLabel = worksheet.Cells[footerRow, columnCount - 1];
                var totalValue = worksheet.Cells[footerRow, columnCount];

                totalLabel.Font.Bold = true;
                totalValue.Font.Bold = true;
                totalLabel.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                totalValue.Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;
                totalValue.NumberFormat = "#,##0";

                worksheet.Columns.AutoFit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }  
    }
}
