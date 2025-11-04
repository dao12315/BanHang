using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BanHang
{
    public partial class frmlogin : Form
    {
        public frmlogin()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
           
        }

        private void txtTK_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDN_Click(object sender, EventArgs e)
        {
            if (txtTK.Text == "admin" && txtMK.Text == "123456")
            {
                MessageBox.Show("Đăng nhập thành công!");
                this.Hide(); // Ẩn form đăng nhập
                Form frm = new Form1();
                frm.Show(); // Sử dụng Show thay vì ShowDialog
                            // Không gọi this.Close() ở đây
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!");
                txtTK.Focus();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                txtTK.Focus();
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
