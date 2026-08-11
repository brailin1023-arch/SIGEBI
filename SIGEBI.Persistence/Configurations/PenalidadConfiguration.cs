using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEBI.Model.Entities;
using SIGEBI.Model.Enums;

namespace SIGEBI.Persistence.Configurations;

public class PenalidadConfiguration : IEntityTypeConfiguration<Penalty>
{
    public void Configure(EntityTypeBuilder<Penalty> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.Reason)
            .HasMaxLength(500);

        // Store enum as int and set default to PenaltyStatus.Pending
        // Configure enum storage as integer and set default using enum value (EF will apply conversion)
        builder.Property(p => p.Status)
            .HasConversion<int>()
            .HasDefaultValue(PenaltyStatus.Pending);

        builder.Property(p => p.LoanId)
            .IsRequired();

        builder.HasOne(p => p.Loan)
            .WithOne(l => l.Penalty)
            .HasForeignKey<Penalty>(p => p.LoanId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

