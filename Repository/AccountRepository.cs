using Data;
using Data.Models;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Repository
{
    // Triển khai interface IAccountRepository
    public class AccountRepository : IAccountRepository
    {
        // 1. Khai báo DbContext
        private readonly AppDbContext _context;

        // 2. Constructor nhận DbContext qua Dependency Injection
        public AccountRepository(AppDbContext context)
        {
            _context = context;
        }

        // 3. Lấy tất cả tài khoản từ database
        public IEnumerable<AccountModel> GetAll()
        {
            return _context.Accounts.ToList();
        }

        // method Đăng nhập: gọi hàm kiểm tra tài khoản
        public AccountModel? Login(string username, string password)
        {
            return FindByUsernameAndPassword(username, password);
        }

        // Tìm tài khoản theo username và password (so sánh password dạng hash)
        public AccountModel? FindByUsernameAndPassword(string username, string password)
        {
            byte[] passwordBytes = HashPassword(password);

            return _context.Accounts
                .FirstOrDefault(a => a.Username == username && a.PasswordHash != null && a.PasswordHash.SequenceEqual(passwordBytes));
        }

        //  Hàm mã hóa mật khẩu sử dụng SHA256
        public static byte[] HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        //  Đăng ký tài khoản mới với đầy đủ thông tin
        public AccountModel? Register(string username, string email, string password, string fullName, string? phone = null, string? address = null, string? gender = null)
        {
            // Kiểm tra username đã tồn tại chưa
            if (_context.Accounts.Any(a => a.Username == username))
                return null;

            var account = new AccountModel 
            {
                Username = username,
                Email = email,
                PasswordHash = HashPassword(password),
                FullName = fullName,
                Phone = phone,
                Address = address,
                Gender = gender,
                Role = "User",
                IsActive = true,
                CreatedDate = DateTime.Now
            };
            _context.Accounts.Add(account);
            _context.SaveChanges();
            return account;
        }
        



    }
}