using DoAn_LapTrinhWindowForm.BLL;
using DoAn_LapTrinhWindowForm.BLL.Security;
using DoAn_LapTrinhWindowForm.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DoAn_LapTrinhWindowForm
{
    public partial class log : Form
    {
        private readonly TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();
        public log()
        {
            InitializeComponent();
        }

        private void log_Load(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                string tenTaiKhoan = txtTenTaiKhoan.Text.Trim();
                string matKhau = txtMatKhau.Text;

                var taiKhoan = taiKhoanBLL.DangNhap(
                    tenTaiKhoan,
                    matKhau
                );

                if (taiKhoan == null)
                {
                    MessageBox.Show(
                        "Tên tài khoản hoặc mật khẩu không chính xác!",
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                if (!taiKhoan.TrangThai)
                {
                    MessageBox.Show("Tài khoản đã bị khóa!");
                    return;
                }

                MessageBox.Show(
                     $"Đăng nhập thành công! Xin chào {taiKhoan.TenTaiKhoan}.",
                     "Thông báo",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Information
                );

                this.Hide();

                using (var mainForm = new frm_TrangChu(taiKhoan))
                {
                    mainForm.ShowDialog();
                }

                txtMatKhau.Clear();
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Đăng nhập thất bại: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnTaoTaiKhoan_Click(object sender, EventArgs e)
        {
            using (var form = new frm_DangKy())
            {
                form.ShowDialog();
            }
        }

        private void txtMatKhau_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
