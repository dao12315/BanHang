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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void XemDanhMuc(int intDM)
        {
            Form frm = new Form4();
            frm.Text = intDM.ToString();
            frm.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmlogin loginForm = new frmlogin();
            loginForm.ShowDialog(); // Hiển thị form đăng nhập
        }

        private void danhMụcThànhPhốToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(1); // Danh mục thành phố
        }

        private void danhMụcKháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(2); // Danh mục khách hàng
        }

        private void danhMụcNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(3); // Danh mục nhân viên
        }

        private void danhMụcSảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(4); // Danh mục sản phẩm
        }

        private void danhMụcHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(5); // Danh mục hóa đơn
        }

        private void danhMụcChiTiếtHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XemDanhMuc(6); // Danh mục chi tiết hóa đơn
        }

        private void danhMụcThànhPhốToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frm = new Form5();
            frm.Text = "Danh mục thành phố";
            frm.Show();
            this.Hide();
        }

        private void danhMụcKháchHàngToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frm = new Form6();
            frm.Text = "Danh mục khách hàng";
            frm.Show();
            this.Hide(); // Ẩn form chính sau khi mở form danh mục khách hàng
        }

        private void danhMụcNhânViênToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frm = new Form8();
            frm.Text = "Danh mục nhân viên";
            frm.Show();
            this.Hide(); // Ẩn form chính sau khi mở form danh mục nhân viên
        }

        private void danhMụcSảnPhẩmToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frm = new Form10();
            frm.Text = "Danh mục sản phẩm";
            frm.Show();
            this.Hide(); // Ẩn form chính sau khi mở form danh mục sản phẩm
        }

        private void danhMụcHóaĐơnToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form frm = new Form9();
            frm.Text = "Danh mục hóa đơn";
            frm.Show();
            this.Hide(); // Ẩn form chính sau khi mở form danh mục hóa đơn  
        }

        private void danhMụcChiTiếtHóaĐơnToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form form = new Form12();
            form.Text = "Danh mục nhà cung cấp";
            form.Show();
            this.Hide(); // Ẩn form chính sau khi mở form danh mục chi tiết hóa đơn
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
