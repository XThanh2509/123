using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace maytinh2
{
    public partial class Form1 : Form
    {
        // Khai báo các hằng số cho các phép tính
        const int PHEP_CONG = 1, PHEP_TRU = 2, PHEP_NHAN = 3, PHEP_CHIA = 4;
        // Biến phép tính, lưu lại phép tính người dùng vừa bấm
        int pt = 0; // Mặc định là không có phép tính
        // Hai biến so_hang1 và so_hang2 để lưu lại 2 số hạng khi thực hiện phép tính.
        // Kiểu double vì cho phép tính toán trên số thực
        double sh1, sh4;
        bool nhapSoMoi = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void button5_Click(object sender, EventArgs e)
        {
           
            if (kq.Text == "0")
                kq.Text = "5";
            else
                kq.Text += "5";
        }

        private void button8_Click(object sender, EventArgs e)
        {
       
            if (kq.Text == "0")
                kq.Text = "8";
            else
                kq.Text += "8";
        }

        private void button17_Click(object sender, EventArgs e)
        {

        }

        private void bg_Click(object sender, EventArgs e)
        {

        }

        private void s0_Click(object sender, EventArgs e)
        {
         
            if (kq.Text == "0")
                kq.Text = "0";
            else
                kq.Text += "0";
        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void ca_Click(object sender, EventArgs e)
        {

        }

        private void s9_Click(object sender, EventArgs e)
        {
   
            if (kq.Text == "0")
                kq.Text = "9";
            else
                kq.Text += "9";
        }

        private void s7_Click(object sender, EventArgs e)
        {
        
        if (kq.Text == "0")
            kq.Text = "7";
        else
            kq.Text += "7";
        }

        private void nn_Click(object sender, EventArgs e)
        {
            
        }

        private void s6_Click(object sender, EventArgs e)
        {
           
            if (kq.Text == "0")
                kq.Text = "6";
            else
                kq.Text += "6";
        }

        private void s4_Click(object sender, EventArgs e)
        {
          
            if (kq.Text == "0")
                kq.Text = "4";
            else
                kq.Text += "4";
        }

        private void s3_Click(object sender, EventArgs e)
        {
           
            if (kq.Text == "0")
                kq.Text = "3";
            else
                kq.Text += "3";
        }

        private void s2_Click(object sender, EventArgs e)
        {
           
            if (kq.Text == "0")
                kq.Text = "2";
            else
                kq.Text += "2";
        }

        private void s1_Click(object sender, EventArgs e)
        {
            if (kq.Text == "0" || nhapSoMoi)
            {
                // Nếu đang là 0 hoặc cần nhập số mới thì ghi giá trị mới
                kq.Text = "1";
                nhapSoMoi = false; // Đã xóa giá trị cũ, nên không cần bật nhập số mới nữa
            }
            else
            {
                // Ngược lại thì cộng dồn
                kq.Text += "1";
            }
        }

        private void tr_Click(object sender, EventArgs e)
        {

        }

        private void cg_Click(object sender, EventArgs e)
        {
            // Lưu vết rằng phép cộng vừa được chọn
            pt = PHEP_CONG;

            // Lưu số hiện tại trong ô kết quả vào số hạng 1
            sh1 = Double.Parse(kq.Text);

            // Bật cờ nhập số mới (để khi người dùng gõ tiếp, textbox sẽ xóa giá trị cũ)
            nhapSoMoi = true;
        }

        private void ce_Click(object sender, EventArgs e)
        {

        }

        private void c_Click(object sender, EventArgs e)
        {

        }

        private void del_Click(object sender, EventArgs e)
        {

        }
    }
}
