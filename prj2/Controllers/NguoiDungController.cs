using System.Linq;
using System.Web.Mvc;
using prj2.Models;

namespace prj2.Controllers
{
    public class NguoiDungController : Controller
    {
        private CuahangDbContext db = new CuahangDbContext();

        public ActionResult Index()
        {
            // Bắt buộc phải đăng nhập
            if (Session["TenDangNhap"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var dsNguoiDung = db.NguoiDung.ToList();
            return View(dsNguoiDung);
        }
    }
}
