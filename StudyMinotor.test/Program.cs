
using Microsoft.Extensions.DependencyInjection;
using Moq;
using StudyMonitor.DataAccess.Interfaces;
using StudyMonitor.Services.Interfaces;
using StudyMonitor.Services.Services;
using Xunit;

namespace StudyMinotor.test
{
    public class FolderServiceTests
    {
        [Fact]
        public void MonitorderAsync_AddsNewFolder()
        {
            var repoMock = new Mock<IFolderRepository>();

            var services = new ServiceCollection();
            services.AddSingleton<IFolderRepository>(repoMock.Object);
            services.AddScoped<IFolderService, FolderService>();

            var provider = services.BuildServiceProvider();
            var svc = provider.GetRequiredService<IFolderService>();

            var temp = Path.GetTempPath();
            var folder = Path.Combine(temp, Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);

            try
            {
                svc.MonitordirAsync(folder).GetAwaiter().GetResult();
                var all = svc.GetAllFoldersAsync().GetAwaiter().GetResult();
                Assert.Contains(folder, all);
            }
            finally
            {
                Directory.Delete(folder, true);
            }
        }
    }
}
