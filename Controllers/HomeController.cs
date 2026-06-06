using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // ✨ BẮT BUỘC PHẢI CÓ dòng này để sử dụng được HttpContext.Session
using System.Collections.Generic;

namespace SalaryManagement.Controllers
{
    public class HomeController : Controller
    {
        // 1. Hiển thị Trang chủ (Giới thiệu thành viên & Phân công công việc)
        [HttpGet]
        public IActionResult Index()
        {
            // 🔒 BẢO MẬT: Nếu chưa đăng nhập thành công, không cho xem thông tin nhóm, đá về trang Login luôn
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("IsLoggedIn")))
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        // 2. Hiển thị trang Đăng nhập
        [HttpGet]
        public IActionResult Login()
        {
            // Nếu đã đăng nhập rồi mà cố quay lại trang Login thì cho thẳng vào Trang chủ
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("IsLoggedIn")))
            {
                return RedirectToAction("Index");
            }

            return View();
        }

        // 3. Xử lý logic khi bấm nút Đăng nhập (Cho phép nhiều người đăng nhập)
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // 🛠️ DANH SÁCH TÀI KHOẢN CỦA CÁC THÀNH VIÊN TRONG NHÓM:
            var userList = new Dictionary<string, string>
            {
                { "Trần Bảo Khánh", "020925" },  // Tài khoản của bạn
                { "Trần Ngọc Khánh", "020925" },  // Tài khoản thành viên khác
                { "Phan Kim Ngân", "220825" },    // Tài khoản thành viên khác
                { "Teacher", "251282" }          // Tài khoản để thầy/cô chấm bài
            };

            // Kiểm tra: Nếu Tên đăng nhập có trong danh sách VÀ Mật khẩu trùng khớp
            if (userList.ContainsKey(username) && userList[username] == password)
            {
                // Đăng nhập đúng -> Lưu trạng thái vào Session để đánh dấu đã vào hệ thống
                HttpContext.Session.SetString("IsLoggedIn", "true");

                // Lưu thêm tên người vừa đăng nhập để có thể hiển thị lời chào "Xin chào..." trên giao diện
                HttpContext.Session.SetString("Username", username);

                // 🔄 ĐÃ SỬA CHỖ NÀY: Đăng nhập thành công sẽ đưa về Trang chủ (Index) giới thiệu nhóm trước!
                return RedirectToAction("Index", "Home");
            }

            // Đăng nhập sai -> Trả về thông báo lỗi
            TempData["ErrorMessage"] = "Tài khoản hoặc mật khẩu không chính xác!";
            return RedirectToAction("Login");
        }

        // 4. Chức năng Đăng xuất
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Xóa sạch trạng thái đăng nhập khỏi hệ thống
            return RedirectToAction("Login");
        }
    }
}