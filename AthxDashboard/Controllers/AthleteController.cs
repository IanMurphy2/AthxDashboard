using AthxDashboard.Datos;
using AthxDashboard.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AthxDashboard.Controllers
{
    [ApiController]
    [Route("api/Athletes")]
    public class AthleteController : ControllerBase
    {
        private readonly ApplicationDbContext context;

        public AthleteController(ApplicationDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<IEnumerable<Athlete>> Get()
        {
            return await context.Athletes.Include(x => x.PersonalRecords).ToListAsync();

        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Athlete>> Get(int id)
        {
            var athlete = await context.Athletes.Include(x => x.PersonalRecords).FirstOrDefaultAsync(x => x.Id == id);

            if (athlete is null)
            {
                return NotFound();
            }

            return athlete;
        }

        [HttpPost]
        public async Task<ActionResult> Post(Athlete athlete)
        {
            context.Add(athlete);
            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Put(int id, Athlete athlete)
        {
            if (id != athlete.Id)
            {
                return BadRequest("Los ids deben coincidir");
            }

            context.Update(athlete);

            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var registroBorrado = await context.Athletes.Where(x => x.Id == id).ExecuteDeleteAsync();

            if (registroBorrado == 0)
            {
                return NotFound();
            }

            return Ok();
        }
    }
}
