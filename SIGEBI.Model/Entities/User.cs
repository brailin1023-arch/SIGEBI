using SIGEBI.Model.Common;
using SIGEBI.Model.Enums;

namespace SIGEBI.Model.Entities;

public class User : BaseEntity
{
    // Información personal
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // Seguridad
    public string PasswordHash { get; set; } = string.Empty;

    // Estado del usuario
    public UserStatus Status { get; set; } = UserStatus.Active;

    // Relación con Role (Muchos usuarios -> Un rol)
    public Guid RoleId { get; set; }

    public Role? Role { get; set; }

    // Relación con Loans (Un usuario -> Muchos préstamos)
    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}