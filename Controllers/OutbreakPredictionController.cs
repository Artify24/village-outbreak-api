using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VillageOutbreakAPI.Models;

namespace VillageOutbreakAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OutbreakPredictionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OutbreakPredictionController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/OutbreakPrediction/1
        [HttpGet("{villageId:int}")]
        public async Task<IActionResult> GetOutbreakPredictionByVillage(int villageId)
        {
            var prediction = await _context.OutbreakPredictions
                .Where(op => op.VillageId == villageId)
                .OrderByDescending(op => op.PredictionDate)   // Always latest one
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (prediction == null)
            {
                return NotFound("Submit a prediction for this village first.");
            }

            return Ok(new
            {
                prediction.VillageId,
                prediction.Probability,
                prediction.PredictionDate,
                prediction.RiskLevel
            });
        }

        // POST: api/OutbreakPrediction/1
        [HttpPost("{villageId:int}")]
        public async Task<IActionResult> CreateOutbreakPrediction(int villageId, [FromBody] OutbreakPredictionDto newPrediction)
        {
            var village = await _context.Villages.FindAsync(villageId);
            if (village == null)
            {
                return NotFound("Village not found.");
            }

            // Prevent duplicate prediction for the same day
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var existsToday = await _context.OutbreakPredictions
                .AnyAsync(op => op.VillageId == villageId && op.PredictionDate == today);

            if (existsToday)
            {
                return BadRequest("Prediction for today already exists.");
            }

            var prediction = new OutbreakPrediction
            {
                VillageId = villageId,
                Probability = newPrediction.Probability,
                RiskLevel = newPrediction.RiskLevel,
                PredictionDate = today,
                CreatedAt = DateTime.UtcNow
            };

            _context.OutbreakPredictions.Add(prediction);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOutbreakPredictionByVillage),
                new { villageId = prediction.VillageId },
                new
                {
                    prediction.VillageId,
                    prediction.Probability,
                    prediction.RiskLevel,
                    prediction.PredictionDate,
                    prediction.CreatedAt
                });
        }
    }
}
