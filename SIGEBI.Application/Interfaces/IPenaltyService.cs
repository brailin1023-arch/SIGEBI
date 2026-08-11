using PenaltyEntity = SIGEBI.Model.Entities.Penalty;

namespace SIGEBI.Application.Interfaces;

public interface IPenaltyService
{
    Task<IEnumerable<PenaltyEntity>> GetAllAsync();

    Task<PenaltyEntity?> GetByIdAsync(Guid id);

    Task<PenaltyEntity> CreateAsync(PenaltyEntity penalty);

    Task<PenaltyEntity?> UpdateAsync(Guid id, PenaltyEntity penalty);

    Task<bool> DeleteAsync(Guid id);
}