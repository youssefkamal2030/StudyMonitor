using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudyMonitor.DataAccess.Interfaces
{
    public interface IFolderRepository
    {
        Task StoreFolderPath(string folderPath);
    }
}
