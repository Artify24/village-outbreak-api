using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VillageOutbreakAPI.Models;

namespace VillageOutbreakAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VillageController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VillageController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL VILLAGES
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VillageDto>>> GetVillages()
        {
            var villages = await _context.Villages
                .Select(v => new VillageDto
                {
                    VillageId = v.VillageId,
                    Name = v.Name,
                    Population = v.Population,
                    Latitude = v.Latitude,
                    Longitude = v.Longitude,
                    Saturation = v.Saturation,
                    EnvRisk = v.EnvRisk,
                    Month = v.Month,
                    IsMonsoon = v.IsMonsoon
                })
                .ToListAsync();

            return Ok(villages);
        }

        // GET SINGLE VILLAGE BY ID
        [HttpGet("{id}")]
        public async Task<ActionResult<VillageDto>> GetVillage(int id)
        {
            var v = await _context.Villages
                .Include(v => v.VillageCases)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.VillageId == id);

            if (v == null)
                return NotFound("Village not found");

            var dto = new VillageDto
            {
                Name = v.Name,
                Population = v.Population,
                Latitude = v.Latitude,
                Longitude = v.Longitude,
                Saturation = v.Saturation,
                EnvRisk = v.EnvRisk,
                Month = v.Month,
                IsMonsoon = v.IsMonsoon,
                VillageCases = v.VillageCases == null ? null : new VillageCase
                {
                    DiarrheaCases = v.VillageCases.DiarrheaCases,
                    TyphoidCases = v.VillageCases.TyphoidCases,
                    CholeraCases = v.VillageCases.CholeraCases,
                    Lag7dDiarrhea = v.VillageCases.Lag7dDiarrhea,
                    Lag14dDiarrhea = v.VillageCases.Lag14dDiarrhea,
                    Lag30dDiarrhea = v.VillageCases.Lag30dDiarrhea,
                    Lag7dTyphoid = v.VillageCases.Lag7dTyphoid,
                    Lag14dTyphoid = v.VillageCases.Lag14dTyphoid,
                    Lag30dTyphoid = v.VillageCases.Lag30dTyphoid,
                    Lag7dCholera = v.VillageCases.Lag7dCholera,
                    Lag14dCholera = v.VillageCases.Lag14dCholera,
                    Lag30dCholera = v.VillageCases.Lag30dCholera,
                    UpdatedAt = v.VillageCases.UpdatedAt
                }

            };

            return Ok(dto);
        }

        // CREATE A NEW VILLAGE
        [HttpPost]
        public async Task<ActionResult> CreateVillage(VillageDto dto)
        {
            var village = new Village
            {
                Name = dto.Name,
                Population = dto.Population,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Saturation = dto.Saturation,
                EnvRisk = dto.EnvRisk,
                Month = dto.Month,
                IsMonsoon = dto.IsMonsoon,
                CreatedAt = DateTime.UtcNow
            };

            _context.Villages.Add(village);
            await _context.SaveChangesAsync();

            return Ok("Village created successfully");
        }

        // UPDATE VILLAGE
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateVillage(int id, VillageDto dto)
        {
            var v = await _context.Villages.FindAsync(id);

            if (v == null)
                return NotFound("Village not found");

            v.Name = dto.Name;
            v.Population = dto.Population;
            v.Latitude = dto.Latitude;
            v.Longitude = dto.Longitude;
            v.Saturation = dto.Saturation;
            v.EnvRisk = dto.EnvRisk;
            v.Month = dto.Month;
            v.IsMonsoon = dto.IsMonsoon;

            await _context.SaveChangesAsync();

            return Ok("Village updated successfully");
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteVillage(int id)
        {
            var v = await _context.Villages.FindAsync(id);

            if (v == null)
                return NotFound("Village not found");

            _context.Villages.Remove(v);
            await _context.SaveChangesAsync();

            return Ok("Village deleted");
        }
    }
}
