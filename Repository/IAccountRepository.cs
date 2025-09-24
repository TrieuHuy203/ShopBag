// IAccountRepository là interface, chỉ định nghĩa các hàm (chức năng) mà repository phải có, nhưng không viết code thực hiện.
//AccountRepository là class, thực hiện (implement) các hàm đó, viết code cụ thể để truy xuất dữ liệu

using Data.Models;
using System.Collections.Generic;



namespace Repository
{
    public interface IAccountRepository
    {
        IEnumerable<AccountModel> GetAll(); // Lấy tất cả tài khoản
        AccountModel? Login(string username, string password); // Đăng nhập với username và password
          // đăng ký tài khoản mới
        AccountModel? Register(string username, string email, string password, string fullName, string? phone = null, string? address = null, string? gender = null);

}
}