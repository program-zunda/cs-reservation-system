namespace SalonReservation.Application.Greetings;

public class GetGreeting(IGreetingRepository repository)
{
    public async Task<GreetingDto?> ExecuteAsync(CancellationToken ct)
    {
        var greeting = await repository.GetAsync(ct);
        return greeting is null ? null : new GreetingDto(greeting.Message);
    }
}
