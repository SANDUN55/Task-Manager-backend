using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using TaskManagerApi.Data;
using TaskManagerApi.Models;

namespace TaskManagerApi.Controllers
{
    public class TasksController : ApiController
    {
        private readonly ITaskRepository _taskRepository;

        public TasksController()
        {
            _taskRepository = GlobalConfiguration.Configuration.DependencyResolver.GetService(typeof(ITaskRepository)) as ITaskRepository;
        }

        // GET: api/tasks
        [HttpGet]
        public async Task<IHttpActionResult> Get()
        {
            var tasks = await _taskRepository.GetAllAsync();
            return Ok(tasks);
        }

        // GET: api/tasks/{id}
        [HttpGet]
        public async Task<IHttpActionResult> Get(string id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        // POST: api/tasks
        [HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] TaskModel task)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            await _taskRepository.CreateAsync(task);
            return CreatedAtRoute("DefaultApi", new { id = task.Id }, task);
        }

        // PUT: api/tasks/{id}
        [HttpPut]
        public async Task<IHttpActionResult> Put(string id, [FromBody] TaskModel task)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var existing = await _taskRepository.GetByIdAsync(id);
            if (existing == null) return NotFound();
            task.Id = id;  // Ensure ID isn't changed
            await _taskRepository.UpdateAsync(id, task);
            return Ok(task);
        }

        // DELETE: api/tasks/{id}
        [HttpDelete]
        public async Task<IHttpActionResult> Delete(string id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return NotFound();
            await _taskRepository.DeleteAsync(id);
            return Ok();
        }
    }
}