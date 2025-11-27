using LangTutor.Data.Persistence;
using LangTutor.Data.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LangTutor.Data.Extensions
{
    public static class DataLayerExtensions
    {
        public static IServiceCollection AddDataLayer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<LangTutorDbContext>(options =>
                options.UseInMemoryDatabase("LangTutorDb")); // TODO: Replace with PostgreSQL

            services.AddScoped<IHomeworkRepository, HomeworksRepository>();

            return services;
        }
    }
}
