using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApi_for_Mobile2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestApiController : ControllerBase
    {
        // GET: api/<TestApiController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<TestApiController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            string price = "0";
            if (id == 1)
            {
                price = "100 US";
            }
            if (id == 2)
            {
                price = "200 US";
            }
            if (id == 3)
            {
                price = "300 US";
            }
            return price;
        }

        // POST api/<TestApiController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<TestApiController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<TestApiController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
