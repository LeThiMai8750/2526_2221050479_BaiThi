using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace _2526_2221050479_BaiThi
{
    public class SanPham
    {
        public string MaSanPham { get; set; }
        public string TenSanPham {get; set; }
        [ForeignKey("MaNCC")]
        public NhaCungCap? NhaCungCap { get; set;}
    }
}