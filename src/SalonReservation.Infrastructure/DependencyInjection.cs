using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalonReservation.Application.Greetings;
using SalonReservation.Infrastructure.Greetings;
using SalonReservation.Infrastructure.Persistence;

namespace SalonReservation.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // パスワードを含むので appsettings.json には書かない。
        // 開発中は user-secrets から読む（user-secrets は Development のときだけ読まれる）。それ以外は環境変数。
        var connectionString = configuration.GetConnectionString("Reservation")
            ?? throw new InvalidOperationException(
                "接続文字列がありません。ConnectionStrings:Reservation を設定してください。" +
                "開発中は user-secrets（README の「動かし方」を参照）、Development 以外では環境変数 ConnectionStrings__Reservation で設定します。");

        services.AddDbContext<ReservationDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IGreetingRepository, GreetingRepository>();

        return services;
    }
}
