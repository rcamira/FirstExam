/*
Appointment( 
    Guid Id, 
    Guid PetId, 
    DateTime ScheduledAt  // fecha y hora agendada  
    string Reason, // vacunación, control, cirugía, etc. 
    string Status, // scheduled | completed | canceled | no_show 
    string? Notes )
*/
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
namespace FirstExam.Controllers{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AppointmentsController : ControllerBase  {
        private static readonly List<Appointment> _appointments = new()   {
            new Appointment { Id = Guid.NewGuid(), PetId = Guid.NewGuid(), ScheduleAt = DateTime.Now, Reason = "vacunacion", Status = "scheduled", Notes = "Primera Dosis" },
            new Appointment { Id = Guid.NewGuid(), PetId = Guid.NewGuid(), ScheduleAt = DateTime.Now, Reason = "vacunacion", Status = "completed", Notes = "" },
            new Appointment { Id = Guid.NewGuid(), PetId = Guid.NewGuid(), ScheduleAt = DateTime.Now, Reason = "control", Status = "canceled", Notes = "" },
            new Appointment { Id = Guid.NewGuid(), PetId = Guid.NewGuid(), ScheduleAt = DateTime.Now, Reason = "control", Status = "canceled", Notes = "" },
            new Appointment { Id = Guid.NewGuid(), PetId = Guid.NewGuid(), ScheduleAt = DateTime.Now, Reason = "cirugia", Status = "completed", Notes = "" },
            new Appointment { Id = Guid.NewGuid(), PetId = Guid.NewGuid(), ScheduleAt = DateTime.Now, Reason = "cirugia", Status = "no show", Notes = "" },
            
            
        };
        private static (int page, int limit) NormalizePage(int? page, int? limit)  {
            var p = page.GetValueOrDefault(1); if (p < 1) p = 1;
            var l = limit.GetValueOrDefault(10); if (l < 1) l = 10; if (l > 100) l = 100;
            return (p, l);
        }
        private static IEnumerable<T> OrderByProp<T>(IEnumerable<T> src, string? sort, string? order) {
            if (string.IsNullOrWhiteSpace(sort)) return src;
            var prop = typeof(T).GetProperty(sort, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (prop is null) return src;
            return string.Equals(order, "asc", StringComparison.OrdinalIgnoreCase)
                ? src.OrderBy(x => prop.GetValue(x))
                :src.OrderByDescending(x => prop.GetValue(x));
        }

        // GET api/appointments
        [HttpGet]
        public IActionResult GetAll(
            [FromQuery] int? page,
            [FromQuery] int? limit,
            [FromQuery] string? sort,     
            [FromQuery] string? order,    
            [FromQuery] string? q      

        )
        {
            var (p, l) = NormalizePage(page, limit);

            IEnumerable<Appointment> query = _appointments;

            //ordenamiento
            query = OrderByProp(query, sort, order);
            //paginación
            var total = query.Count();
            var data = query.Skip((p - 1) * l).Take(l).ToList();
            return Ok(new
            {
                data,
                meta = new { page = p, limit = l, total }
            });
        }
        //GET api/appointments/{id}
        [HttpGet("{id:guid}")]
        public ActionResult<Appointment> GetOne(Guid id)
        {
            var appointment = _appointments.FirstOrDefault(a => a.Id == id);
            return appointment is null
                ? NotFound(new { error = "Appointment not found", status = 404 })
                : Ok(appointment);
        }
        //POST api/appointment
        [HttpPost]
        public ActionResult<Appointment> Create([FromBody] CreateAppointmentDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                PetId = Guid.NewGuid(),
                ScheduleAt = dto.ScheduleAt,
                Reason = dto.Reason.Trim(),
                Status = dto.Status.Trim(),
                Notes = dto.Notes.Trim()
            };
            _appointments.Add(appointment);
            return CreatedAtAction(nameof(GetOne), new { id = appointment.Id }, appointment);
        }
        //PUT api/appointment/{id}
        [HttpPut("{id:guid}")]
        public ActionResult<Appointment> Update(Guid id, [FromBody] UpdateAppointmentDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            var index = _appointments.FindIndex(a => a.Id == id);
            if (index == -1)
                return NotFound(new { error = "Appointment not found", status = 404 });
            var updated = new Appointment
            {
                Id = id,
                PetId = dto.PetId,
                ScheduleAt = dto.ScheduleAt,
                Reason = dto.Reason.Trim(),
                Status = dto.Status.Trim(),
                Notes = dto.Notes.Trim(),
            };
            _appointments[index] = updated;
            return Ok(updated);
        }
        //DELETE api/appointment/{id}
        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid id)
        {
            var removed = _appointments.RemoveAll(a => a.Id == id);
            return removed == 0
                ? NotFound(new { error = "Appointment not found", status = 404 })
                : NoContent();
        }

    }

}



