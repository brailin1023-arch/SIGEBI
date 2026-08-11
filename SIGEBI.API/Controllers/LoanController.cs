using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIGEBI.Application.Interfaces;
using SIGEBI.Model.Entities;

namespace SIGEBI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LoanController : ControllerBase
{
    private readonly ILoanService _loanService;

    public LoanController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    // GET: api/Loan
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Loan>>> GetLoans()
    {
        return Ok(await _loanService.GetAllAsync());
    }

    // GET: api/Loan/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Loan>> GetLoan(Guid id)
    {
        var loan = await _loanService.GetByIdAsync(id);

        if (loan == null)
            return NotFound();

        return Ok(loan);
    }

    // POST: api/Loan
    [HttpPost]
    public async Task<ActionResult<Loan>> CreateLoan(Loan loan)
    {
        var created = await _loanService.CreateAsync(loan);

        return CreatedAtAction(nameof(GetLoan), new { id = created.Id }, created);
    }

    // PUT: api/Loan/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateLoan(Guid id, Loan loan)
    {
        var updated = await _loanService.UpdateAsync(id, loan);

        if (updated == null)
            return NotFound();

        return NoContent();
    }

    // DELETE: api/Loan/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteLoan(Guid id)
    {
        var deleted = await _loanService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
