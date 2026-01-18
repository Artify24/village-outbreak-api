using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VillageOutbreakAPI.Models;

namespace VillageOutbreakAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/User
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            var users =  await _context.Users.AsNoTracking().ToListAsync();
            return Ok(users.Select(u => new  {
                u.UserId,
                u.PhoneNumber,
                u.Name,
                u.VillageId,
                u.Role,
                u.CreatedAt
            }));
        }

        // GET: api/User/5(VillageId)
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetUserByVillage(int id)
        {
            var users = await _context.Users
                .Where(u => u.VillageId == id)
                .AsNoTracking()
                .ToListAsync();
            if (users == null || users.Count == 0){
                return NotFound("No users found In this Village");
            }
            return Ok(users.Select(u => new  {
                u.UserId,
                u.PhoneNumber,
                u.Name,
                u.VillageId,
                u.Role,
                u.CreatedAt
            }));
        }

        // POST: api/User
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserDtos user)
        {
            if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Prevent duplicate phones
        if (await _context.Users.AnyAsync(u => u.PhoneNumber == user.PhoneNumber))
            return BadRequest("Phone number already registered.");

        var newUser = new User
        {
            PhoneNumber = user.PhoneNumber,
            Name = user.Name,
            VillageId = user.VillageId,
            Role = user.Role,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetUserByVillage),
            new { id = newUser.VillageId },
            new  {
                 newUser.UserId,
                 newUser.Name,
                 newUser.PhoneNumber,
                 newUser.Role,
                 newUser.VillageId
            });
            
        }
    }
}