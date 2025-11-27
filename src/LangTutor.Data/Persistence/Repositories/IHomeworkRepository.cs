using LangTutor.Data.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LangTutor.Data.Persistence.Repositories
{
    public interface IHomeworkRepository
    {
        Task<List<Homework>> GetAllAsync();
        Task<Homework> GetByIdAsync(Guid id);
        Task AddAsync(Homework homework);
        Task UpdateAsync(Homework homework);
        Task DeleteAsync(Guid id);
    }
}
