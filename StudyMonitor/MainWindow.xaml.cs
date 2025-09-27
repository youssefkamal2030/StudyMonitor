using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;
using StudyMonitor.Services.Interfaces;
using StudyMonitor.Data.Models;
namespace StudyMonitor
{
    public partial class MainWindow : Window
    {
        private readonly IFolderService _folderService;
        private string? selectedFolderPath;
        private ObservableCollection<FileItem> fileItems;

        public MainWindow(IFolderService folderService)
        {
            _folderService = folderService;
            InitializeComponent();
            fileItems = new ObservableCollection<FileItem>();
            FilesDataGrid.ItemsSource = fileItems;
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
                await _folderService.MonitordirAsync(selectedFolderPath);
                
                // Update button state
                StartMonitoringButton.Content = "✅ Monitoring Active";
                StartMonitoringButton.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(40, 167, 69));
                StartMonitoringButton.IsEnabled = false;
                
                MessageBox.Show($"Started monitoring folder: {selectedFolderPath}", "Monitoring Started", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Please select a folder first.", "No Folder Selected", MessageBoxButton.OK, MessageBoxImage.Warning);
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
                        var fileItem = new FileItem();

                        string icon = GetFileIcon(fileInfo.Extension);
                        fileItem.Name = $"{icon} {fileInfo.Name}";
                        fileItem.Type = string.IsNullOrEmpty(fileInfo.Extension) ? "File" : fileInfo.Extension.TrimStart('.');
                        fileItem.Size = FormatFileSize(fileInfo.Length);
                        fileItem.IsCompleted = false;

                        fileItems.Add(fileItem);
                    }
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
    }

    
}