using System;
using Microsoft.EntityFrameworkCore;

namespace WPF_SERVER.Data
{
    public class DatabaseInitializer
    {
        private readonly LibraryContext _context;

        public DatabaseInitializer(LibraryContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Kiểm tra và tạo database nếu chưa tồn tại.
        /// </summary>
        public string Initialize()
        {
            try
            {
                if (_context.Database.EnsureCreated())
                {
                    _context.Database.Migrate();
                    return "✅ Database chưa tồn tại. Đã tạo mới và cập nhật migration thành công.";
                }
                else
                {
                    return "📚 Database đã tồn tại.";
                }
            }
            catch (Exception ex)
            {
                return $"❌ Lỗi khi khởi tạo database: {ex.Message}";
            }
        }
    }
}
