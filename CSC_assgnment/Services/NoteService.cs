using Domain.Interfaces;
using Domain.Models;

namespace CSC_assgnment.Services
{
    public class NoteService
    {
        private readonly INoteRepository _repo;

        public NoteService(INoteRepository repo)
        {
            _repo = repo;
        }

        public Task<Note> AddAsync(Note note) => _repo.AddAsync(note);
        public Task<IEnumerable<Note>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Note?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task UpdateAsync(Note note) => _repo.UpdateAsync(note);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
    }
}
