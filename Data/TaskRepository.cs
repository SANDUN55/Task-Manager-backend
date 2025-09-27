using MongoDB.Driver;
using TaskManagerApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskManagerApi.Data
{
    public class TaskRepository : ITaskRepository
    {
        private readonly IMongoCollection<TaskModel> _tasks;

        public TaskRepository(MongoDbContext context)
        {
            _tasks = context.GetCollection<TaskModel>("tasks");
        }

        public async Task<List<TaskModel>> GetAllAsync()
        {
            return await _tasks.Find(_ => true).ToListAsync();
        }

        public async Task<TaskModel> GetByIdAsync(string id)
        {
            return await _tasks.Find(t => t.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(TaskModel task)
        {
            await _tasks.InsertOneAsync(task);
        }

        public async Task UpdateAsync(string id, TaskModel task)
        {
            await _tasks.ReplaceOneAsync(t => t.Id == id, task);
        }

        public async Task DeleteAsync(string id)
        {
            await _tasks.DeleteOneAsync(t => t.Id == id);
        }
    }
}