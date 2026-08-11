using SIGEBI.Model.Entities;

namespace SIGEBI.Application.Interfaces;

public interface IRoleService
{
    Task<IEnumerable<SIGEBI.Model.Entities.Role>> GetAllAsync();
    Task<SIGEBI.Model.Entities.Role?> GetByIdAsync(Guid id);
    Task<SIGEBI.Model.Entities.Role> CreateAsync(SIGEBI.Model.Entities.Role role);
    Task<SIGEBI.Model.Entities.Role?> UpdateAsync(Guid id, SIGEBI.Model.Entities.Role role);
    Task<bool> DeleteAsync(Guid id);
}