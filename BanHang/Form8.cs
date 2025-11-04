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
    public partial class Form8 : Form
    {
        string strConnection = "Data Source=QUANG\\SQLEXPRESS;Initial Catalog=demoo;Integrated Security=True";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;

        private Form1 frmGoc;

        // Constructor có tham số
        public Form8(Form1 frm)
        {
            InitializeComponent();
            frmGoc = frm;
        }
        public Form8()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                daTable = new SqlDataAdapter("SELECT * FROM NhanVien", conn);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvThanhPho.DataSource = dtTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Form8_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text) || string.IsNullOrWhiteSpace(txtTenNV.Text) ||
                    cboGT.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtDiaChi.Text) || string.IsNullOrWhiteSpace(txtDienThoai.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!long.TryParse(txtDienThoai.Text.Trim(), out _) || txtDienThoai.Text.Trim().Length != 10)
                {
                    MessageBox.Show("Số điện thoại phải là số và đúng 10 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dtpNS.Value.Date > DateTime.Now.Date)
                {
                    MessageBox.Show("Ngày sinh không được vượt quá ngày hiện tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                conn = new SqlConnection(strConnection);
                conn.Open();

                string checkMaSql = "SELECT COUNT(*) FROM NhanVien WHERE MaNV = @MaNV";
                using (SqlCommand checkMaCmd = new SqlCommand(checkMaSql, conn))
                {
                    checkMaCmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text);
                    if ((int)checkMaCmd.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("❌ Mã nhân viên đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string checkSdtSql = "SELECT TenNV FROM NhanVien WHERE DienThoai = @DienThoai";
                using (SqlCommand checkSdtCmd = new SqlCommand(checkSdtSql, conn))
                {
                    checkSdtCmd.Parameters.AddWithValue("@DienThoai", txtDienThoai.Text);
                    var result = checkSdtCmd.ExecuteScalar();
                    if (result != null)
                    {
                        MessageBox.Show($"❌ Số điện thoại đã được sử dụng bởi nhân viên: {result}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string query = "INSERT INTO NhanVien (MaNV, TenNV, NamSinh, GioiTinh , DiaChi, DienThoai) VALUES (@MaNV, @TenNV, @NamSinh,@GioiTinh,@DiaChi, @DienThoai)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text);
                cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text);
                cmd.Parameters.AddWithValue("@NamSinh", dtpNS.Value);
                cmd.Parameters.AddWithValue("@GioiTinh", cboGT.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@DienThoai", txtDienThoai.Text);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Thêm nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvThanhPho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvThanhPho.Rows[e.RowIndex];
                txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
                txtTenNV.Text = row.Cells["TenNV"].Value.ToString();
                dtpNS.Value = Convert.ToDateTime(row.Cells["NamSinh"].Value);
                cboGT.SelectedItem = row.Cells["GioiTinh"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtDienThoai.Text = row.Cells["DienThoai"].Value.ToString();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text) || string.IsNullOrWhiteSpace(txtTenNV.Text) ||
                    cboGT.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtDiaChi.Text) || string.IsNullOrWhiteSpace(txtDienThoai.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhân viên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!long.TryParse(txtDienThoai.Text.Trim(), out _) || txtDienThoai.Text.Trim().Length != 10)
                {
                    MessageBox.Show("Số điện thoại phải là số và đúng 10 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dtpNS.Value.Date > DateTime.Now.Date)
                {
                    MessageBox.Show("Ngày sinh không được vượt quá ngày hiện tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn cập nhật thông tin nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.No) return;

                conn = new SqlConnection(strConnection);
                conn.Open();

                string checkSdtSql = "SELECT TenNV FROM NhanVien WHERE DienThoai = @DienThoai AND MaNV <> @MaNV";
                using (SqlCommand checkSdtCmd = new SqlCommand(checkSdtSql, conn))
                {
                    checkSdtCmd.Parameters.AddWithValue("@DienThoai", txtDienThoai.Text);
                    checkSdtCmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text);
                    var result = checkSdtCmd.ExecuteScalar();
                    if (result != null)
                    {
                        MessageBox.Show($"❌ Số điện thoại đã được sử dụng bởi nhân viên: {result}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string query = "UPDATE NhanVien SET TenNV = @TenNV, NamSinh = @NamSinh, GioiTinh = @GioiTinh, DiaChi = @DiaChi, DienThoai = @DienThoai WHERE MaNV = @MaNV";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text);
                cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text);
                cmd.Parameters.AddWithValue("@NamSinh", dtpNS.Value);
                cmd.Parameters.AddWithValue("@GioiTinh", cboGT.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text);
                cmd.Parameters.AddWithValue("@DienThoai", txtDienThoai.Text);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Cập nhật nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có chọn nhân viên để xóa hay không
                if (string.IsNullOrEmpty(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hỏi lại người dùng trước khi xóa
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }

                conn = new SqlConnection(strConnection);
                conn.Open();

                string query = "DELETE FROM NhanVien WHERE MaNV = @MaNV";
                SqlCommand cmd = new SqlCommand(query, conn);

                // Thêm tham số để tránh SQL Injection
                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Xóa nhân viên thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
                LoadData(); // Cập nhật danh sách nhân viên

                // Xóa dữ liệu trên các ô nhập để tránh trường hợp xóa trùng
                txtMaNV.Clear();
                txtTenNV.Clear();
                dtpNS.Value = DateTime.Now;
                cboGT.SelectedIndex = 0;
                txtDiaChi.Clear();
                txtDienThoai.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide(); // Ẩn Form8 khi mở Form1
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            txtMaNV.Text = "";
            txtTenNV.Text = "";
            dtpNS.Value = DateTime.Now;
            cboGT.SelectedIndex = 0; // Giả sử có ít nhất 2 mục trong cboGT
            txtDiaChi.Text = "";
            txtDienThoai.Text = "";
            LoadData(); // Tải lại dữ liệu từ cơ sở dữ liệu


        }

        private void btnTK_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                string sql = "SELECT * FROM NhanVien WHERE 1=1";
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrEmpty(txtTenNV.Text.Trim()))
                {
                    sql += " AND TenNV LIKE @TenNV";
                    cmd.Parameters.AddWithValue("@TenNV", "%" + txtTenNV.Text.Trim() + "%");
                }
                if (!string.IsNullOrEmpty(txtDiaChi.Text.Trim()))
                {
                    sql += " AND DiaChi LIKE @DiaChi";
                    cmd.Parameters.AddWithValue("@DiaChi", "%" + txtDiaChi.Text.Trim() + "%");
                }
                if (!string.IsNullOrEmpty(txtDienThoai.Text.Trim()))
                {
                    sql += " AND DienThoai LIKE @DienThoai";
                    cmd.Parameters.AddWithValue("@DienThoai", "%" + txtDienThoai.Text.Trim() + "%");
                }
                




                cmd.CommandText = sql;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvThanhPho.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                // Khởi tạo ứng dụng Excel
                var excelApp = new Excel.Application();
                excelApp.Application.Workbooks.Add(Type.Missing);
                excelApp.Visible = true;

                // Lấy sheet đầu tiên
                Excel._Worksheet worksheet = (Excel._Worksheet)excelApp.ActiveSheet;
                worksheet.Name = "DanhSachNhanVien";

                int columnCount = dgvThanhPho.Columns.Count;
                int rowCount = dgvThanhPho.Rows.Count;

                // ====== TIÊU ĐỀ ======
                worksheet.Cells[1, 1] = "DANH SÁCH NHÂN VIÊN";
                Excel.Range titleRange = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, columnCount]];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.Font.Size = 16;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                titleRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                // ====== TIÊU ĐỀ CỘT ======
                for (int i = 0; i < columnCount; i++)
                {
                    worksheet.Cells[3, i + 1] = dgvThanhPho.Columns[i].HeaderText;
                    Excel.Range headerCell = worksheet.Cells[3, i + 1];
                    headerCell.Font.Bold = true;
                    headerCell.Interior.Color = ColorTranslator.ToOle(Color.LightGray);
                    headerCell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                }

                // ====== DỮ LIỆU ======
                for (int i = 0; i < rowCount; i++)
                {
                    for (int j = 0; j < columnCount; j++)
                    {
                        object value = dgvThanhPho.Rows[i].Cells[j].Value;
                        worksheet.Cells[i + 4, j + 1] = value;

                        Excel.Range dataCell = worksheet.Cells[i + 4, j + 1];
                        dataCell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    }
                }

                // Tự động co giãn cột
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
    }
}
