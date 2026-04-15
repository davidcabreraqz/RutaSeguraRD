using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RutaSeguraRD.Models;

namespace RutaSeguraRD.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<SafetyTip> SafetyTips { get; set; } = default!;
    public DbSet<AccidentReport> AccidentReports { get; set; } = default!;
}
