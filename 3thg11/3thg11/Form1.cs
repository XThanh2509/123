using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3thg11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            int n;
            if (int.TryParse(tb1.Text, out n))
            {
                lb1.Items.Clear(); // xóa cũ trước khi thêm

                if (rb3.Checked) // Toàn bộ
                {
                    for (int i = 1; i <= n; i++)
                        lb1.Items.Add(i);
                }
                else if (rb1.Checked) // Chẵn
                {
                    for (int i = 1; i <= n; i++)
                        if (i % 2 == 0)
                            lb1.Items.Add(i);
                }
                else if (rb2.Checked) // Lẻ
                {
                    for (int i = 1; i <= n; i++)
                        if (i % 2 != 0)
                            lb1.Items.Add(i);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
            }
        },


       
