using Data.Models;
using System.Collections.Generic;
using Repository;

namespace Service
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository; // Khai báo repository

        public AccountService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public IEnumerable<AccountModel> GetAllAccounts()
        {
            return _accountRepository.GetAll();
        }


        // Hàm đăng nhập, nhận username và password, trả về AccountModel nếu đúng, null nếu sai
        public AccountModel? Login(string username, string password)
        {
            // Gọi repository để kiểm tra tài khoản
            return _accountRepository.Login(username, password);
        }

        // Hàm đăng ký tài khoản mới với đầy đủ thông tin
      public AccountModel? Register(string username, string email, string password, string fullName, string? phone = null, string? address = null, string? gender = null)
{
    if (_accountRepository.GetAll().Any(a => a.Username == username))
    {
        Console.WriteLine("Tên đăng nhập đã tồn tại");
        return null;
    }

    if (_accountRepository.GetAll().Any(a => a.Email == email))
    {
        Console.WriteLine("Email đã tồn tại");
        return null;
    }

    // ... kiểm tra khác

    return _accountRepository.Register(username, email, password, fullName, phone, address, gender);
}
    }
}