using System.Data.Entity;

namespace prj2.Models
{
    public class CuahangDbContext : DbContext
    {
        // Kết nối tới CSDL (trùng với Web.config)
        public CuahangDbContext() : base("CuaHangGiayTheThao")
        {
        }

        public DbSet<NguoiDung> NguoiDung { get; set; }
    }
}
