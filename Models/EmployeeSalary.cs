using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalaryManagement.Models
{
    public class EmployeeSalary
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên nhân viên")]
        [Display(Name = "Họ và Tên")]
        public string FullName { get; set; }

        [Required]
        [Column(TypeName = "decimal(12, 2)")]
        [Display(Name = "Lương cơ bản")]
        public decimal BaseSalary { get; set; }

        [Column(TypeName = "decimal(12, 2)")]
        [Display(Name = "Tiền thưởng")]
        public decimal Bonus { get; set; }

        // 1. TỰ ĐỘNG TÍNH KHẤU TRỪ BHXH (CHẶN TRẦN 46.8 TRIỆU)
        [Column(TypeName = "decimal(12, 2)")]
        [Display(Name = "Khấu trừ BHXH")]
        public decimal SocialInsurance
        {
            get
            {
                // Mức trần đóng BHXH hiện hành là 46,800,000 VNĐ (20 lần lương cơ sở)
                decimal luongDongBHXH = BaseSalary > 46800000m ? 46800000m : BaseSalary;

                // Trích 10.5% từ lương người lao động (8% BHXH + 1.5% BHYT + 1% BHTN)
                return luongDongBHXH * 0.105m;
            }
            set { } // Set trống để Entity Framework không bắt lỗi khi binding dữ liệu
        }

        // 2. TỰ ĐỘNG TÍNH THUẾ TNCN THEO BIỂU THUẾ LŨY TIẾN 7 BẬC
        [Column(TypeName = "decimal(12, 2)")]
        [Display(Name = "Thuế TNCN")]
        public decimal PersonalIncomeTax
        {
            get
            {
                // Thu nhập chịu thuế = Lương + Thưởng - BHXH
                decimal thuNhapChiuThue = BaseSalary + Bonus - SocialInsurance;

                // Thu nhập tính thuế = Thu nhập chịu thuế - Giảm trừ bản thân (11 triệu)
                decimal thuNhapTinhThue = thuNhapChiuThue - 11000000m;

                // Nếu thu nhập sau giảm trừ nhỏ hơn hoặc bằng 0 thì không cần nộp thuế
                if (thuNhapTinhThue <= 0) return 0m;

                // Áp dụng phương pháp tính nhanh biểu thuế lũy tiến từng phần của Việt Nam
                if (thuNhapTinhThue <= 5000000m)
                {
                    return thuNhapTinhThue * 0.05m; // Bậc 1: Đến 5 triệu (Thuế 5%)
                }
                else if (thuNhapTinhThue <= 10000000m)
                {
                    return (thuNhapTinhThue * 0.10m) - 250000m; // Bậc 2: Trên 5tr đến 10tr (Thuế 10%)
                }
                else if (thuNhapTinhThue <= 18000000m)
                {
                    return (thuNhapTinhThue * 0.15m) - 750000m; // Bậc 3: Trên 10tr đến 18tr (Thuế 15%)
                }
                else if (thuNhapTinhThue <= 32000000m)
                {
                    return (thuNhapTinhThue * 0.20m) - 1650000m; // Bậc 4: Trên 18tr đến 32tr (Thuế 20%)
                }
                else if (thuNhapTinhThue <= 52000000m)
                {
                    return (thuNhapTinhThue * 0.25m) - 3250000m; // Bậc 5: Trên 32tr đến 52tr (Thuế 25%)
                }
                else if (thuNhapTinhThue <= 80000000m)
                {
                    return (thuNhapTinhThue * 0.30m) - 5850000m; // Bậc 6: Trên 52tr đến 80tr (Thuế 30%)
                }
                else
                {
                    return (thuNhapTinhThue * 0.35m) - 9850000m; // Bậc 7: Trên 80tr (Thuế 35%)
                }
            }
            set { }
        }

        // 3. TỰ ĐỘNG TÍNH THỰC LÃNH (NET INCOME)
        [Display(Name = "Thực lãnh")]
        public decimal NetIncome => BaseSalary + Bonus - SocialInsurance - PersonalIncomeTax;
    }
}