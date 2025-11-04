using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;

namespace BanHang
{
    public partial class Form10 : Form
    {
        string strConnection = "Data Source=QUANG\\SQLEXPRESS;Initial Catalog=demoo;Integrated Security=True";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;

        private Form1 frmGoc;

        // Constructor có tham số
        public Form10(Form1 frm)
        {
            InitializeComponent();
            frmGoc = frm;
        }
        public Form10()
        {
            InitializeComponent();
        }
        void LoadData()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                daTable = new SqlDataAdapter("SELECT * FROM SanPham", conn);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvSanPham.DataSource = dtTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }
        void LoadMaNCC()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "SELECT MaNCC FROM NhaCungCap";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataAdapter daTP = new SqlDataAdapter();
                daTP.SelectCommand = cmd;
                DataTable dtTP = new DataTable();
                daTP.Fill(dtTP);
                cmd.Dispose();
                DataRow row = dtTP.NewRow();
                row["MaNCC"] = "";
                row["MaNCC"] = "--Chọn nhà cung cấp--";
                dtTP.Rows.InsertAt(row, 0);
                cboMaNCC.DataSource = dtTP;
                cboMaNCC.DisplayMember = "MaNCC";
                cboMaNCC.ValueMember = "MaNCC";
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy mã hóa đơn: " + ex.Message);
            }

        }

        private void Form10_Load(object sender, EventArgs e)
        {
           LoadData();
           LoadMaNCC();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string tenSP = txtTenSP.Text;
            string maSP = txtMaSP.Text;
            string MaNCC = cboMaNCC.SelectedValue.ToString();
            String gia = txtDonGia.Text;
            String donvi = txtDVT.Text;
            if (string.IsNullOrEmpty(tenSP) || string.IsNullOrEmpty(maSP) || string.IsNullOrEmpty(MaNCC) || string.IsNullOrEmpty(gia) || string.IsNullOrEmpty(donvi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm.");
                return;
            }
            if (!decimal.TryParse(gia, out decimal donGiaValue) || donGiaValue < 0)
            {
                MessageBox.Show("Đơn giá phải là số và không âm.");
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                // Kiểm tra trùng mã sản phẩm
                string checkSql = "SELECT COUNT(*) FROM SanPham WHERE MaSP = @MaSP";
                SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@MaSP", maSP);
                int exists = (int)checkCmd.ExecuteScalar();
                if (exists > 0)
                {
                    MessageBox.Show("Mã sản phẩm đã tồn tại. Vui lòng nhập mã khác.");
                    return;
                }

                string sqlInsert = "INSERT INTO SanPham (MaSP, TenSP, MaNCC, DonGia, DonViTinh) VALUES (@MaSP, @TenSP, @MaNCC , @DonGia, @DVT)";
                SqlCommand cmd = new SqlCommand(sqlInsert, conn);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                cmd.Parameters.AddWithValue("@TenSP", tenSP);
                cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                cmd.Parameters.AddWithValue("@DonGia", gia);
                cmd.Parameters.AddWithValue("@DVT", donvi);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Thêm sản phẩm thành công.");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm sản phẩm: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
            conn.Dispose();
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];
                txtMaSP.Text = row.Cells["MaSP"].Value.ToString();
                txtTenSP.Text = row.Cells["TenSP"].Value.ToString();
                cboMaNCC.SelectedValue = row.Cells["MaNCC"].Value.ToString();
                txtDonGia.Text = row.Cells["DonGia"].Value.ToString();
                txtDVT.Text = row.Cells["DonViTinh"].Value.ToString();
                txtMaSP.Enabled = false; // Không cho phép sửa mã sản phẩm
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để sửa.");
                return;
            }
            String tenSP = txtTenSP.Text;
            String maSP = txtMaSP.Text;
            String MaNCC = cboMaNCC.SelectedValue.ToString();
            String gia = txtDonGia.Text;
            String donvi = txtDVT.Text;
            if (string.IsNullOrEmpty(tenSP) || string.IsNullOrEmpty(maSP) || string.IsNullOrEmpty(MaNCC) || string.IsNullOrEmpty(gia) || string.IsNullOrEmpty(donvi))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm.");
                return;
            }
            if (!decimal.TryParse(gia, out decimal donGiaValue) || donGiaValue < 0)
            {
                MessageBox.Show("Đơn giá phải là số và không âm.");
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                // Kiểm tra mã khác tồn tại trùng trong bảng
                string checkSql = "SELECT COUNT(*) FROM SanPham WHERE MaSP = @MaSP AND MaSP <> @CurrentMaSP";
                SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@MaSP", maSP);
                checkCmd.Parameters.AddWithValue("@CurrentMaSP", maSP);
                int exists = (int)checkCmd.ExecuteScalar();
                if (exists > 0)
                {
                    MessageBox.Show("Mã sản phẩm bị trùng. Không thể cập nhật.");
                    return;
                }

                string sqlUpdate = "UPDATE SanPham SET TenSP = @TenSP, MaNCC = @MaNCC, DonGia = @DonGia, DonViTinh = @DVT WHERE MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(sqlUpdate, conn);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                cmd.Parameters.AddWithValue("@TenSP", tenSP);
                cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                cmd.Parameters.AddWithValue("@DonGia", gia);
                cmd.Parameters.AddWithValue("@DVT", donvi);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Sửa sản phẩm thành công.");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa sản phẩm: " + ex.Message);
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
            if (string.IsNullOrEmpty(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa.");
                return;
            }
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sqlDelete = "DELETE FROM SanPham WHERE MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(sqlDelete, conn);
                cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Xóa sản phẩm thành công.");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa sản phẩm: " + ex.Message);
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
            string tensp = txtTenSP.Text.Trim();
            string donvi = txtDVT.Text.Trim();
            if (string.IsNullOrEmpty(tensp) && string.IsNullOrEmpty(donvi))
            {
                MessageBox.Show("Vui lòng nhập thông tin tìm kiếm.");
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "SELECT * FROM SanPham WHERE TenSP LIKE '%'+ @TenSP +'%' AND DonViTinh LIKE '%' + @DVT +'%' ";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenSP",tensp);
                cmd.Parameters.AddWithValue("@DVT",donvi);
                daTable = new SqlDataAdapter(cmd);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvSanPham.DataSource = dtTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
            conn.Dispose();
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtDonGia.Clear();
            txtDVT.Clear();
            cboMaNCC.SelectedIndex = 0; // Chọn mục "--Chọn nhà cung cấp--"
            txtMaSP.Enabled = true; // Cho phép nhập mã sản phẩm mới
            LoadData();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                Excel.Application excelApp = new Excel.Application();
                if (excelApp == null)
                {
                    MessageBox.Show("Không thể mở Excel. Vui lòng kiểm tra cài đặt Office.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                excelApp.Application.Workbooks.Add(Type.Missing);
                Excel._Worksheet worksheet = (Excel._Worksheet)excelApp.ActiveSheet;
                worksheet.Name = "SanPham";
                excelApp.Visible = true;

                int columnCount = dgvSanPham.Columns.Count;
                int rowCount = dgvSanPham.Rows.Count;

                // ===== TIÊU ĐỀ CHÍNH =====
                worksheet.Cells[1, 1] = "DANH SÁCH SẢN PHẨM";
                Excel.Range titleRange = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, columnCount]];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.Font.Size = 16;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                // ===== TIÊU ĐỀ CỘT =====
                for (int i = 0; i < columnCount; i++)
                {
                    worksheet.Cells[3, i + 1] = dgvSanPham.Columns[i].HeaderText;
                    Excel.Range headerCell = worksheet.Cells[3, i + 1];
                    headerCell.Font.Bold = true;
                    headerCell.Interior.Color = ColorTranslator.ToOle(Color.LightGray);
                    headerCell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                }

                // ===== DỮ LIỆU =====
                for (int i = 0; i < rowCount; i++)
                {
                    for (int j = 0; j < columnCount; j++)
                    {
                        object value = dgvSanPham.Rows[i].Cells[j].Value;
                        worksheet.Cells[i + 4, j + 1] = value;

                        Excel.Range dataCell = worksheet.Cells[i + 4, j + 1];
                        dataCell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    }
                }

                worksheet.Columns.AutoFit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
