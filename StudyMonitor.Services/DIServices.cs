using Microsoft.Extensions.DependencyInjection;
using StudyMonitor.Services.Interfaces;
using StudyMonitor.Services.Services;

namespace StudyMonitor.Services
{
    public static class DIServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IFolderService, FolderService>();
            return services;
        }
    }
}
