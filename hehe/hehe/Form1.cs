using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hehe
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void s2_TextChanged(object sender, EventArgs e)
        {

        }

        private void s1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cộng_Click(object sender, EventArgs e)
        {
           
    //Kiểm tra dữ liệu
    if (s1.Text.Length == 0)
        MessageBox.Show("Chưa nhập số hạng 1");
    if (s2.Text.Length == 0)
        MessageBox.Show("Chưa nhập số hạng 2");

    //Lấy dữ liệu xuống
    int sh1, sh2, kq; //Khai báo biến
    sh1 = int.Parse(s1.Text); //Lấy và lưu xuống sh1
    sh2 = int.Parse(s2.Text); //Lấy và lưu xuống sh2
     
    //MessageBox.Show("SH1 là: " + sh1 + "; SH2 là: " + sh2); //Xuất thử
    kq = sh1 + sh2;
    ketquae.Text = (sh1 + sh2).ToString();
}

        private void button1_Click(object sender, EventArgs e)
        {
            //Kiểm tra dữ liệu
            if (s1.Text.Length == 0)
                MessageBox.Show("Chưa nhập số hạng 1");
            if (s2.Text.Length == 0)
                MessageBox.Show("Chưa nhập số hạng 2");

            //Lấy dữ liệu xuống
            int sh1, sh2, kq; //Khai báo biến
            sh1 = int.Parse(s1.Text); //Lấy và lưu xuống sh1
            sh2 = int.Parse(s2.Text); //Lấy và lưu xuống sh2

            //MessageBox.Show("SH1 là: " + sh1 + "; SH2 là: " + sh2); //Xuất thử
            kq = sh1 - sh2;
            ketquae.Text = (sh1 - sh2).ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Kiểm tra dữ liệu
            if (s1.Text.Length == 0)
                MessageBox.Show("Chưa nhập số hạng 1");
            if (s2.Text.Length == 0)
                MessageBox.Show("Chưa nhập số hạng 2");

            //Lấy dữ liệu xuống
            int sh1, sh2, kq; //Khai báo biến
            sh1 = int.Parse(s1.Text); //Lấy và lưu xuống sh1
            sh2 = int.Parse(s2.Text); //Lấy và lưu xuống sh2

            //MessageBox.Show("SH1 là: " + sh1 + "; SH2 là: " + sh2); //Xuất thử
            kq = sh1 / sh2;
            ketquae.Text = (sh1 / sh2).ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Kiểm tra dữ liệu
            if (s1.Text.Length == 0)
                MessageBox.Show("Chưa nhập số hạng 1");
            if (s2.Text.Length == 0)
                MessageBox.Show("Chưa nhập số hạng 2");

            //Lấy dữ liệu xuống
            int sh1, sh2, kq; //Khai báo biến
            sh1 = int.Parse(s1.Text); //Lấy và lưu xuống sh1
            sh2 = int.Parse(s2.Text); //Lấy và lưu xuống sh2

            //MessageBox.Show("SH1 là: " + sh1 + "; SH2 là: " + sh2); //Xuất thử
            kq = sh1 * sh2;
            ketquae.Text = (sh1 * sh2).ToString();
        }

        }
    }