using AssetTrack.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace AssetTrack.Api.Data;
public class AssetDbContext(DbContextOptions<AssetDbContext> options) : DbContext(options) {
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetAssignment> Assignments => Set<AssetAssignment>();
    protected override void OnModelCreating(ModelBuilder model) {
        model.Entity<Employee>().HasIndex(x => x.Email).IsUnique();
        model.Entity<Asset>().HasIndex(x => x.AssetTag).IsUnique();
        model.Entity<AssetAssignment>().HasOne(x => x.Asset).WithMany().HasForeignKey(x => x.AssetId);
        model.Entity<AssetAssignment>().HasOne(x => x.Employee).WithMany().HasForeignKey(x => x.EmployeeId);
    }
}
