using Bai02_QuanLyKhoa.Models;
using Microsoft.EntityFrameworkCore;

namespace Bai02_QuanLyKhoa.Data
{
    public class QuanLyKhoaDbContext : DbContext
    {
        public DbSet<Khoa> Khoas { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=localhost\SQLEXPRESS;Database=QuanLyKhoaDB;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }
    }
}