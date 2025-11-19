using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
   using System.IO;
using System.Windows.Forms;

namespace _123
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private int stt = 0;

        private void btnthem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra trống
            if (string.IsNullOrWhiteSpace(txthoten.Text) ||
                string.IsNullOrWhiteSpace(txtvan.Text) ||
                string.IsNullOrWhiteSpace(txttoan.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!",
                                "Thiếu dữ liệu",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra định dạng điểm
            double diemVan, diemToan;
            if (!double.TryParse(txtvan.Text, out diemVan) ||
                !double.TryParse(txttoan.Text, out diemToan))
            {
                MessageBox.Show("Điểm phải là số!", "Lỗi nhập liệu",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Kiểm tra giới hạn 0–10
            if (diemVan < 0 || diemVan > 10 || diemToan < 0 || diemToan > 10)
            {
                MessageBox.Show("Điểm phải nằm trong khoảng 0 đến 10!",
                                "Lỗi nhập liệu",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            // 4. Tạo và thêm học sinh
            HocSinh hs = new HocSinh(txthoten.Text, diemVan, diemToan);
            stt++;
            dgvHocSinh.Rows.Add(stt, hs.HoTen, hs.DiemVan, hs.DiemToan, hs.DiemTB);

            // 5. Xóa dữ liệu nhập
            txthoten.Clear();
            txtvan.Clear();
            txttoan.Clear();
        }

  


private void btnluu_Click(object sender, EventArgs e)
{
    if (dgvHocSinh.Rows.Count == 0)
    {
        MessageBox.Show("Chưa có dữ liệu để lưu!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    using (SaveFileDialog sfd = new SaveFileDialog())
    {
        sfd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
        sfd.FileName = "DanhSachHocSinh.txt";

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    // Ghi dữ liệu
                    foreach (DataGridViewRow row in dgvHocSinh.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            // Nối tất cả các cột bằng tab tự động
                            string line = string.Join("\t", row.Cells
                                                            .Cast<DataGridViewCell>()
                                                            .Select(c => c.Value));
                            sw.WriteLine(line);
                        }
                    }

                }
                MessageBox.Show("Đã lưu dữ liệu TXT thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}


    private void btnLoad_Click(object sender, EventArgs e)
{
    using (OpenFileDialog ofd = new OpenFileDialog())
    {
        ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
        ofd.Title = "Chọn file dữ liệu";

        if (ofd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                string[] lines = File.ReadAllLines(ofd.FileName);

                if (lines.Length == 0)
                {
                    MessageBox.Show("File trống!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dgvHocSinh.Rows.Clear(); // Xóa dữ liệu cũ

                // Bỏ dòng đầu (header)
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];
                    string[] cells = line.Split('\t'); // tách bằng tab

                    // Kiểm tra số cột trùng với DataGridView
                    if (cells.Length == dgvHocSinh.Columns.Count)
                    {
                        dgvHocSinh.Rows.Add(cells);
                    }
                }
                MessageBox.Show("Đã load dữ liệu thành công!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load file: " + ex.Message, "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }


}

    private void btnTimKiem_Click(object sender, EventArgs e)
    {
        string keyword = txtTimKiem.Text.Trim().ToLower();

        if (keyword == "")
        {
            MessageBox.Show("Vui lòng nhập tên để tìm!");
            return;
        }

        bool found = false;

        foreach (DataGridViewRow row in dgvHocSinh.Rows)
        {
            if (row.Cells["hoten"].Value != null)
            {
                string name = row.Cells["hoten"].Value.ToString().ToLower();

                if (name.Contains(keyword))
                {
                    row.Selected = true;
                    dgvHocSinh.FirstDisplayedScrollingRowIndex = row.Index;
                    found = true;
                    break;
                }
            }
        }

        if (!found)
        {
            MessageBox.Show("Không tìm thấy!");
        }
    }

    private void txtTimKiem_TextChanged(object sender, EventArgs e)
    {
        btnTimKiem.Enabled = txtTimKiem.Text.Trim().Length > 0;
    }





    }}

