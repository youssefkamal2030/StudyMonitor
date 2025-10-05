using System.Collections.Generic;
using System.Threading.Tasks;
using StudyMonitor.Data.Models;

namespace StudyMonitor.Services.Interfaces
{
    public interface IFolderService
    {
        Task<string> MonitordirAsync(string folderPath);
        Task StopMonitoringAsync();
        Task<List<string>> GetAllFilesInFolderAsync(string folderPath);
        Task<List<Folder>> GetAllFoldersAsync();
        Task RemoveFolderAsync(string folderPath);
        Task SaveFolderAsync(Folder folder);
        Task<string> GetStudyTimeForFileAsync(string filePath);
    }
}
