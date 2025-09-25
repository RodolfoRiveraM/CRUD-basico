using Microsoft.AspNetCore.Mvc;
using prueba2.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace prueba2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private static List<Tarea> _tarea = new List<Tarea>
        {
            new Tarea { Id = 1, Name = "Nombre", Number = 100, Date = DateTime.Now, Status = true }
        };

        // GET: api/<TaskController>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_tarea);
        }

        // GET api/<TaskController>/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var tarea = _tarea.FirstOrDefault(x => x.Id == id);
            return Ok(tarea);
        }

        // POST api/<TaskController>
        [HttpPost]
        public IActionResult Post(Tarea tarea)
        {
            tarea.Id = _tarea.Any() ? _tarea.Max(x => x.Id) + 1 : 1;
            _tarea.Add(tarea);
            return Ok(tarea);
        }

        // PUT api/<TaskController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, Tarea tarea)
        {
            var tar = _tarea.FirstOrDefault(y => y.Id == id);

            if (tar == null)
            {
                return BadRequest();
            }

            tar.Name = tarea.Name;
            tar.Number = tarea.Number;
            tar.Date = tarea.Date;
            tar.Status = tarea.Status;

            return Ok(tar);
        }

        // DELETE api/<TaskController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var tar = _tarea.FirstOrDefault(y => y.Id == id);

            if (tar == null)
            {
                return BadRequest();
            }

            _tarea.Remove(tar);

            return Ok(tar);
        }
    }
}
