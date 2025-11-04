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
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;


namespace BanHang
{
    public partial class Form11 : Form
    {
        string strConnection = "Data Source=QUANG\\SQLEXPRESS;Initial Catalog=demoo;Integrated Security=True";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;

        private Form1 frmGoc;

        // Constructor có tham số
        public Form11(Form1 frm)
        {
            InitializeComponent();
            frmGoc = frm;
        }

        public Form11()
        {
            InitializeComponent();
            cboMaSP.SelectedIndexChanged += cboMaSP_SelectedIndexChanged;
            txtSL.TextChanged += txtSL_TextChanged;
        }
        private void cboMaSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            string maSP = cboMaSP.SelectedValue?.ToString();
            if (string.IsNullOrEmpty(maSP) || maSP == "--Chọn sản phẩm--")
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
                txtTT.Text = tongtien.ToString("N0");  // hoặc "N2"
            }
            else
            {
                txtTT.Text = "";
            }
        }


        void LoadData()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "Select * From ChiTietHoaDon";
                daTable = new SqlDataAdapter(sql, conn);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvCTHD.DataSource = dtTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
            dgvCTHD.Columns["TongTien"].DefaultCellStyle.Format = "N0";  // Để hiển thị gọn

        }
        void LoadMaHD()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "SELECT MaHD FROM HoaDon";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter daTP = new SqlDataAdapter();
                daTP.SelectCommand = cmd;
                DataTable dtTP = new DataTable();
                daTP.Fill(dtTP);
                cmd.Dispose();
                DataRow row = dtTP.NewRow();
                row["MaHD"] = "";
                row["MaHD"] = "--Chọn hóa đơn--";
                dtTP.Rows.InsertAt(row, 0);
                cboMaHD.DataSource = dtTP;
                cboMaHD.DisplayMember = "MaHD";
                cboMaHD.ValueMember = "MaHD";
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy mã hóa đơn: " + ex.Message);
            }
        }
        void LoadMaSP()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "SELECT MaSP FROM SanPham";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter daTP = new SqlDataAdapter();
                daTP.SelectCommand = cmd;
                DataTable dtTP = new DataTable();
                daTP.Fill(dtTP);
                cmd.Dispose();
                DataRow row = dtTP.NewRow();
                row["MaSP"] = "";
                row["MaSP"] = "--Chọn sản phẩm--";
                dtTP.Rows.InsertAt(row, 0);
                cboMaSP.DataSource = dtTP;
                cboMaSP.DisplayMember = "MaSP";
                cboMaSP.ValueMember = "MaSP";
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy mã sản phẩm: " + ex.Message);
            }
        }

        private void Form11_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadMaHD();
            LoadMaSP();
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maHD = cboMaHD.SelectedValue?.ToString();
            string maSP = cboMaSP.SelectedValue?.ToString();
            string soLuong = txtSL.Text;
            string donGia = txtDG.Text;

            if (string.IsNullOrEmpty(maHD) || string.IsNullOrEmpty(maSP) || string.IsNullOrEmpty(soLuong))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin chi tiết hóa đơn.");
                return;
            }
            if (!int.TryParse(soLuong, out int soLuongValue) || soLuongValue <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương.");
                return;
            }
            if (!decimal.TryParse(donGia.Replace(".", "").Replace(",", ""), out decimal donGiaValue) || donGiaValue < 0)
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
                string sqlInsert = "INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong,TongTien) VALUES (@MaHD, @MaSP, @SoLuong,@TongTien)";
                SqlCommand cmd = new SqlCommand(sqlInsert, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                cmd.Parameters.AddWithValue("@SoLuong", soLuongValue);
                cmd.Parameters.AddWithValue("@TongTien", tongtien);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Thêm chi tiết hóa đơn thành công.");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm chi tiết hóa đơn: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
            conn.Dispose();
        }

        private void dgvCTHD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCTHD.Rows[e.RowIndex];
                cboMaHD.SelectedValue = row.Cells["MaHD"].Value.ToString();
                cboMaSP.SelectedValue = row.Cells["MaSP"].Value.ToString();
                txtSL.Text = row.Cells["SoLuong"].Value.ToString();
                txtTT.Text = Convert.ToDecimal(row.Cells["TongTien"].Value).ToString("N0");
                txtDG.Enabled = false; // Không cho phép sửa đơn giá
                cboMaHD.Enabled = false; // Không cho phép sửa mã hóa đơn
                cboMaSP.Enabled = false; // Không cho phép sửa mã sản phẩm
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maHD = cboMaHD.SelectedValue?.ToString();
            string maSP = cboMaSP.SelectedValue?.ToString();
            string soLuong = txtSL.Text;
            string donGia = txtDG.Text;
            if (string.IsNullOrEmpty(maHD) || string.IsNullOrEmpty(maSP) || string.IsNullOrEmpty(soLuong))
            {
                MessageBox.Show("Vui lòng chọn chi tiết hóa đơn để sửa.");
                return;
            }
            if (!int.TryParse(soLuong, out int soLuongValue) || soLuongValue <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương.");
                return;
            }
            if (!decimal.TryParse(donGia.Replace(".", "").Replace(",", ""), out decimal donGiaValue) || donGiaValue < 0)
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
                string sqlUpdate = "UPDATE ChiTietHoaDon SET SoLuong = @SoLuong, TongTien = @TongTien WHERE MaHD = @MaHD AND MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(sqlUpdate, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                cmd.Parameters.AddWithValue("@SoLuong", soLuongValue);
                cmd.Parameters.AddWithValue("@TongTien", tongtien);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sửa chi tiết hóa đơn thành công.");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa chi tiết hóa đơn: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
            conn.Dispose();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cboMaHD.SelectedValue?.ToString()) || string.IsNullOrEmpty(cboMaSP.SelectedValue?.ToString()))
            {
                MessageBox.Show("Vui lòng chọn chi tiết hóa đơn để xóa.");
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa chi tiết hóa đơn này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }
            string maHD = cboMaHD.SelectedValue.ToString();
            string maSP = cboMaSP.SelectedValue.ToString();
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sqlDelete = "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(sqlDelete, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Xóa chi tiết hóa đơn thành công.");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa chi tiết hóa đơn: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
            conn.Dispose();
        }

        private void btnTK_Click(object sender, EventArgs e)
        {

        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            cboMaHD.SelectedIndex = 0;
            cboMaSP.SelectedIndex = 0;
            txtSL.Clear();
            txtDG.Clear();
            txtTT.Clear();
            LoadData();
            cboMaHD.Enabled = true; // Cho phép sửa mã hóa đơn
            cboMaSP.Enabled = true; // Cho phép sửa mã sản phẩm
        }

        private void txtSL_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                Excel.Application excelApp = new Excel.Application();
                if (excelApp == null)
                {
                    MessageBox.Show("Không thể khởi tạo Excel. Vui lòng kiểm tra cài đặt Office.");
                    return;
                }

                excelApp.Application.Workbooks.Add(Type.Missing);
                Excel._Worksheet worksheet = (Excel._Worksheet)excelApp.ActiveSheet;
                worksheet.Name = "ChiTietHoaDon";
                excelApp.Visible = true;

                int columnCount = dgvCTHD.Columns.Count;
                int rowCount = dgvCTHD.Rows.Count;

                // ======= TIÊU ĐỀ CHÍNH =======
                worksheet.Cells[1, 1] = "DANH SÁCH CHI TIẾT HÓA ĐƠN";
                Excel.Range titleRange = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, columnCount]];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.Font.Size = 16;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                // ======= TIÊU ĐỀ CỘT =======
                for (int i = 0; i < columnCount; i++)
                {
                    worksheet.Cells[3, i + 1] = dgvCTHD.Columns[i].HeaderText;
                    Excel.Range headerCell = worksheet.Cells[3, i + 1];
                    headerCell.Font.Bold = true;
                    headerCell.Interior.Color = ColorTranslator.ToOle(Color.LightGray);
                    headerCell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                }

                // ======= DỮ LIỆU =======
                for (int i = 0; i < rowCount; i++)
                {
                    for (int j = 0; j < columnCount; j++)
                    {
                        object value = dgvCTHD.Rows[i].Cells[j].Value;
                        worksheet.Cells[i + 4, j + 1] = value;

                        Excel.Range cell = worksheet.Cells[i + 4, j + 1];
                        cell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    }
                }

                worksheet.Columns.AutoFit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
