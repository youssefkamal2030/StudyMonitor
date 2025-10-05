using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Win32;
using StudyMonitor.Services.Interfaces;
using StudyMonitor.Data.Models;
namespace StudyMonitor
{
    public partial class MainWindow : Window
    {
        private readonly IFolderService _folderService;
        private string? selectedFolderPath;
        private ObservableCollection<StudyMonitor.Data.Models.FileItem> fileItems;
        private ObservableCollection<Folder> savedFolders;
        private DispatcherTimer? studyTimeUpdateTimer;

        public MainWindow(IFolderService folderService)
        {
            _folderService = folderService;
            InitializeComponent();
            fileItems = new ObservableCollection<StudyMonitor.Data.Models.FileItem>();
            savedFolders = new ObservableCollection<Folder>();
            FilesDataGrid.ItemsSource = fileItems;
            FoldersListBox.ItemsSource = savedFolders;
            
            // Load saved folders on startup
            LoadSavedFolders();
            
            // Handle window closing to stop monitoring
            this.Closing += MainWindow_Closing;
        }

        private async void SelectFolderButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFolderDialog
            {
                Title = "Select a folder to monitor",
                Multiselect = false
            };

            if (dialog.ShowDialog() == true)
            {
                selectedFolderPath = dialog.FolderName;
                SelectedFolderPath.Text = selectedFolderPath;
                SelectedFolderPath.FontStyle = FontStyles.Normal;
                SelectedFolderPath.Foreground = System.Windows.Media.Brushes.Black;

                RefreshButton.IsEnabled = true;
                
                await LoadFolderContents();
            }
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(selectedFolderPath))
            {
                await LoadFolderContents();
            }
        }

        private async void StartMonitoringButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(selectedFolderPath))
            {
                // Start monitoring the folder
                var result = await _folderService.MonitordirAsync(selectedFolderPath);
                
                // Update button states
                StartMonitoringButton.Content = "✅ Monitoring Active";
                StartMonitoringButton.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(40, 167, 69));
                StartMonitoringButton.IsEnabled = false;
                StopMonitoringButton.IsEnabled = true;
                
                // Update study times for all files
                await UpdateStudyTimesForFiles();
                
                // Start timer to periodically update study times
                StartStudyTimeUpdateTimer();
                
                MessageBox.Show($"Started monitoring folder: {selectedFolderPath}\n{result}", "Monitoring Started", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Please select a folder first.", "No Folder Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private async void StopMonitoringButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Stop monitoring
                await _folderService.StopMonitoringAsync();
                
                // Stop the study time update timer
                StopStudyTimeUpdateTimer();
                
                // Update button states
                StartMonitoringButton.Content = "🚀 Start Monitoring";
                StartMonitoringButton.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 107, 53));
                StartMonitoringButton.IsEnabled = true;
                StopMonitoringButton.IsEnabled = false;
                
                MessageBox.Show("Monitoring stopped successfully.", "Monitoring Stopped", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error stopping monitoring: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void FoldersListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (FoldersListBox.SelectedItem is Folder selectedFolder)
            {
                await LoadFolderFromSaved(selectedFolder);
            }
        }

        private async Task LoadSavedFolders()
        {
            try
            {
                var folders = await _folderService.GetAllFoldersAsync();
                savedFolders.Clear();
                
                foreach (var folder in folders)
                {
                    savedFolders.Add(folder);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading saved folders: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadFolderFromSaved(Folder folder)
        {
            try
            {
                fileItems.Clear();
                
                if (folder.Files != null && folder.Files.Any())
                {
                    foreach (var file in folder.Files)
                    {
                        fileItems.Add(file);
                    }
                }
                else
                {
                    // Load files from the folder path
                    var files = await _folderService.GetAllFilesInFolderAsync(folder.Path);
                    
                    foreach (var filePath in files)
                    {
                        var fileInfo = new System.IO.FileInfo(filePath);
                        var fileItem = new StudyMonitor.Data.Models.FileItem
                        {
                            Id = Guid.NewGuid(),
                            Name = $"{GetFileIcon(fileInfo.Extension)} {fileInfo.Name}",
                            Type = string.IsNullOrEmpty(fileInfo.Extension) ? "File" : fileInfo.Extension.TrimStart('.'),
                            Size = FormatFileSize(fileInfo.Length),
                            IsCompleted = false,
                            StudyTime = "00:00:00"
                        };
                        fileItems.Add(fileItem);
                    }
                }
                
                // Update the selected folder path
                selectedFolderPath = folder.Path;
                SelectedFolderPath.Text = selectedFolderPath;
                SelectedFolderPath.FontStyle = FontStyles.Normal;
                SelectedFolderPath.Foreground = System.Windows.Media.Brushes.Black;
                RefreshButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading folder: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadFolderContents()
        {
            try
            {
                fileItems.Clear();

                if (!string.IsNullOrEmpty(selectedFolderPath))
                {
                    // Get all files from the service
                    var files = await _folderService.GetAllFilesInFolderAsync(selectedFolderPath);

                    foreach (var filePath in files)
                    {
                        var fileInfo = new System.IO.FileInfo(filePath);
                        var fileItem = new StudyMonitor.Data.Models.FileItem
                        {
                            Id = Guid.NewGuid(),
                            Name = $"{GetFileIcon(fileInfo.Extension)} {fileInfo.Name}",
                            Type = string.IsNullOrEmpty(fileInfo.Extension) ? "File" : fileInfo.Extension.TrimStart('.'),
                            Size = FormatFileSize(fileInfo.Length),
                            IsCompleted = false,
                            StudyTime = "00:00:00"
                        };

                        fileItems.Add(fileItem);
                    }
                    
                    // Save the folder to the service
                    var folder = new Folder
                    {
                        Id = Guid.NewGuid(),
                        Name = Path.GetFileName(selectedFolderPath),
                        Path = selectedFolderPath,
                        Files = fileItems.ToList()
                    };
                    await _folderService.SaveFolderAsync(folder);
                    
                    // Refresh the sidebar
                    await LoadSavedFolders();
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Access denied to the selected folder.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading folder contents: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private string FormatFileSize(long bytes)
        {
            string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
            int counter = 0;
            decimal number = bytes;
            while (Math.Round(number, 1) >= 1000)
            {
                number /= 1024;
                counter++;
            }
            return $"{number:N1} {suffixes[counter]}";
        }

        private string GetFileIcon(string extension)
        {
            return extension?.ToLower() switch
            {
                ".txt" or ".md" or ".readme" => "📝",
                ".pdf" => "📄",
                ".doc" or ".docx" => "📄",
                ".xls" or ".xlsx" => "📊",
                ".ppt" or ".pptx" => "📈",
                ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".tiff" => "🖼️",
                ".mp4" or ".avi" or ".mkv" or ".mov" or ".wmv" or ".flv" => "🎬",
                ".mp3" or ".wav" or ".flac" or ".aac" or ".ogg" => "🎵",
                ".zip" or ".rar" or ".7z" or ".tar" or ".gz" => "🗜️",
                ".exe" or ".msi" => "⚙️",
                ".html" or ".htm" or ".css" or ".js" => "🌐",
                ".cs" or ".cpp" or ".c" or ".h" or ".py" or ".java" or ".php" => "💻",
                ".xml" or ".json" or ".yaml" or ".yml" => "📋",
                _ => "📄"
            };
        }

        private async Task UpdateStudyTimesForFiles()
        {
            try
            {
                foreach (var fileItem in fileItems)
                {
                    // Extract the actual file path from the name (remove the icon)
                    var fileName = fileItem.Name?.Substring(fileItem.Name.IndexOf(' ') + 1);
                    if (!string.IsNullOrEmpty(fileName) && !string.IsNullOrEmpty(selectedFolderPath))
                    {
                        var fullPath = Path.Combine(selectedFolderPath, fileName);
                        var studyTime = await _folderService.GetStudyTimeForFileAsync(fullPath);
                        fileItem.StudyTime = studyTime;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating study times: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void StartStudyTimeUpdateTimer()
        {
            studyTimeUpdateTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5) // Update every 5 seconds
            };
            studyTimeUpdateTimer.Tick += async (sender, e) => await UpdateStudyTimesForFiles();
            studyTimeUpdateTimer.Start();
        }

        private void StopStudyTimeUpdateTimer()
        {
            studyTimeUpdateTimer?.Stop();
            studyTimeUpdateTimer = null;
        }

        private async void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                // Stop monitoring and timer when window is closing
                await _folderService.StopMonitoringAsync();
                StopStudyTimeUpdateTimer();
            }
            catch (Exception ex)
            {
                // Log error but don't prevent window from closing
                Console.WriteLine($"Error during window closing: {ex.Message}");
            }
        }
    }

    
}