using TaskManagerApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskManagerApi.Data
{
    public interface ITaskRepository
    {
        Task<List<TaskModel>> GetAllAsync();

        Task<TaskModel> GetByIdAsync(string id);

        Task CreateAsync(TaskModel task);

        Task UpdateAsync(string id, TaskModel task);

        Task DeleteAsync(string id);
    }
}