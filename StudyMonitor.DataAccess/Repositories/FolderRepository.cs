using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudyMonitor.Data;
using StudyMonitor.Data.Models;
using StudyMonitor.DataAccess.Interfaces;

namespace StudyMonitor.DataAccess.Repositories
{
    public class FolderRepository : IFolderRepository
    {
        private readonly StudyMonitorDbContext _context;
        public FolderRepository(StudyMonitorDbContext context)
        {
            _context = context;
        }
        public Task StoreFolderPath(string folderPath)
        {
           if(folderPath == null)
                throw new ArgumentNullException(nameof(folderPath));
            var folder = new Folders { Path = folderPath };
            _context.Folders.Add(folder);
            _context.SaveChanges();
            return Task.CompletedTask;

        }
    }
}
