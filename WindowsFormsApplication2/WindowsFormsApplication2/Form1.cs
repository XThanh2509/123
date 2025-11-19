using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void HienThiDanhSach()
        {
            listBox1.Items.Clear();

            int n;
            if (!int.TryParse(tb1.Text, out n) || n <= 0)
            {
                return;
            }

            if (rb3.Checked)
            {
                for (int i = 1; i <= n; i++)
                    listBox1.Items.Add(i);
            }
            else if (rb1.Checked)
            {
                for (int i = 2; i <= n; i += 2)
                    listBox1.Items.Add(i);
            }
            else if (rb2.Checked)
            {
                for (int i = 1; i <= n; i += 2)
                    listBox1.Items.Add(i);
            }
        }



        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            HienThiDanhSach();
        }

        private void rb2_CheckedChanged(object sender, EventArgs e)
        {
            HienThiDanhSach();
        }

        private void rb1_CheckedChanged(object sender, EventArgs e)
        {
            HienThiDanhSach();
        }
    }
}
