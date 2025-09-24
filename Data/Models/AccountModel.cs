using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Data.Models
{
    [Table("Account")] // ánh xạ tới bảng Account trong database
    public class AccountModel
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        [Required] // không được để trống
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập phải từ 3-50 ký tự")]
        [Column("Username")]
        public string? Username { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        [Column("Email")]
        public string? Email { get; set; }

        [Column("PasswordHash")]
        public byte[]? PasswordHash { get; set; } // Lưu trữ mật khẩu


        [Required]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên phải từ 2-100 ký tự")]
        [Column("FullName")]
        public string? FullName { get; set; }

        [StringLength(15)]
        [Column("Phone")]
        public string? Phone { get; set; }

        [StringLength(255)]
        [Column("Address")]
        public string? Address { get; set; }

        [StringLength(10)]
        [Column("Gender")]
        public string? Gender { get; set; }

        [Required]
        [StringLength(20)]
        [Column("Role")]
        public string Role { get; set; } = "User"; // Vai trò mặc định là "User"

        [Column("IsActive")]
        public bool IsActive { get; set; } = true; // Trạng thái kích hoạt, mặc định là true
        
        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; } = DateTime.Now; // Ngày tạo, mặc định là thời điểm hiện tại
        
        [Column("UpdatedDate")]
        public DateTime? UpdatedDate { get; set; } // Ngày cập nhật

    }
}

