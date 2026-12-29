using SalonReservation.Domain.Greetings;

namespace SalonReservation.Application.Greetings;

// 読む口。中身（データベースの読み方）は Infrastructure が持つ
public interface IGreetingRepository
{
    Task<Greeting?> GetAsync(CancellationToken ct);
}
