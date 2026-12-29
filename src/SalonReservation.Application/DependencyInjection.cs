using Microsoft.Extensions.DependencyInjection;
using SalonReservation.Application.Greetings;

namespace SalonReservation.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GetGreeting>();
        return services;
    }
}
