using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _123
{
        public class HocSinh
        {
            // Thuộc tính
            public string HoTen { get; set; }
            public double DiemVan { get; set; }
            public double DiemToan { get; set; }

            // Thuộc tính chỉ đọc: điểm trung bình
            public double DiemTB
            {
                get { return (DiemVan + DiemToan) / 2; }
            }

            // Hàm tạo
            public HocSinh(string hoTen, double diemVan, double diemToan)
            {
                HoTen = hoTen;
                DiemVan = diemVan;
                DiemToan = diemToan;
            }
        }
    }


