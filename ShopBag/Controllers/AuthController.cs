using Microsoft.AspNetCore.Mvc;
using Service;
using ShopBag.Models; // Để dùng LoginViewModel


namespace ShopBag.Controllers
{
    public class AuthController : Controller
    {
        // Khai báo service
        private readonly IAccountService _accountService;

        // Khởi tạo với service thông qua Dependency Injection
        public AuthController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        // Hiển thị form đăng ký
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Xử lý đăng ký
        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);


            // Gọi service để đăng ký tài khoản mới
            var account = _accountService.Register(
                model.Username,
                model.Email,
                model.Password,
                model.FullName,
                model.Phone,
                model.Address,
                model.Gender
            );
            if (account == null)
            {
                ModelState.AddModelError("", "Đăng ký thất bại. Vui lòng thử lại.");
                return View(model);
            }
            // Đăng ký thành công, chuyển hướng sang trang đăng nhập
            return RedirectToAction("Login");
        }

        // Hiển thị form đăng nhập
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Xử lý đăng nhập
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) // Nếu dữ liệu không hợp lệ, trả về lại form với thông báo lỗi
            {
                return View(model);
            }

            var account = _accountService.Login(model.Username, model.Password); // Gọi service để kiểm tra tài khoản

            if (account == null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng!");
                return View(model);
            }

            // Đăng nhập thành công, chuyển hướng (ví dụ về trang chủ)
            return RedirectToAction("Index", "Home");
        }
    }
}