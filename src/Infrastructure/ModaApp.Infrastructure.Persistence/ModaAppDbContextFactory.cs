using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ModaApp.Infrastructure.Persistence;

/// <summary>
/// طراحی زمان EF؛ برای افزودن migration بدون اجرای برنامه (اتوکاسل پروکسی روی کلاس‌های sealed خطا می‌دهد).
/// </summary>
public sealed class ModaAppDbContextFactory : IDesignTimeDbContextFactory<ModaAppDbContext>
{
    public ModaAppDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<ModaAppDbContext>();
        builder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ModaAppDesign;Trusted_Connection=True;TrustServerCertificate=true;");
        return new ModaAppDbContext(builder.Options);
    }
}
