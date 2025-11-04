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
    public partial class Form12 : Form
    {
        string strConnection = "Data Source=QUANG\\SQLEXPRESS;Initial Catalog=demoo;Integrated Security=True";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;


        private Form1 frmGoc;

        // Constructor có tham số
        public Form12(Form1 frm)
        {
            InitializeComponent();
            frmGoc = frm;
        }
        public Form12()
        {
            InitializeComponent();
        }
        void LoadData()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                daTable = new SqlDataAdapter("SELECT * FROM NhaCungCap", conn);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvNCC.DataSource = dtTable;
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
        private void Form12_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string MaNCC = txtMaNCC.Text.Trim();
            string TenNCC = txtTenNCC.Text.Trim();
            string DT = txtDT.Text.Trim();
            string DiaChi = txtDC.Text.Trim();
            string Email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(MaNCC) || string.IsNullOrEmpty(TenNCC) ||
                string.IsNullOrEmpty(DT) || string.IsNullOrEmpty(DiaChi) || string.IsNullOrEmpty(Email))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhà cung cấp.");
                return;
            }

            if (!DT.All(char.IsDigit) || DT.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là số và đúng 10 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Email.Contains("@") || !Email.Contains("."))
            {
                MessageBox.Show("Email không hợp lệ. Vui lòng nhập đúng định dạng email.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                string checkMaSql = "SELECT COUNT(*) FROM NhaCungCap WHERE MaNCC = @MaNCC";
                using (SqlCommand checkMaCmd = new SqlCommand(checkMaSql, conn))
                {
                    checkMaCmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                    if ((int)checkMaCmd.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("❌ Mã nhà cung cấp đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string checkSdtSql = "SELECT TenNCC FROM NhaCungCap WHERE Sdt = @Sdt";
                using (SqlCommand checkSdtCmd = new SqlCommand(checkSdtSql, conn))
                {
                    checkSdtCmd.Parameters.AddWithValue("@Sdt", DT);
                    var result = checkSdtCmd.ExecuteScalar();
                    if (result != null)
                    {
                        MessageBox.Show($"❌ Số điện thoại đã được sử dụng bởi: {result}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string sql = "INSERT INTO NhaCungCap (MaNCC, TenNCC, Sdt, DiaChi, Email) VALUES (@MaNCC, @TenNCC, @Sdt, @DiaChi, @Email)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                cmd.Parameters.AddWithValue("@TenNCC", TenNCC);
                cmd.Parameters.AddWithValue("@Sdt", DT);
                cmd.Parameters.AddWithValue("@DiaChi", DiaChi);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.ExecuteNonQuery();

                MessageBox.Show("✅ Thêm nhà cung cấp thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi thêm nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Dispose();
            }
        }



        private void btnSua_Click(object sender, EventArgs e)
        {
            string MaNCC = txtMaNCC.Text.Trim();
            string TenNCC = txtTenNCC.Text.Trim();
            string DT = txtDT.Text.Trim();
            string DiaChi = txtDC.Text.Trim();
            string Email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(MaNCC) || string.IsNullOrEmpty(TenNCC) ||
                string.IsNullOrEmpty(DT) || string.IsNullOrEmpty(DiaChi) || string.IsNullOrEmpty(Email))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DT.All(char.IsDigit) || DT.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải là số và đúng 10 chữ số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Email.Contains("@") || !Email.Contains("."))
            {
                MessageBox.Show("Email không hợp lệ. Vui lòng nhập đúng định dạng email.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();

                string checkSdtSql = "SELECT TenNCC FROM NhaCungCap WHERE Sdt = @Sdt AND MaNCC <> @MaNCC";
                using (SqlCommand checkSdtCmd = new SqlCommand(checkSdtSql, conn))
                {
                    checkSdtCmd.Parameters.AddWithValue("@Sdt", DT);
                    checkSdtCmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                    var result = checkSdtCmd.ExecuteScalar();
                    if (result != null)
                    {
                        MessageBox.Show($"❌ Số điện thoại đã được sử dụng bởi: {result}", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string sql = "UPDATE NhaCungCap SET TenNCC = @TenNCC, Sdt = @Sdt, DiaChi = @DiaChi, Email = @Email WHERE MaNCC = @MaNCC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                cmd.Parameters.AddWithValue("@TenNCC", TenNCC);
                cmd.Parameters.AddWithValue("@Sdt", DT);
                cmd.Parameters.AddWithValue("@DiaChi", DiaChi);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.ExecuteNonQuery();

                MessageBox.Show("✅ Cập nhật nhà cung cấp thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi cập nhật nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
                conn.Dispose();
            }
        }


        private void dgvNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNCC.Rows[e.RowIndex];
                txtMaNCC.Text = row.Cells["MaNCC"].Value.ToString();
                txtTenNCC.Text = row.Cells["TenNCC"].Value.ToString();
                txtDT.Text = row.Cells["Sdt"].Value.ToString();
                txtDC.Text = row.Cells["DiaChi"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtMaNCC.Enabled = false; // Không cho phép sửa mã nhà cung cấp
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string MaNCC = txtMaNCC.Text;
            if (string.IsNullOrEmpty(MaNCC))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp để xóa.");
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "DELETE FROM NhaCungCap WHERE MaNCC = @MaNCC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNCC", MaNCC);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Xóa nhà cung cấp thành công.");
                LoadData(); // Tải lại dữ liệu sau khi xóa
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa nhà cung cấp: " + ex.Message);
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
            string TenNCC = txtTenNCC.Text;
            string DT = txtDT.Text;
            string DiaChi = txtDC.Text;
            if (string.IsNullOrEmpty(TenNCC) && string.IsNullOrEmpty(DT) && string.IsNullOrEmpty(DiaChi))
            {
                MessageBox.Show("Vui lòng nhập thông tin để tìm kiếm.");
                return;
            }
            try
            {
                conn = new SqlConnection(strConnection);
                conn.Open();
                string sql = "SELECT * FROM NhaCungCap WHERE TenNCC like '%'+ @TenNCC +'%' AND Sdt like '%'+ @Sdt +'%' AND DiaChi like '%'+ @DiaChi +'%'";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenNCC", TenNCC);
                cmd.Parameters.AddWithValue("@Sdt", DT);
                cmd.Parameters.AddWithValue("@DiaChi", DiaChi);
                daTable = new SqlDataAdapter(cmd);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvNCC.DataSource = dtTable;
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
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtDT.Clear();
            txtDC.Clear();
            txtEmail.Clear();
            txtMaNCC.Enabled = true; // Cho phép nhập mã nhà cung cấp mới
            LoadData(); // Tải lại dữ liệu
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide(); // Ẩn Form12 khi mở Form1
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                Excel.Application excelApp = new Excel.Application();
                if (excelApp == null)
                {
                    MessageBox.Show("Không thể khởi tạo Excel. Vui lòng kiểm tra lại Office.");
                    return;
                }

                excelApp.Application.Workbooks.Add(Type.Missing);
                Excel._Worksheet worksheet = (Excel._Worksheet)excelApp.ActiveSheet;
                worksheet.Name = "NhaCungCap";
                excelApp.Visible = true;

                int columnCount = dgvNCC.Columns.Count;
                int rowCount = dgvNCC.Rows.Count;

                // ======= TIÊU ĐỀ CHÍNH =======
                worksheet.Cells[1, 1] = "DANH SÁCH NHÀ CUNG CẤP";
                Excel.Range titleRange = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, columnCount]];
                titleRange.Merge();
                titleRange.Font.Size = 16;
                titleRange.Font.Bold = true;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                // ======= TIÊU ĐỀ CỘT =======
                for (int i = 0; i < columnCount; i++)
                {
                    worksheet.Cells[3, i + 1] = dgvNCC.Columns[i].HeaderText;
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
                        object value = dgvNCC.Rows[i].Cells[j].Value;
                        worksheet.Cells[i + 4, j + 1] = value;
                        Excel.Range cell = worksheet.Cells[i + 4, j + 1];
                        cell.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    }
                }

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
