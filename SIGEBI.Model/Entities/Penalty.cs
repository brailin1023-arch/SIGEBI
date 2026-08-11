using SIGEBI.Model.Common;
using SIGEBI.Model.Enums;

namespace SIGEBI.Model.Entities;

public class Penalty : BaseEntity
{
    // Información de la multa
    public decimal Amount { get; set; }

    public string Reason { get; set; } = string.Empty;

    public PenaltyStatus Status { get; set; } = PenaltyStatus.Pending;

    // Relación con el préstamo
    public Guid LoanId { get; set; }

    public Loan? Loan { get; set; }
}