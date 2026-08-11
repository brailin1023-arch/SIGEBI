using SIGEBI.Domain.Common;

namespace SIGEBI.Domain.Entities;

public class Penalidad : BaseEntity
{
    public decimal Monto { get; set; }

    public string Motivo { get; set; } = string.Empty;

    public bool Pagada { get; set; }

    public int PrestamoId { get; set; }

    public Prestamo? Prestamo { get; set; }
}