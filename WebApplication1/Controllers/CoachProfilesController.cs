using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoachProfilesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CoachProfilesController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CoachProfileResponseDto>>> GetAll()
        {
            var coaches = await _context.CoachProfiles
                .Include(c => c.User)
                .Include(c => c.Sessions)
                .Include(c => c.FeedbacksReceived)
                .ToListAsync();

            return _mapper.Map<List<CoachProfileResponseDto>>(coaches);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CoachProfileResponseDto>> Get(int id)
        {
            var coach = await _context.CoachProfiles
                .Include(c => c.User)
                .Include(c => c.Sessions)
                .Include(c => c.FeedbacksReceived)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (coach == null) return NotFound();
            return _mapper.Map<CoachProfileResponseDto>(coach);
        }

        [HttpPost]
        public async Task<ActionResult<CoachProfileResponseDto>> Create(CreateCoachProfileDto dto)
        {
            var coach = _mapper.Map<CoachProfile>(dto);
            _context.CoachProfiles.Add(coach);
            await _context.SaveChangesAsync();

            var responseDto = _mapper.Map<CoachProfileResponseDto>(coach);
            return CreatedAtAction(nameof(Get), new { id = coach.Id }, responseDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateCoachProfileDto dto)
        {
            var coach = await _context.CoachProfiles.FindAsync(id);
            if (coach == null) return NotFound();

            _mapper.Map(dto, coach);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var coach = await _context.CoachProfiles.FindAsync(id);
            if (coach == null) return NotFound();

            _context.CoachProfiles.Remove(coach);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
