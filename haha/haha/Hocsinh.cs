using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace haha
{

    public class HocSinh
    {
        public string HoTen { get; set; }
        public double DiemVan { get; set; }
        public double DiemToan { get; set; }
        public double DiemTrungBinh => (DiemVan + DiemToan) / 2;
    }

    class Hocsinh
    {
    }
}
