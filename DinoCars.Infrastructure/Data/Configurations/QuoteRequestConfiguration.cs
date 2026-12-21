using DinoCars.Domain.Common;
using DinoCars.Domain.Quotes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DinoCars.Infrastructure.Data.Configurations
{
    internal sealed class QuoteRequestConfiguration : IEntityTypeConfiguration<QuoteRequest>
    {
        public void Configure(EntityTypeBuilder<QuoteRequest> builder)
        {
            builder.ToTable("QuoteRequests");
            builder.HasKey(q => q.Id);
            builder.Property(q => q.Id).ValueGeneratedNever();

            builder.Property(q => q.FirstName).HasMaxLength(QuoteRequest.MaxNameLength).IsRequired();
            builder.Property(q => q.LastName).HasMaxLength(QuoteRequest.MaxNameLength).IsRequired();
            builder.Property(q => q.Phone).HasMaxLength(QuoteRequest.MaxPhoneLength).IsRequired();
            builder.Property(q => q.Email).HasMaxLength(QuoteRequest.MaxEmailLength).IsRequired();

            builder.Property(q => q.Make).HasMaxLength(QuoteRequest.MaxMakeModelLength).IsRequired();
            builder.Property(q => q.Model).HasMaxLength(QuoteRequest.MaxMakeModelLength).IsRequired();
            builder.Property(q => q.LicensePlate).HasMaxLength(QuoteRequest.MaxLicensePlateLength).IsRequired();
            builder.Property(q => q.Vin).HasMaxLength(VinFormat.Length).IsFixedLength().IsUnicode(false).IsRequired();

            builder.Property(q => q.Description).HasMaxLength(QuoteRequest.MaxDescriptionLength).IsRequired();
            builder.Property(q => q.StaffNote).HasMaxLength(QuoteRequest.MaxStaffNoteLength);
            builder.Property(q => q.Language).HasMaxLength(2).IsUnicode(false).IsRequired();

            // Enum as text: readable in the database, and safe if enum values are reordered later.
            builder.Property(q => q.Status).HasConversion<string>().HasMaxLength(20);

            builder.Ignore(q => q.CustomerName);

            // The back office lists by status, newest first; the spam check counts by phone and creation time.
            builder.HasIndex(q => new { q.Status, q.CreatedAtUtc });
            builder.HasIndex(q => q.Phone);
            builder.HasIndex(q => q.CreatedAtUtc);
        }
    }
}
