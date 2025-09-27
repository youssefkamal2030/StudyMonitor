using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudyMonitor.Data;
using StudyMonitor.DataAccess.Interfaces;
using StudyMonitor.DataAccess.Repositories;

namespace StudyMonitor.DataAccess
{
    public static class DIDataAccess
    {
      public static IServiceCollection AddDataAccess (this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<StudyMonitorDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IFolderRepository,FolderRepository>();
            return services;
        }
    }
}
