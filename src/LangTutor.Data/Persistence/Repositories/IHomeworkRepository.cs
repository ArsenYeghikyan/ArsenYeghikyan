using LangTutor.Data.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LangTutor.Data.Persistence.Repositories
{
    public interface IHomeworkRepository
    {
        Task<List<Homeworks>> GetAssignedHomeworkAsync(Guid studentId);
        Task<List<Homeworks>> GetHomeworkToReviewAsync(Guid teacherId);
        Task<Homeworks> GetHomeworkByIdAsync(Guid id);
        Task AddHomeworkAsync(Homeworks homework);
        Task AddSubmissionAsync(Submissions submission);
        Task<Submissions> GetSubmissionByIdAsync(Guid id);
        Task UpdateSubmissionAsync(Submissions submission);
    }
}
