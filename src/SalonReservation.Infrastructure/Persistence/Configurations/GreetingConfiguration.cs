using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonReservation.Domain.Greetings;

namespace SalonReservation.Infrastructure.Persistence.Configurations;

public class GreetingConfiguration : IEntityTypeConfiguration<Greeting>
{
    public void Configure(EntityTypeBuilder<Greeting> builder)
    {
        builder.ToTable("Greetings");

        // 最初のデータ。マイグレーションと一緒にデータベースへ入る
        builder.HasData(new Greeting { Id = 1, Message = "ようこそ、サロン・メタンへ" });
    }
}
