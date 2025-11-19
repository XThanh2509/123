using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace haha
{
    public partial class Form1 : Form
    {
        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("STT", "STT");
             dataGridView1.Columns.Add("HoTen","Họ Tên");
               dataGridView1.Columns.Add("diemvan","Điểm Văn");
                   dataGridView1.Columns.Add("diemtoan","Điểm Toán");
                   dataGridView1.Columns.Add("diemtrungbinh", "Điểm Trung Bình");
          
        }
        public Form1()
        {

            InitializeComponent();
        }

        private void txtHoTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            int stt = 1;

private void btnThem_Click(object sender, EventArgs e)
{
    if (double.TryParse(txtVan.Text, out double diemvan) &&
        double.TryParse(txtToan.Text, out double diemtoan))
    {
        HocSinh hs = new HocSinh
        {
            HoTen = txtHoTen.Text,
            DiemVan = diemvan,
            DiemToan = diemtoan
        };

        dgvHocSinh.Rows.Add(stt++, hs.HoTen, hs.DiemVan, hs.DiemToan, hs.DiemTrungBinh);

        txtHoTen.Clear();
        txtDiemVan.Clear();
        txtDiemToan.Clear();
        txtHoTen.Focus();
    }
    else
    {
        MessageBox.Show("Vui lòng nhập đúng định dạng điểm.");
    }
}

        private void btnluu_Click(object sender, EventArgs e)
        {
            private void btnLuu_Click(object sender, EventArgs e)
{
    using (SaveFileDialog sfd = new SaveFileDialog())
    {
        sfd.Filter = "Text file (*.txt)|*.txt|CSV file (*.csv)|*.csv";
        sfd.Title = "Chọn nơi lưu danh sách học sinh";

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            using (StreamWriter writer = new StreamWriter(sfd.FileName))
            {
                writer.WriteLine("STT,Họ tên,Điểm Văn,Điểm Toán,Điểm TB");

                foreach (DataGridViewRow row in dgvHocSinh.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string stt = row.Cells[0].Value?.ToString();
                        string hoTen = row.Cells[1].Value?.ToString();
                        string diemVan = row.Cells[2].Value?.ToString();
                        string diemToan = row.Cells[3].Value?.ToString();
                        string dtb = row.Cells[4].Value?.ToString();

                        writer.WriteLine($"{stt},{hoTen},{diemVan},{diemToan},{dtb}");
                    }
                }
            }

            MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

        }

        }
    }
}
