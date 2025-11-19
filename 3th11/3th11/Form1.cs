using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3th11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void n_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void n1_Click(object sender, EventArgs e)
        {
            int n;
if(int. TryParse(tb.Text, out n))
{
    lb1.Items.Clear();
    lb2.Items.Clear();
    lb3.Items.Clear();

    for (int i = 1; i <= n; i++)
    {
        lb1.Items.Add(i);
        if (i % 2 == 0)
            lb3.Items.Add(i);
        else
            lb2.Items.Add(i);
    }
}
else
{
    MessageBox.Show("Vui lòng nhập một số nguyên hợp lệ!");
}



        }
    }
}
