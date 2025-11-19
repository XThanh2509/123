using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
       

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void b1_Click(object sender, EventArgs e)
        {
            double diem;

            // Kiểm tra ô nhập rỗng
            if (string.IsNullOrWhiteSpace(t1.Text))
            {
                MessageBox.Show("Vui lòng nhập điểm!");
                return;
            }

            // Kiểm tra có phải số không
            if (!double.TryParse(t1.Text, out diem))
            {
                MessageBox.Show("Giá trị nhập phải là số!");
                return;
            }

            // Kiểm tra điểm có nằm trong khoảng 0–10 không
            if (diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải nằm trong khoảng 0 đến 10!");
                return;
            }

            // Phân loại theo điểm
            if (diem >= 8)
                cc1.Text = "Giỏi";
            else if (diem >= 6.5)
                cc1.Text = "Khá";
            else if (diem >= 5)
                cc1.Text = "Trung bình";
            else
                cc1.Text = "Yếu";
        }
        }

      
      
    
}
