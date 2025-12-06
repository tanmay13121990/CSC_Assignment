

using Domain.Models;

namespace Domain.Interfaces
{
    public interface INoteRepository
    {
        Task<Note> AddAsync(Note note);
        Task<IEnumerable<Note>> GetAllAsync();
        Task<Note?> GetByIdAsync(int id);
        Task UpdateAsync(Note note);
        Task DeleteAsync(int id);
    }
}
