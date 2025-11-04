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
    public partial class Form5 : Form
    {
        string strConnection = "Data Source=QUANG\\SQLEXPRESS;Initial Catalog=demoo;Integrated Security=True";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;


        private Form1 frmGoc;

        // Constructor có tham số
        public Form5(Form1 frm)
        {
            InitializeComponent();
            frmGoc = frm;
        }
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
         LoadData();

        }
        void LoadData()
        {
            try
            {
                conn = new SqlConnection(strConnection);
                daTable = new SqlDataAdapter("SELECT * FROM ThanhPho", conn);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvThanhPho.DataSource = dtTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maThanhPho = txtThanhPho.Text.Trim();
            string tenThanhPho = txtTenThanhPho.Text.Trim();
            if (string.IsNullOrEmpty(tenThanhPho) || string.IsNullOrEmpty(maThanhPho))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO ThanhPho (MaTP, TenThanhPho) VALUES (@MaThanhPho, @TenThanhPho)", conn);
                cmd.Parameters.AddWithValue("@MaThanhPho", maThanhPho);
                cmd.Parameters.AddWithValue("@TenThanhPho", tenThanhPho);
                cmd.ExecuteNonQuery();
                cmd.Dispose();  
                MessageBox.Show("Thêm thành phố thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData(); // Tải lại dữ liệu
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm thành phố: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
            LoadData(); // Tải lại dữ liệu sau khi thêm 
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvThanhPho.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn thành phố cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maThanhPho = txtThanhPho.Text.Trim();
            string tenThanhPho = txtTenThanhPho.Text.Trim();

            if (string.IsNullOrEmpty(maThanhPho) || string.IsNullOrEmpty(tenThanhPho))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE ThanhPho SET TenThanhPho = @TenThanhPho WHERE MaTP = @MaThanhPho", conn);
                cmd.Parameters.AddWithValue("@MaThanhPho", maThanhPho);
                cmd.Parameters.AddWithValue("@TenThanhPho", tenThanhPho);
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Cập nhật thành phố thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thành phố để cập nhật!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                cmd.Dispose();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật thành phố: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void dgvThanhPho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvThanhPho.Rows[e.RowIndex];
                txtThanhPho.Text = row.Cells["MaTP"].Value.ToString();
                txtTenThanhPho.Text = row.Cells["TenThanhPho"].Value.ToString();
                txtThanhPho.Enabled = false;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvThanhPho.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn thành phố cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maThanhPho = txtThanhPho.Text.Trim();

            if (string.IsNullOrEmpty(maThanhPho))
            {
                MessageBox.Show("Mã thành phố không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa thành phố này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
                return;

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM ThanhPho WHERE MaTP = @MaThanhPho", conn);
                cmd.Parameters.AddWithValue("@MaThanhPho", maThanhPho);
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Xóa thành phố thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thành phố để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa thành phố: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            txtThanhPho.Text = "";
            txtTenThanhPho.Text = "";
            txtThanhPho.Enabled = true;
            LoadData(); // Tải lại dữ liệu từ cơ sở dữ liệu
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide(); // Ẩn Form5 khi mở Form1
        }

        private void btnTK_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTenThanhPho.Text.Trim();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập tên thành phố cần tìm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn = new SqlConnection(strConnection);
                string query = "SELECT * FROM ThanhPho WHERE TenThanhPho LIKE @TuKhoa";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

                daTable = new SqlDataAdapter(cmd);
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvThanhPho.DataSource = dtTable;

                if (dtTable.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thành phố nào phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        
            private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                Excel.Application excelApp = new Excel.Application();
                if (excelApp == null)
                {
                    MessageBox.Show("Không thể khởi tạo Excel. Vui lòng kiểm tra cài đặt Office.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                excelApp.Application.Workbooks.Add(Type.Missing);
                Excel._Worksheet worksheet = (Excel._Worksheet)excelApp.ActiveSheet;
                worksheet.Name = "DanhSachThanhPho";
                excelApp.Visible = true;

                int columnCount = dgvThanhPho.Columns.Count;
                int rowCount = dgvThanhPho.Rows.Count;

                // ====== TIÊU ĐỀ CHÍNH ======
                worksheet.Cells[1, 1] = "DANH SÁCH THÀNH PHỐ";
                Excel.Range titleRange = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, columnCount]];
                titleRange.Merge();
                titleRange.Font.Bold = true;
                titleRange.Font.Size = 16;
                titleRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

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

                worksheet.Columns.AutoFit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }

}

    

