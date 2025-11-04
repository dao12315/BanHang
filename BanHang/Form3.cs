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
    public partial class Form3 : Form
    {
        private string currentUsername = "admin";
        private string currentPassword = "123456";
        public Form3()
        {
            InitializeComponent();
        }

        private void btnDY_Click(object sender, EventArgs e)
        {
            string tenDN = txtTaikhoan.Text.Trim();
            string mkCu = txtMKcu.Text;
            string mkMoi = txtNewMK.Text;
            string mkNhapLai = txtCFMK.Text;

            // Kiểm tra tên đăng nhập và mật khẩu cũ
            if (tenDN != currentUsername)
            {
                MessageBox.Show("Tên đăng nhập không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
                txtTaikhoan.Focus();
            }

            if (mkCu != currentPassword)
            {
                MessageBox.Show("Mật khẩu cũ không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra mật khẩu mới và nhập lại khớp nhau
            if (mkMoi != mkNhapLai)
            {
                MessageBox.Show("Mật khẩu mới không khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(mkMoi))
            {
                MessageBox.Show("Mật khẩu mới không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Đổi mật khẩu
            currentPassword = mkMoi;
            MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Xóa dữ liệu nhập
            txtTaikhoan.Clear();
            txtMKcu.Clear();
            txtNewMK.Clear();
            txtCFMK.Clear();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close(); // Đóng form đổi mật khẩu
        }
    }
}
