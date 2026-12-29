using Microsoft.Extensions.DependencyInjection;

namespace SalonReservation.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // ユースケースの登録は #3 から（箱ができてから足す）
        return services;
    }
}
