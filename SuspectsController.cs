using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TracePointAPI.Data;
using TracePointAPI.Models;

namespace TracePointAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuspectsController : ControllerBase
{
    private readonly AppDbContext _db;
    public SuspectsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Suspect>>> GetAll()
        => Ok(await _db.Suspects.ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Suspect>> GetById(int id)
    {
        var s = await _db.Suspects.FindAsync(id);
        return s is null ? NotFound(new { message = $"Suspect {id} not found." }) : Ok(s);
    }
}