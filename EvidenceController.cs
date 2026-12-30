using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TracePointAPI.Data;
using TracePointAPI.Models;

namespace TracePointAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EvidenceController : ControllerBase
{
    private readonly AppDbContext _db;
    public EvidenceController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Evidence>>> GetAll()
        => Ok(await _db.Evidence.ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Evidence>> GetById(int id)
    {
        var e = await _db.Evidence.FindAsync(id);
        return e is null ? NotFound(new { message = $"Evidence {id} not found." }) : Ok(e);
    }
}
