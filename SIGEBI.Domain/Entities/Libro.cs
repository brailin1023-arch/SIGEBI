using SIGEBI.Domain.Common;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Entities;

public class Libro : BaseEntity
{
    public string Titulo { get; set; } = string.Empty;

    public string Autor { get; set; } = string.Empty;

    public string ISBN { get; set; } = string.Empty;

    public int AnioPublicacion { get; set; }

    public int CantidadDisponible { get; set; }

    public EstadoLibro Estado { get; set; }

    public int CategoriaId { get; set; }

    public Categoria? Categoria { get; set; }
}