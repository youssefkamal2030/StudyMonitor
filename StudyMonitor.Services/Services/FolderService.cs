using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyMonitor.Services.Interfaces;
using StudyMonitor.DataAccess.Interfaces;

namespace StudyMonitor.Services.Services
{
    public class FolderService : IFolderService
    {
        private readonly List<string> _monitoredFolders = new();
        private readonly IFolderRepository _folderRepository;

        private static readonly string[] AllowedExtensions =
            { ".mp4", ".avi", ".mkv", ".mov", ".pdf", ".docx", ".pptx" };

        public FolderService(IFolderRepository folderRepository)
        {
            _folderRepository = folderRepository;
        }

        public Task MonitordirAsync(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("Folder path cannot be empty.", nameof(folderPath));

            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException($"Folder '{folderPath}' does not exist.");
            _folderRepository.StoreFolderPath(folderPath);

            if (!_monitoredFolders.Contains(folderPath, StringComparer.OrdinalIgnoreCase))
                _monitoredFolders.Add(folderPath);

            return Task.CompletedTask;
        }

        public Task<List<string>> GetAllFilesInFolderAsync(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("Folder path cannot be empty.", nameof(folderPath));

            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException($"Folder '{folderPath}' does not exist.");

            var files = Directory
                .EnumerateFiles(folderPath, "*.*", SearchOption.AllDirectories)
                .Where(file => AllowedExtensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
                .ToList();

            return Task.FromResult(files);
        }

        public Task<List<string>> GetAllFoldersAsync()
        {
            return Task.FromResult(new List<string>(_monitoredFolders));
        }

        public Task RemoveFolderAsync(string folderPath)
        {
            _monitoredFolders.RemoveAll(f =>
                string.Equals(f, folderPath, StringComparison.OrdinalIgnoreCase));

            return Task.CompletedTask;
        }
    }
}
