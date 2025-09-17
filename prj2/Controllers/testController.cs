using System;
using System.Web.Mvc;
using MySql.Data.MySqlClient;

namespace prj2.Controllers
{
    public class TestController : Controller
    {
        public ActionResult CheckDB()
        {
            string connStr = "server=localhost;port=3306;database=CuaHangGiayTheThao;uid=root;pwd=;";
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    ViewBag.Message = "✅ Kết nối MySQL thành công!";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "❌ Kết nối MySQL thất bại: " + ex.Message;
            }
            return View();
        }
    }
}
