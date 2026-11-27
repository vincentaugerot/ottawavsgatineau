using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OttawaVsGatineau.Domain.Waitlist;

namespace OttawaVsGatineau.Features.Waitlist;

// Module-level mapping, outside any slice: the domain stays free of EF Core attributes and references.
// AppDbContext applies it by itself; each change of the mapping needs a migration.
internal sealed class WaitlistSignupConfiguration : IEntityTypeConfiguration<WaitlistSignup>
{
    // The name of the unique index of the addresses: one sign-up per address.
    internal const string EmailIndex = "IX_WaitlistSignups_Email";

    public void Configure(EntityTypeBuilder<WaitlistSignup> builder)
    {
        builder.ToTable("WaitlistSignups");

        builder.HasKey(aggregate => aggregate.Id);
        builder.Property(aggregate => aggregate.Id)
            .HasConversion(id => id.Value, value => new WaitlistSignupId(value))
            .ValueGeneratedNever();

        // The address as the domain keeps it, trimmed and in lowercase: the unique index then holds one sign-up per address whatever
        // its spelling. A stored address is read back through the constructor of EmailAddress, which checks it again.
        builder.Property(aggregate => aggregate.Email)
            .HasConversion(email => email.Value, value => new EmailAddress(value))
            .HasMaxLength(EmailAddress.MaximumLength)
            .IsRequired();
        builder.HasIndex(aggregate => aggregate.Email).IsUnique().HasDatabaseName(EmailIndex);

        // The code of the language, fr or en, as the API reads and writes it (WaitlistNames), never the number of the member.
        builder.Property(aggregate => aggregate.Language)
            .HasConversion(language => WaitlistNames.CodeOf(language), code => WaitlistNames.LanguageOf(code))
            .HasMaxLength(2)
            .IsRequired();

        builder.Property(aggregate => aggregate.ConsentVersion)
            .HasMaxLength(WaitlistSignup.MaximumConsentVersionLength)
            .IsRequired();

        builder.Property(aggregate => aggregate.ReceivedAt).IsRequired();

        // Optimistic concurrency: PostgreSQL changes the xmin system column of a row at each update, and EF Core updates an
        // aggregate only while its xmin is the one it loaded. A command that changes an aggregate another request changed since it
        // loaded it saves nothing: TransactionBehavior answers it with 409. A shadow property, so that the domain knows nothing of
        // it, which the migration of the aggregate records in the model without creating a column. Never changed once written, so
        // nothing meets it yet: kept so that a method added later, such as a withdrawal of the consent, is covered from its first
        // update.
        builder.Property<uint>("Version").IsRowVersion();

        builder.Ignore(aggregate => aggregate.DomainEvents);
    }
}
