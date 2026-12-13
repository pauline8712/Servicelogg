using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Servicelogg.Api.Domain;

namespace Servicelogg.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser>(options)
{
    public DbSet<Rutt> Rutter => Set<Rutt>();
    public DbSet<Fartyg> Fartygen => Set<Fartyg>();
    public DbSet<Terminal> Terminaler => Set<Terminal>();
    public DbSet<Avgang> Avgangar => Set<Avgang>();
    public DbSet<Problem> Problemen => Set<Problem>();
    public DbSet<Overlamning> Overlamningar => Set<Overlamning>();
    public DbSet<Passagerarmeddelande> Passagerarmeddelanden => Set<Passagerarmeddelande>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Problem>(e =>
        {
            e.Property(p => p.Kategori).HasConversion<string>();
            e.Property(p => p.Svarighetsgrad).HasConversion<string>();
            e.Property(p => p.Status).HasConversion<string>();
            e.HasOne<Fartyg>().WithMany().HasForeignKey(p => p.FartygId);
            e.HasOne<Terminal>().WithMany().HasForeignKey(p => p.TerminalId);
            e.HasOne<AppUser>().WithMany().HasForeignKey(p => p.SkapadAvId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<AppUser>().WithMany().HasForeignKey(p => p.AndradAvId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<AppUser>().WithMany().HasForeignKey(p => p.StangdAvId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<AppUser>().WithMany().HasForeignKey(p => p.TilldeladId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Passagerarmeddelande>().Property(m => m.Text).HasMaxLength(200);
    }
}
