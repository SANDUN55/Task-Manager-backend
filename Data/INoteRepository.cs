using TaskManagerApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskManagerApi.Data
{
    public interface INoteRepository
    {
        Task<List<NoteModel>> GetAllAsync();

        Task<NoteModel> GetByIdAsync(string id);

        Task CreateAsync(NoteModel note);

        Task DeleteAsync(string id);
    }
}