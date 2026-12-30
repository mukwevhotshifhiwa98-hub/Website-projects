using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TracePointAPI.Data;
using TracePointAPI.DTOs;
using TracePointAPI.Models;

namespace TracePointAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvestigationsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public InvestigationsController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    // POST: api/investigations (EF Core write)
    [HttpPost]
    public async Task<ActionResult<Investigation>> Create([FromBody] InvestigationCreateDto dto)
    {
        if (dto.CaseID <= 0 || dto.SuspectID <= 0 || string.IsNullOrWhiteSpace(dto.Conclusion))
            return BadRequest(new { message = "CaseID, SuspectID and Conclusion are required." });

        var caseExists = await _db.Cases.AnyAsync(c => c.CaseID == dto.CaseID);
        if (!caseExists) return BadRequest(new { message = "Case not found." });

        var suspectExists = await _db.Suspects.AnyAsync(s => s.SuspectID == dto.SuspectID);
        if (!suspectExists) return BadRequest(new { message = "Suspect not found." });

        var inv = new Investigation
        {
            CaseID = dto.CaseID,
            SuspectID = dto.SuspectID,
            Conclusion = dto.Conclusion.Trim(),
            DateStarted = DateTime.Now
        };

        _db.Investigations.Add(inv);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAllWithSuspect), new { id = inv.InvestigationID }, inv);
    }

    // GET: api/investigations (Dapper JOIN)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<InvestigationResultDto>>> GetAllWithSuspect()
    {
        using var conn = new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        const string sql = @"
            SELECT i.InvestigationID,
                   i.SuspectID,
                   s.Name         AS SuspectName,
                   i.Conclusion,
                   i.DateStarted
            FROM   Investigations i
            INNER JOIN Suspects s ON s.SuspectID = i.SuspectID
            ORDER BY i.DateStarted DESC;";

        var rows = await conn.QueryAsync<InvestigationResultDto>(sql);
        return Ok(rows);
    }
}
