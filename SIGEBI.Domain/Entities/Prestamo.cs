using SIGEBI.Domain.Common;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Entities;

public class Prestamo : BaseEntity
{
    public DateTime FechaPrestamo { get; set; }

    public DateTime FechaDevolucion { get; set; }

    public EstadoPrestamo Estado { get; set; }

    public int UsuarioId { get; set; }

    public Usuario? Usuario { get; set; }

    public int LibroId { get; set; }

    public Libro? Libro { get; set; }
}