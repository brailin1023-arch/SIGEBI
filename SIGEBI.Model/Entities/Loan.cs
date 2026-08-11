using SIGEBI.Model.Common;
using SIGEBI.Model.Enums;

namespace SIGEBI.Model.Entities;

public class Loan : BaseEntity
{
    // Fechas del préstamo
    public DateTime LoanDate { get; set; } = DateTime.UtcNow;

    public DateTime DueDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    // Estado del préstamo
    public LoanStatus Status { get; set; } = LoanStatus.Active;

    // Usuario
    public Guid UserId { get; set; }

    public User? User { get; set; }

    // Libro
    public Guid BookId { get; set; }

    public Book? Book { get; set; }

    // Multa
    public Penalty? Penalty { get; set; }
}