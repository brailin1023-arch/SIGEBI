using SIGEBI.Model.Common;
using SIGEBI.Model.Enums;

namespace SIGEBI.Model.Entities;

public class Book : BaseEntity
{
    // Información principal
    public string Title { get; set; } = string.Empty;

    public string Author { get; set; } = string.Empty;

    public string ISBN { get; set; } = string.Empty;

    public int PublicationYear { get; set; }

    public int TotalCopies { get; set; }

    public int AvailableCopies { get; set; }

    // Estado
    public BookStatus Status { get; set; } = BookStatus.Available;

    // Relación con Category
    public Guid CategoryId { get; set; }

    public Category? Category { get; set; }

    // Relación con Loan
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}