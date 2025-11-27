using LangTutor.Data.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LangTutor.Data.Persistence.Repositories
{
    public class HomeworkRepository : IHomeworkRepository
    {
        private readonly LangTutorDbContext _context;

        public HomeworkRepository(LangTutorDbContext context)
        {
            _context = context;
        }

        public async Task<List<Homework>> GetAllAsync()
        {
            return await _context.Homeworks.ToListAsync();
        }

        public async Task<Homework> GetByIdAsync(Guid id)
        {
            return await _context.Homeworks.FindAsync(id);
        }

        public async Task AddAsync(Homework homework)
        {
            await _context.Homeworks.AddAsync(homework);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Homework homework)
        {
            _context.Homeworks.Update(homework);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var homework = await GetByIdAsync(id);
            if (homework != null)
            {
                _context.Homeworks.Remove(homework);
                await _context.SaveChangesAsync();
            }
        }
    }
}
