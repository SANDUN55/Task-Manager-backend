using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using TaskManagerApi.Data;
using TaskManagerApi.Models;

namespace TaskManagerApi.Controllers
{
    public class NotesController : ApiController
    {
        private readonly INoteRepository _noteRepository;

        public NotesController()
        {
            _noteRepository = GlobalConfiguration.Configuration.DependencyResolver.GetService(typeof(INoteRepository)) as INoteRepository;
        }

        // GET: api/notes
        [HttpGet]
        public async Task<IHttpActionResult> Get()
        {
            var notes = await _noteRepository.GetAllAsync();
            return Ok(notes);
        }

        // GET: api/notes/{id}
        [HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {
            var note = await _noteRepository.GetByIdAsync(id);
            if (note == null) return NotFound();
            return Ok(note);
        }

        // POST: api/notes
        [HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] NoteModel note)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _noteRepository.CreateAsync(note);
            return CreatedAtRoute("DefaultApi", new { id = note.Id }, note);
        }

        // DELETE: api/notes/{id}
        [HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var note = await _noteRepository.GetByIdAsync(id);
            if (note == null) return NotFound();
            await _noteRepository.DeleteAsync(id);
            return Ok();
        }
    }
}