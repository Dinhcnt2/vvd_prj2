using System.Linq;
using System.Web.Mvc;
using prj2.Models;

namespace prj2.Controllers
{
    public class AccountController : Controller
    {
        private CuahangDbContext db = new CuahangDbContext();

        // GET: Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public ActionResult Login(string TenDangNhap, string MatKhau)
        {
            var user = db.NguoiDung
                         .FirstOrDefault(u => u.TenDangNhap == TenDangNhap && u.MatKhau == MatKhau);

            if (user != null)
            {
                Session["TenDangNhap"] = user.TenDangNhap;
                Session["VaiTro"] = user.VaiTro;
                return RedirectToAction("Index", "NguoiDung");
            }

            ViewBag.ThongBao = "Sai tên đăng nhập hoặc mật khẩu!";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
