using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGEBI.Model.Entities;
using SIGEBI.Model.Enums;

namespace SIGEBI.Persistence.Configurations;

public class PrestamoConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.HasKey(l => l.Id);

        builder.Property(l => l.LoanDate)
            .IsRequired();

        builder.Property(l => l.DueDate)
            .IsRequired();

        builder.Property(l => l.ReturnDate);

        builder.Property(l => l.Status)
            .HasDefaultValue(LoanStatus.Active);

        builder.Property(l => l.UserId)
            .IsRequired();

        builder.HasOne(l => l.User)
            .WithMany(u => u.Loans)
            .HasForeignKey(l => l.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(l => l.BookId)
            .IsRequired();

        builder.HasOne(l => l.Book)
            .WithMany(b => b.Loans)
            .HasForeignKey(l => l.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Penalty)
            .WithOne(p => p.Loan)
            .HasForeignKey<Penalty>(p => p.LoanId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

