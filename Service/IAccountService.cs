using Data.Models;
using System.Collections.Generic;

namespace Service
{
    public interface IAccountService
    {
        IEnumerable<AccountModel> GetAllAccounts(); // Lấy tất cả tài khoản
        AccountModel? Login(string username, string password);// Hàm đăng nhập, nhận username và password, trả về AccountModel nếu đúng, null nếu sai

        // Đăng ký tài khoản mới với đầy đủ thông tin
        AccountModel? Register(string username, string email, string password, string fullName, string? phone = null, string? address = null, string? gender = null);
    }
}   