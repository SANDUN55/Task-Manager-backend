using MongoDB.Driver;
using TaskManagerApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskManagerApi.Data
{
    public class NoteRepository : INoteRepository
    {
        private readonly IMongoCollection<NoteModel> _notes;

        public NoteRepository(MongoDbContext context)
        {
            _notes = context.GetCollection<NoteModel>("notes");
        }

        public async Task<List<NoteModel>> GetAllAsync()
        {
            return await _notes.Find(_ => true).ToListAsync();
        }

        public async Task<NoteModel> GetByIdAsync(string id)
        {
            return await _notes.Find(n => n.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(NoteModel note)
        {
            await _notes.InsertOneAsync(note);
        }

        public async Task DeleteAsync(string id)
        {
            await _notes.DeleteOneAsync(n => n.Id == id);
        }
    }
}