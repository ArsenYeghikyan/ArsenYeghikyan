using System.IO;
using System.Threading.Tasks;

namespace LangTutor.Data.Storage
{
    public interface IFileStorage
    {
        Task<string> SaveFileAsync(Stream stream, string fileName);
        Task<Stream> GetFileAsync(string fileName);
        Task DeleteFileAsync(string fileName);
    }
}
