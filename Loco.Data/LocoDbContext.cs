
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Loco.Data.Models.Locomotives;
using Loco.Data.Models.Work;
using Loco.Data.Models.Fueling;
using Loco.Data.Models.History;

namespace Loco.Data
{
    public class LocoDbContext : IdentityDbContext
    {
        public LocoDbContext(DbContextOptions<LocoDbContext> options) : base(options) {}
        public DbSet<Locomotive> Locomotives { get; set; } = null!;
        public DbSet<ShiftWork> ShiftWorks { get; set; } = null!;
        public DbSet<Fuel> Fuels { get; set; } = null!;
        public DbSet<LocomotiveHistory> LocomotiveHistories { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);
            b.Entity<ShiftWork>().HasOne(x=>x.Locomotive).WithMany(l=>l.ShiftWorks).HasForeignKey(x=>x.LocoId).OnDelete(DeleteBehavior.Restrict);
            b.Entity<Fuel>().HasOne(x=>x.Locomotive).WithMany(l=>l.Fuels).HasForeignKey(x=>x.LocoId).OnDelete(DeleteBehavior.Restrict);
            b.Entity<LocomotiveHistory>().HasOne(x=>x.Locomotive).WithMany(l=>l.History).HasForeignKey(x=>x.LocomotiveId).OnDelete(DeleteBehavior.Cascade);
            b.Entity<Locomotive>().Property(x=>x.CreatedAtUtc).HasColumnType("datetime2");
            b.Entity<Locomotive>().Property(x=>x.LastModifiedAtUtc).HasColumnType("datetime2");
            b.Entity<ShiftWork>().Property(x=>x.DateUtc).HasColumnType("datetime2");
            b.Entity<ShiftWork>().Property(x=>x.CreatedAtUtc).HasColumnType("datetime2");
            b.Entity<Fuel>().Property(x=>x.DateUtc).HasColumnType("datetime2");
            b.Entity<Fuel>().Property(x=>x.CreatedAtUtc).HasColumnType("datetime2");
            b.Entity<LocomotiveHistory>().Property(x=>x.ActionAtUtc).HasColumnType("datetime2");
        }
    }
}
