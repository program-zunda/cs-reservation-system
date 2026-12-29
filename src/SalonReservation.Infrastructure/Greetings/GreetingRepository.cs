using Microsoft.EntityFrameworkCore;
using SalonReservation.Application.Greetings;
using SalonReservation.Domain.Greetings;
using SalonReservation.Infrastructure.Persistence;

namespace SalonReservation.Infrastructure.Greetings;

public class GreetingRepository(ReservationDbContext db) : IGreetingRepository
{
    public Task<Greeting?> GetAsync(CancellationToken ct) =>
        db.Greetings.AsNoTracking().OrderBy(g => g.Id).FirstOrDefaultAsync(ct);
}
