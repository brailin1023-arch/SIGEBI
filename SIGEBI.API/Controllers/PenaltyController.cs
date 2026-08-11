using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;
using SIGEBI.Model.Entities;

namespace SIGEBI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PenaltyController : ControllerBase
{
    private readonly IPenaltyService _penaltyService;
    public PenaltyController(IPenaltyService penaltyService) => _penaltyService = penaltyService;

    // GET: api/Penalty
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Penalty>>> GetPenalties()
    {
        return Ok(await _penaltyService.GetAllAsync());
    }

    // GET: api/Penalty/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Penalty>> GetPenalty(Guid id)
    {
        var penalty = await _penaltyService.GetByIdAsync(id);

        if (penalty == null)
            return NotFound();

        return Ok(penalty);
    }

    // POST: api/Penalty
    [HttpPost]
    public async Task<ActionResult<Penalty>> CreatePenalty(Penalty penalty)
    {
        var created = await _penaltyService.CreateAsync(penalty);

        return CreatedAtAction(nameof(GetPenalty), new { id = created.Id }, created);
    }

    // PUT: api/Penalty/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdatePenalty(Guid id, Penalty penalty)
    {
        var updated = await _penaltyService.UpdateAsync(id, penalty);

        if (updated == null)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/Penalty/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeletePenalty(Guid id)
    {
        var deleted = await _penaltyService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
