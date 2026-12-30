using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TracePointAPI.Data;
using TracePointAPI.Models;

namespace TracePointAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CasesController : ControllerBase
{
    private readonly AppDbContext _db;
    public CasesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Case>>> GetAll()
        => Ok(await _db.Cases.ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Case>> GetById(int id)
    {
        var c = await _db.Cases.FindAsync(id);
        return c is null ? NotFound(new { message = $"Case {id} not found." }) : Ok(c);
    }
}
