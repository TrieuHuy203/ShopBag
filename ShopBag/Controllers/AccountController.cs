using Microsoft.AspNetCore.Mvc;
using Service;
namespace ShopBag.Controllers
{
    public class AccountController : Controller
    {
        // Khai báo service
        private readonly IAccountService _accountService;

        // Khởi tạo với service thông qua Dependency Injection
        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }


        // Action để hiển thị danh sách tài khoản
        public IActionResult ListAcc()
{
    var accounts = _accountService.GetAllAccounts();
    return View("listacc", accounts);
}
    }
}