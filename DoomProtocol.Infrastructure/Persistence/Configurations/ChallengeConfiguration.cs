using DoomProtocol.Domain.Challenges;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DoomProtocol.Infrastructure.Persistence.Configurations;

public class ChallengeConfiguration
    : IEntityTypeConfiguration<Challenge>
{
    public void Configure(EntityTypeBuilder<Challenge> builder)
    {
        builder.ToTable("challenges");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .ValueGeneratedNever();

        builder.Property(c => c.Title)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(c => c.Description);

        builder.Property(c => c.RegistrationOpensAt)
            .IsRequired();

        builder.Property(c => c.StartsAt)
            .IsRequired();

        builder.Property(c => c.EndsAt)
            .IsRequired();

        builder.Property(c => c.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.OwnsMany(c => c.Participants, participants =>
        {
            participants.ToTable("challenge_participants");

            participants.WithOwner()
                .HasForeignKey("ChallengeId");

            participants.HasKey("ChallengeId", "Id");

            participants.Property(p => p.Id)
                .ValueGeneratedNever();

            participants.Property(p => p.PlayerId)
                .IsRequired();

            participants.Property(p => p.JoinedAt)
                .IsRequired();

            participants.HasIndex(p => p.PlayerId);
        });

        builder.Navigation(c => c.Participants)
            .HasField("_participants")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}