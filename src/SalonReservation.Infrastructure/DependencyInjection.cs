using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalonReservation.Infrastructure.Persistence;

namespace SalonReservation.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // パスワードを含むので appsettings.json には書かない。開発中は user-secrets から読む
        var connectionString = configuration.GetConnectionString("Reservation")
            ?? throw new InvalidOperationException(
                "接続文字列がありません。user-secrets に ConnectionStrings:Reservation を設定してください（README の「動かし方」を参照）。");

        services.AddDbContext<ReservationDbContext>(options => options.UseNpgsql(connectionString));

        return services;
    }
}
