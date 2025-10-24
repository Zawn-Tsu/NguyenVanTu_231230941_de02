using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NguyenVanTu_231230941_de02.Models
{
    [Table("NvtCatalog")]
    public class NvtCatalog
    {
        [Key]
        public int hvtId { get; set; }

        [Required(ErrorMessage = "Tên không được để trống")]
        [Display(Name = "Tên sản phẩm")]
        public string hvtCateName { get; set; }
        [Display(Name = "Giá sản phẩm")]
        [Range(100, 5000, ErrorMessage = "Giá phải từ 100 đến 5000")]
        public decimal hvtCatePrice { get; set; }
        [Display(Name = "Số lượng sarn phẩm")]
        [Range(0, 9999, ErrorMessage = "Số lượng phải >= 0")]
        public int hvtCateQty { get; set; }

        [Display(Name = "Ảnh sản phẩm")]
        [Required]
        [RegularExpression(@".*\.(jpg|png|gif|tiff)$", ErrorMessage = "Ảnh phải có đuôi .jpg, .png, .gif hoặc .tiff")]
        public string hvtPicture { get; set; }

        public bool hvtCateActive { get; set; } // true = Active, false = Non-Active
    }
}
