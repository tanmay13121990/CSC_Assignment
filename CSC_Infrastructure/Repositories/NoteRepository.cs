using CSC_Infrastructure.Data;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CSC_Infrastructure.Repositories
{
    public class NoteRepository : INoteRepository
    {
        private readonly NotesDbContext _db;

        public NoteRepository(NotesDbContext db)
        {
            _db = db;
        }

        public async Task<Note> AddAsync(Note note)
        {
            _db.Notes.Add(note);
            await _db.SaveChangesAsync();
            return note;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _db.Notes.FindAsync(id);
            if (entity is not null)
            {
                _db.Notes.Remove(entity);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Note>> GetAllAsync()
        {
            return await _db.Notes
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<Note?> GetByIdAsync(int id)
        {
            return await _db.Notes.FindAsync(id);
        }

        public async Task UpdateAsync(Note note)
        {
            _db.Notes.Update(note);
            await _db.SaveChangesAsync();
        }

    }
}
