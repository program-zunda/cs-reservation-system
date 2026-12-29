using Microsoft.EntityFrameworkCore;
using SalonReservation.Domain.Greetings;

namespace SalonReservation.Infrastructure.Persistence;

public class ReservationDbContext(DbContextOptions<ReservationDbContext> options) : DbContext(options)
{
    public DbSet<Greeting> Greetings => Set<Greeting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurations/ に置いた設定クラスを、登録しなくても拾う（#3 以降の箱が増えても足すだけで効く）
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReservationDbContext).Assembly);
    }
}
