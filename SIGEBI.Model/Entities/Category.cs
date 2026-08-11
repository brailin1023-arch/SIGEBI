
using SIGEBI.Model.Common;

namespace SIGEBI.Model.Entities;

public class Category : BaseEntity
{
    // Información de la categoría
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Relación (Una categoría -> Muchos libros)
    public ICollection<Book> Books { get; set; } = new List<Book>();
}