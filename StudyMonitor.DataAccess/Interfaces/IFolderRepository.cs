using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudyMonitor.Data.Models;

namespace StudyMonitor.DataAccess.Interfaces
{
    public interface IFolderRepository
    {
        Task StoreFolderData(Folder Folder);
        Task<List<Folder>> GetAllFoldersAsync();
    }
}
