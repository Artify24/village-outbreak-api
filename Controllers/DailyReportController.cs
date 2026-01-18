using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VillageOutbreakAPI.Models;

namespace VillageOutbreakAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DailyReportController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DailyReportController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAll()
        {
            var items = await _context.DailyReports
                .AsNoTracking()
                .Select(r => new {
                    r.ReportId,
                    r.VillageId,
                    r.WaterPh,
                    r.Temp,
                    r.Humidity,
                    r.DiarrheaCases,
                    r.TyphoidCases,
                    r.CholeraCases,
                    r.Saturation,
                    r.RecordedAt,
                    r.CreatedAt
                })
                .ToListAsync();

            return Ok(items);
        }

        // GET BY VILLAGE ID
        [HttpGet("{vid:int}")]
        public async Task<IActionResult> GetById(int vid)
        {
            var reports = await _context.DailyReports
                .Where(r => r.VillageId == vid)
                .AsNoTracking()
                .ToListAsync();

            if (reports == null || reports.Count == 0)
                return NotFound();

            return Ok(reports.Select(r => new {
                r.ReportId,
                r.VillageId,
                r.WaterPh,
                r.Temp,
                r.Humidity,
                r.DiarrheaCases,
                r.TyphoidCases,
                r.CholeraCases,
                r.Saturation,
                r.RecordedAt,
                r.CreatedAt
            }));
        }

        // POST
        [HttpPost]
        public async Task<IActionResult> CreateReport([FromBody] DailyReportDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var villageExists = await _context.Villages.AnyAsync(v => v.VillageId == dto.VillageId);
            if (!villageExists)
                return BadRequest("Invalid VillageId: Village does not exist.");

            var report = new DailyReport
            {
                VillageId = dto.VillageId,
                WaterPh = dto.WaterPh,
                Temp = dto.Temp,
                Humidity = dto.Humidity,
                DiarrheaCases = dto.DiarrheaCases,
                TyphoidCases = dto.TyphoidCases,
                CholeraCases = dto.CholeraCases,
                Saturation = dto.Saturation,
                RecordedAt = DateOnly.FromDateTime(DateTime.Now),
                CreatedAt = DateTime.Now
            };

            _context.DailyReports.Add(report);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { vid = report.VillageId }, new {
                report.ReportId,
                report.VillageId,
                report.WaterPh,
                report.Temp,
                report.Humidity,
                report.DiarrheaCases,
                report.TyphoidCases,
                report.CholeraCases,
                report.Saturation,
                report.RecordedAt,
                report.CreatedAt
            });
        }
    }
}
