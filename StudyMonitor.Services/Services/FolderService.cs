using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyMonitor.Services.Interfaces;

namespace StudyMonitor.Services.Services
{
    public class FolderService : IFolderService
    {
        // In-memory list of monitored folders for now
        private readonly List<string> _monitoredFolders = new();

        // Extensions you want to track
        private static readonly string[] AllowedExtensions =
            { ".mp4", ".avi", ".mkv", ".mov", ".pdf", ".docx", ".pptx" };

        public Task AddFolderAsync(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("Folder path cannot be empty.", nameof(folderPath));

            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException($"Folder '{folderPath}' does not exist.");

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
            // Return a copy so callers can’t modify internal list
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
