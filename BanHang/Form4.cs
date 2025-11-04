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

namespace BanHang
{
    public partial class Form4 : Form
    {
        string strConnection = "Data Source=QUANG\\SQLEXPRESS;Initial Catalog=demoo;Integrated Security=True";
        SqlConnection conn = null;
        SqlDataAdapter daTable = null;
        DataTable dtTable = null;

        private Form1 frmGoc;

        // Constructor có tham số
        public Form4(Form1 frm)
        {
            InitializeComponent();
            frmGoc = frm;
        }

        public Form4()
        {
            InitializeComponent();

        }

        private void lblDanhMuc_Click(object sender, EventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(strConnection);
                int intDM = Convert.ToInt32(this.Text);
                switch (intDM)
                {
                    case 1: // Danh mục sản phẩm
                        lblDanhMuc.Text = "Danh mục thành phố ";
                        daTable = new SqlDataAdapter("SELECT * FROM ThanhPho", conn);
                        break;
                    case 2: // Danh mục khách hàng
                        lblDanhMuc.Text = "Danh mục khách hàng";
                        daTable = new SqlDataAdapter("SELECT * FROM KhachHang", conn);
                        break;
                    case 3: // Danh mục nhân viên
                        lblDanhMuc.Text = "Danh mục nhân viên";
                        daTable = new SqlDataAdapter("SELECT * FROM NhanVien", conn);
                        break;
                    case 4:
                        lblDanhMuc.Text = "Danh mục sản phẩm";
                        daTable = new SqlDataAdapter("SELECT * FROM SanPham", conn);
                        break;
                    case 5:
                        lblDanhMuc.Text = "Danh mục hóa đơn";
                        daTable = new SqlDataAdapter("SELECT * FROM HoaDon", conn);
                        break;
                    case 6:
                        lblDanhMuc.Text = "Danh mục chi tiết hóa đơn";
                        daTable = new SqlDataAdapter("SELECT * FROM ChiTietHoaDon", conn);
                        break;
                    default:
                        break;


                }
                dtTable = new DataTable();
                daTable.Fill(dtTable);
                dgvDanhMuc.DataSource = dtTable;
                dgvDanhMuc.AutoResizeColumns();
            
            } catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void btnTroVe_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng form danh mục
        }
    }
}
