using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PShifi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EvensController : ControllerBase
    {
        public static List<Events> events=new List<Events> { new Events { Id = 1, Title = "Wedding", Start = new DateTime(), End = new DateTime() } };
        // GET: api/<EvensController>
        [HttpGet]
        public IEnumerable<Events> Get()
        {
            return events;
        }

        // GET api/<EvensController>/5
        [HttpGet("{id}")]
        public Events Get(int id)
        {
            return events.Find(x => x.Id == id);
        }

        // POST api/<EvensController>
        [HttpPost]
        public void Post([FromBody] Events value)
        {
            events.Add(value);
        }

        // PUT api/<EvensController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Events value)
        {
            var index=events.FindIndex(x => x.Id == id);
            events[index].Title = value.Title;
            events[index].End = value.End;
            events[index].Start = value.Start;  
        }

        // DELETE api/<EvensController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var e=events.Find(x => x.Id == id);
            events.Remove(e);
        }
    }
}
