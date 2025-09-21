using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using air_temp.Models;

namespace air_temp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class temp_279 : ControllerBase
    {
        private readonly air_tempContext _context;
        public temp_279(air_tempContext context)
        {
            _context = context;
        }


        // GET: api/<API_Air_Temp>
        [HttpGet]
        public IEnumerable<Temp> Get()
        {
            return _context.Temps;
        }

        //GET api/<API_Air_Temp>/5
        [HttpGet("{id_279}")]
        public Temp Get(int id)
        {
            return _context.Temps.FirstOrDefault(s => s.id_279 == id);
        }

        // POST: api/<API_Air_Temp>
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Temp>> PostTemperature(Temp temp)
        {
            if (_context.Temps == null)
            {
                return Problem("Entity set 'air_tempContext.Temperatures'  is null.");
            }
            _context.Temps.Add(temp);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetTemperature", new { id = temp.id_279 }, temp);
        }

    }
}
