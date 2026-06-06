using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalaryManagement.Data;
using SalaryManagement.Models;
using Microsoft.AspNetCore.Http; // Đảm bảo có thư viện này để dùng được Session

namespace SalaryManagement.Controllers
{
    public class EmployeeSalariesController : Controller
    {
        private readonly AppDbContext _context;

        public EmployeeSalariesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Hiển thị danh sách (Read)
        public async Task<IActionResult> Index()
        {
            // 🔒 KIỂM TRA BẢO MẬT: Nếu chưa đăng nhập, bắt quay về trang Login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("IsLoggedIn")))
            {
                return RedirectToAction("Login", "Home");
            }

            return View(await _context.EmployeeSalaries.ToListAsync());
        }

        // GET: Thêm mới (Create)
        public IActionResult Create()
        {
            // 🔒 KIỂM TRA BẢO MẬT: Nếu chưa đăng nhập, bắt quay về trang Login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("IsLoggedIn")))
            {
                return RedirectToAction("Login", "Home");
            }

            return View();
        }

        // POST: Xử lý Thêm mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeSalary employeeSalary)
        {
            // 🔒 KIỂM TRA BẢO MẬT: Nếu chưa đăng nhập, bắt quay về trang Login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("IsLoggedIn")))
            {
                return RedirectToAction("Login", "Home");
            }

            if (ModelState.IsValid)
            {
                _context.Add(employeeSalary);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(employeeSalary);
        }

        // GET: Cập nhật (Update)
        public async Task<IActionResult> Edit(int? id)
        {
            // 🔒 KIỂM TRA BẢO MẬT: Nếu chưa đăng nhập, bắt quay về trang Login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("IsLoggedIn")))
            {
                return RedirectToAction("Login", "Home");
            }

            if (id == null) return NotFound();

            var employee = await _context.EmployeeSalaries.FindAsync(id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        // POST: Xử lý Cập nhật
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeSalary employeeSalary)
        {
            // 🔒 KIỂM TRA BẢO MẬT: Nếu chưa đăng nhập, bắt quay về trang Login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("IsLoggedIn")))
            {
                return RedirectToAction("Login", "Home");
            }

            if (id != employeeSalary.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(employeeSalary);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(employeeSalary);
        }

        // GET: Xóa (Delete)
        public async Task<IActionResult> Delete(int? id)
        {
            // 🔒 KIỂM TRA BẢO MẬT: Nếu chưa đăng nhập, bắt quay về trang Login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("IsLoggedIn")))
            {
                return RedirectToAction("Login", "Home");
            }

            if (id == null) return NotFound();

            var employee = await _context.EmployeeSalaries.FirstOrDefaultAsync(m => m.Id == id);
            if (employee == null) return NotFound();

            return View(employee);
        }

        // POST: Xử lý Xóa
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // 🔒 KIỂM TRA BẢO MẬT: Nếu chưa đăng nhập, bắt quay về trang Login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("IsLoggedIn")))
            {
                return RedirectToAction("Login", "Home");
            }

            var employee = await _context.EmployeeSalaries.FindAsync(id);
            if (employee != null)
            {
                _context.EmployeeSalaries.Remove(employee);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}