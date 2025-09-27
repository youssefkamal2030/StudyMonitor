using System.Collections.Generic;
using System.Threading.Tasks;
using StudyMonitor.Data.Models;

namespace StudyMonitor.Services.Interfaces
{
    public interface IFolderService
    {
        Task MonitordirAsync(string folderPath);
        Task<List<string>> GetAllFilesInFolderAsync(string folderPath);
        Task<List<Folder>> GetAllFoldersAsync();
        Task RemoveFolderAsync(string folderPath);
        Task SaveFolderAsync(Folder folder);
    }
}
