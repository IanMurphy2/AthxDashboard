using AthxDashboard.Datos;
using AthxDashboard.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AthxDashboard.Controllers
{
    [ApiController]
    [Route("api/Coaches")]
    public class CoachController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public CoachController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<IEnumerable<Coach>> Get()
        {
            return await context.Coaches.Include(x => x.Athletes).ToListAsync(); 
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Coach>> Get(int id)
        {
            var coach = await context.Coaches.Include(x => x.Athletes).FirstOrDefaultAsync(x => x.Id == id);

            if (coach is null)
            {
                return NotFound();
            }

            return coach;
        }

        [HttpPost]
        public async Task<ActionResult> Post(Coach coach)
        {
            foreach (var athlete in coach.Athletes)
            {
                var athleteExist = await context.Athletes.AnyAsync(x => x.Id == athlete.Id);
                if (!athleteExist)
                {
                    return BadRequest($"El atleta {athlete.Name} no existe");
                }
            }

            context.Add(coach);
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, Coach coach)
        {
            if (id != coach.Id)
            {
                return BadRequest("Los ids deben coincidir");
            }

            foreach (var athlete in coach.Athletes)
            {
                var athleteExist = await context.Athletes.AnyAsync(x => x.Id == athlete.Id);
                if (!athleteExist)
                {
                    return BadRequest($"El atleta {athlete.Name} no existe");
                }
            }

            context.Update(coach);

            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var coach = await context.Coaches.FindAsync(id);

            if (coach == null)
            {
                return NotFound();
            }

            context.Coaches.Remove(coach);
            await context.SaveChangesAsync();

            return Ok();
        }
    }
}
