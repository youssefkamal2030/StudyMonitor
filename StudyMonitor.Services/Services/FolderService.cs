using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyMonitor.Services.Interfaces;
using StudyMonitor.DataAccess.Interfaces;
using StudyMonitor.Data.Models;
using System.Management;

namespace StudyMonitor.Services.Services
{
    public class FolderService : IFolderService
    {
        private readonly List<string> _monitoredFolders = new();
        private readonly IFolderRepository _folderRepository;
        private readonly Dictionary<string, TimeSpan> _fileWatchTimes = new();
        private readonly Dictionary<int, string> _processToFileMap = new(); // Maps process ID to file path
        private readonly Dictionary<int, DateTime> _processStartTimes = new(); // Maps process ID to start time
        private ManagementEventWatcher? _currentWatcher;

        private List<string> AllowedExtensions = new List<string> { ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", ".pdf", ".docx", ".pptx" };
        private static readonly string[] VideoExtensions = { ".mp4", ".avi", ".mkv", ".mov" };

        public FolderService(IFolderRepository folderRepository)
        {
            _folderRepository = folderRepository;
        }

        public async Task<string> MonitordirAsync(string folderPath)
        {
            // Stop any existing monitoring
            await StopMonitoringAsync();
            
            string query = "SELECT * FROM Win32_ProcessStartTrace";
            _currentWatcher = new ManagementEventWatcher(query);

            _currentWatcher.EventArrived += (sender, e) =>
            {
                if (e.NewEvent["ProcessName"].ToString().Equals("VLC.exe", StringComparison.OrdinalIgnoreCase))
                {
                    uint vlcId = (uint)e.NewEvent["ProcessID"];
                    var startTime = DateTime.Now;
                    
                    Console.WriteLine($"VLC process started with ID: {vlcId} at {startTime}");

                    try
                    {
                        // Get the command line to extract the file path
                        string commandLineQuery = $"SELECT CommandLine FROM Win32_Process WHERE ProcessId = {vlcId}";
                        
                        using (var searcher = new ManagementObjectSearcher(commandLineQuery))
                        using (var results = searcher.Get())
                        {
                            foreach (ManagementObject obj in results)
                            {
                                var commandLine = obj["CommandLine"]?.ToString();
                                if (!string.IsNullOrEmpty(commandLine))
                                {
                                    Console.WriteLine($"VLC Command Line: {commandLine}");
                                    
                                    // Extract file path from command line
                                    var filePath = ExtractFilePathFromCommandLine(commandLine);
                                    
                                    if (!string.IsNullOrEmpty(filePath) && 
                                        filePath.StartsWith(folderPath, StringComparison.OrdinalIgnoreCase))
                                    {
                                        Console.WriteLine($"Tracking file: {filePath}");
                                        
                                        // Map process ID to file path and start time
                                        _processToFileMap[(int)vlcId] = filePath;
                                        _processStartTimes[(int)vlcId] = startTime;
                                        
                                        // Set up process exit monitoring
                                        try
                                        {
                                            var proc = System.Diagnostics.Process.GetProcessById((int)vlcId);
                                            proc.EnableRaisingEvents = true;
                                            
                                            proc.Exited += async (s, ev) =>
                                            {
                                                var endTime = DateTime.Now;
                                                var duration = endTime - startTime;
                                                
                                                Console.WriteLine($"VLC process {vlcId} exited at {endTime}, Duration: {duration}");
                                                
                                                // Update watch time for this specific file
                                                if (_processToFileMap.ContainsKey((int)vlcId))
                                                {
                                                    var trackedFilePath = _processToFileMap[(int)vlcId];

                                                if (_fileWatchTimes.ContainsKey(trackedFilePath))
                                                    {
                                                        _fileWatchTimes[trackedFilePath] += duration;
                                                    }
                                                    else
                                                    {
                                                        _fileWatchTimes[trackedFilePath] = duration;
                                                    }
                                                    
                                                    Console.WriteLine($"Updated watch time for {trackedFilePath}: {_fileWatchTimes[trackedFilePath]}");

                                                    // Save to DB
                                                    var updatedTime = _fileWatchTimes[trackedFilePath];
                                                    var folders = await _folderRepository.GetAllFoldersAsync();
                                                    var folder = folders.FirstOrDefault(f => trackedFilePath.StartsWith(f.Path, StringComparison.OrdinalIgnoreCase));
                                                    if (folder != null)
                                                    {
                                                        var fileName = Path.GetFileName(trackedFilePath);
                                                        var file = folder.Files.FirstOrDefault(fi => fi.Name.EndsWith(fileName));
                                                        if (file != null)
                                                        {
                                                            file.StudyTime = updatedTime.ToString(@"hh\:mm\:ss");
                                                            await _folderRepository.StoreFolderData(folder);
                                                        }
                                                    }

                                                    // Clean up mappings
                                                    _processToFileMap.Remove((int)vlcId);
                                                    _processStartTimes.Remove((int)vlcId);
                                                }
                                            };
                                        }
                                        catch (Exception procEx)
                                        {
                                            Console.WriteLine($"Error setting up process monitoring for {vlcId}: {procEx.Message}");
                                        }
                                        
                                        break; // Found the file, no need to continue
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error monitoring VLC process {vlcId}: {ex.Message}");
                    }
                }
            };
            
            _currentWatcher.Start();
            Console.WriteLine($"Listening for VLC start events in folder: {folderPath}");
            
            // Load existing watch times from DB for this folder and count videos
            var folders = await _folderRepository.GetAllFoldersAsync();
            var folder = folders.FirstOrDefault(f => string.Equals(f.Path, folderPath, StringComparison.OrdinalIgnoreCase));
            int totalVideos = 0;
            if (folder != null)
            {
                foreach (var file in folder.Files)
                {
                    var fileName = file.Name.Substring(file.Name.IndexOf(' ') + 1);
                    var ext = Path.GetExtension(fileName).ToLower();
                    if (VideoExtensions.Contains(ext))
                    {
                        totalVideos++;
                    }
                    if (TimeSpan.TryParse(file.StudyTime, out var ts))
                    {
                        var fullPath = Path.Combine(folder.Path, fileName);
                        _fileWatchTimes[fullPath] = ts;
                    }
                }
            }
            else
            {
                var files = await GetAllFilesInFolderAsync(folderPath);
                totalVideos = files.Count(f => VideoExtensions.Contains(Path.GetExtension(f).ToLower()));
            }
            
            return $"Monitoring started for {folderPath}. Total videos being tracked: {totalVideos}";
        }

        public Task StopMonitoringAsync()
        {
            if (_currentWatcher != null)
            {
                _currentWatcher.Stop();
                _currentWatcher.Dispose();
                _currentWatcher = null;
                Console.WriteLine("Monitoring stopped.");
            }
            
            // Clear all mappings when stopping
            _processToFileMap.Clear();
            _processStartTimes.Clear();
            
            return Task.CompletedTask;
        }

        private string? ExtractFilePathFromCommandLine(string commandLine)
        {
            try
            {
                // VLC command line typically looks like:
                // "C:\Program Files\VideoLAN\VLC\vlc.exe" "C:\path\to\video.mp4"
                // or with additional parameters:
                // "C:\Program Files\VideoLAN\VLC\vlc.exe" --option "C:\path\to\video.mp4"
                
                // Split by quotes to get all quoted arguments
                var parts = commandLine.Split('"');
                
                // Look for file paths (skip the first part which is usually the VLC executable)
                for (int i = 1; i < parts.Length; i += 2) // Every odd index should be a quoted argument
                {
                    if (i < parts.Length)
                    {
                        var potentialPath = parts[i].Trim();
                        
                        // Check if this looks like a file path
                        if (!string.IsNullOrEmpty(potentialPath) && 
                            (potentialPath.Contains(":\\") || potentialPath.StartsWith("\\\\")) &&
                            (potentialPath.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase) ||
                             potentialPath.EndsWith(".avi", StringComparison.OrdinalIgnoreCase) ||
                             potentialPath.EndsWith(".mkv", StringComparison.OrdinalIgnoreCase) ||
                             potentialPath.EndsWith(".mov", StringComparison.OrdinalIgnoreCase) ||
                             potentialPath.EndsWith(".wmv", StringComparison.OrdinalIgnoreCase) ||
                             potentialPath.EndsWith(".flv", StringComparison.OrdinalIgnoreCase) ||
                             potentialPath.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ||
                             potentialPath.EndsWith(".docx", StringComparison.OrdinalIgnoreCase) ||
                             potentialPath.EndsWith(".pptx", StringComparison.OrdinalIgnoreCase)))
                        {
                            return potentialPath;
                        }
                    }
                }
                
                // Alternative approach: look for file extensions in the command line
                var extensions = new[] { ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", ".pdf", ".docx", ".pptx" };
                foreach (var ext in extensions)
                {
                    var index = commandLine.IndexOf(ext, StringComparison.OrdinalIgnoreCase);
                    if (index > 0)
                    {
                        // Find the start of the path (look backwards for a quote or space)
                        var startIndex = index;
                        while (startIndex > 0 && commandLine[startIndex - 1] != '"' && commandLine[startIndex - 1] != ' ')
                        {
                            startIndex--;
                        }
                        
                        if (commandLine[startIndex - 1] == '"')
                        {
                            startIndex--; // Include the quote
                        }
                        
                        var endIndex = index + ext.Length;
                        if (endIndex < commandLine.Length && commandLine[endIndex] == '"')
                        {
                            endIndex++; // Include the closing quote
                        }
                        
                        var extractedPath = commandLine.Substring(startIndex, endIndex - startIndex).Trim('"');
                        
                        if (extractedPath.Contains(":\\") || extractedPath.StartsWith("\\\\"))
                        {
                            return extractedPath;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting file path from command line: {ex.Message}");
            }
            
            return null;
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

        public async Task<List<Folder>> GetAllFoldersAsync()
        { 
            return await _folderRepository.GetAllFoldersAsync();
        }

        public Task RemoveFolderAsync(string folderPath)
        {
            _monitoredFolders.RemoveAll(f =>
                string.Equals(f, folderPath, StringComparison.OrdinalIgnoreCase));

            return Task.CompletedTask;
        }
        public Task SaveFolderAsync(Folder folder)
        {
            if (folder == null)
                throw new ArgumentNullException(nameof(folder));
            return _folderRepository.StoreFolderData(folder);
        }

        public Task<string> GetStudyTimeForFileAsync(string filePath)
        {
            if (_fileWatchTimes.ContainsKey(filePath))
            {
                var timeSpan = _fileWatchTimes[filePath];
                return Task.FromResult(timeSpan.ToString(@"hh\:mm\:ss"));
            }
            return Task.FromResult("00:00:00");
        }
    }
}
