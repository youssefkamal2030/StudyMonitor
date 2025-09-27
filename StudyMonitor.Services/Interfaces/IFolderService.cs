using System.Collections.Generic;
using System.Threading.Tasks;

namespace StudyMonitor.Services.Interfaces
{
    public interface IFolderService
    {
        Task MonitordirAsync(string folderPath);
        Task<List<string>> GetAllFilesInFolderAsync(string folderPath);
        Task<List<string>> GetAllFoldersAsync();
        Task RemoveFolderAsync(string folderPath);
    }
}
