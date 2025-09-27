using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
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
        public async Task StoreFolderData(Folder Folder)
        {
           if(Folder == null)
                throw new ArgumentNullException(nameof(Folder));
            var FolderExists = _context.Folders.Any(f => f.Path == Folder.Path);
            if (FolderExists)
                throw new InvalidOperationException($"Folder with path '{Folder.Path}' already exists.");
           await _context.Folders.AddAsync(Folder);
            await _context.SaveChangesAsync();
            
        }
        public async Task<List<Folder>> GetAllFoldersAsync()
        {
            var folders = await _context.Folders.ToListAsync();
            return folders;
        }
      
    }
}
