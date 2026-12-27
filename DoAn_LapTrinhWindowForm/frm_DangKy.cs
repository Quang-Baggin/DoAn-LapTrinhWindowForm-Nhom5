using DoAn_LapTrinhWindowForm.BLL;
using DoAn_LapTrinhWindowForm.DAL.models;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DoAn_LapTrinhWindowForm.UI
{
    public partial class frm_DangKy : Form
    {
        private readonly TaiKhoanBLL bll = new TaiKhoanBLL();

        public frm_DangKy()
        {
            InitializeComponent();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            try
            {
                string tenTK = txtTenTK.Text.Trim();
                string matKhau = txtMatKhau.Text;
                string nhapLai = txtNhapLaiMatKhau.Text;

                if (string.IsNullOrWhiteSpace(tenTK))
                {
                    MessageBox.Show("Vui lòng nhập tên tài khoản!");
                    txtTenTK.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(matKhau))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu!");
                    txtMatKhau.Focus();
                    return;
                }

                if (matKhau != nhapLai)
                {
                    MessageBox.Show("Mật khẩu nhập lại không khớp!");
                    txtNhapLaiMatKhau.Clear();
                    txtNhapLaiMatKhau.Focus();
                    return;
                }

                TaiKhoan tk = new TaiKhoan
                {
                    TenTaiKhoan = tenTK,
                    MatKhau = matKhau,

                    // Tạm cấp Admin để kiểm thử
                    PhanQuyen = "KhachHang",

                    SoDu = 0,
                    TrangThai = true
                };

                bll.Add(tk);

                MessageBox.Show(
                    "Tạo tài khoản thành công!\nQuyền: KhachHang\nSố dư: 0đ",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi đăng ký",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frm_DangKy_Load(object sender, EventArgs e)
        {

        }
    }
}
