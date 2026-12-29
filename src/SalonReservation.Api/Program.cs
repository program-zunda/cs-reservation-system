using Microsoft.EntityFrameworkCore;
using SalonReservation.Api.Endpoints;
using SalonReservation.Application;
using SalonReservation.Infrastructure;
using SalonReservation.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// 開発中だけ、起動時にマイグレーションを当てる。
// 本番では起動とは別の手順で当てる（起動のたびにデータベースの形を変えない）。
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ReservationDbContext>();

    // マイグレーションが 1 つも無い間（箱を作る前）は、EF Core 9 以降だと MigrateAsync が例外になる。
    // 最初のマイグレーションができるまでは当てずに起動する。
    if (db.Database.GetMigrations().Any())
    {
        await db.Database.MigrateAsync();
    }
}

app.MapGreetingEndpoints();

app.Run();
