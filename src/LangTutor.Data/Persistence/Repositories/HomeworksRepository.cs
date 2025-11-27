using LangTutor.Data.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LangTutor.Data.Persistence.Repositories
{
    public class HomeworksRepository : IHomeworkRepository
    {
        private readonly LangTutorDbContext _context;

        public HomeworksRepository(LangTutorDbContext context)
        {
            _context = context;
        }

        public async Task<List<Homeworks>> GetAssignedHomeworkAsync(Guid studentId)
        {
            return await _context.Homeworks
                .Where(h => h.AssignedStudentId == studentId)
                .ToListAsync();
        }

        public async Task<List<Homeworks>> GetHomeworkToReviewAsync(Guid teacherId)
        {
            return await _context.Homeworks
                .Where(h => h.TeacherId == teacherId)
                .Include(h => h.Submissions)
                .Where(h => h.Submissions.Any(s => s.Status == SubmissionStatus.Submitted))
                .ToListAsync();
        }

        public async Task<Homeworks> GetHomeworkByIdAsync(Guid id)
        {
            return await _context.Homeworks.FindAsync(id);
        }

        public async Task AddHomeworkAsync(Homeworks homework)
        {
            await _context.Homeworks.AddAsync(homework);
            await _context.SaveChangesAsync();
        }

        public async Task AddSubmissionAsync(Submissions submission)
        {
            await _context.Submissions.AddAsync(submission);
            await _context.SaveChangesAsync();
        }

        public async Task<Submissions> GetSubmissionByIdAsync(Guid id)
        {
            return await _context.Submissions.FindAsync(id);
        }

        public async Task UpdateSubmissionAsync(Submissions submission)
        {
            _context.Submissions.Update(submission);
            await _context.SaveChangesAsync();
        }
    }
}
