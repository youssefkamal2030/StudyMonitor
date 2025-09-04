
using StudyMonitor.Services.Services;
namespace StudyMinotor.test
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var folderService = new FolderService();
            await folderService.AddFolderAsync(@"D:\Learning\Getting started");

            var folders = await folderService.GetAllFoldersAsync();
            Console.WriteLine("Monitored folders:");
            folders.ForEach(Console.WriteLine);

            var files = await folderService.GetAllFilesInFolderAsync(@"D:\Learning\Getting started");
            Console.WriteLine("Files found:");
            int size = 0;
            foreach(var file in files)
            {
                Console.WriteLine(file);
                size++;
            }
            Console.WriteLine($"Total files found: {size}");


            await folderService.RemoveFolderAsync(@"D:\Learning\Getting started");
        }
    }
}
