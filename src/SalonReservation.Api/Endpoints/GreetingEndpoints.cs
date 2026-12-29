using SalonReservation.Application.Greetings;

namespace SalonReservation.Api.Endpoints;

public static class GreetingEndpoints
{
    public static IEndpointRouteBuilder MapGreetingEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/greeting", async (GetGreeting useCase, CancellationToken ct) =>
            await useCase.ExecuteAsync(ct) is { } greeting
                ? Results.Ok(greeting)
                : Results.NotFound());
        return app;
    }
}
