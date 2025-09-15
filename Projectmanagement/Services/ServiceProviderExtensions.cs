using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Projectmanagement.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projectmanagement.Services
{
    public static class ServiceProviderExtensions
    {
        public static IServiceCollection AddDbContextAndServices(this IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=Projectmanager;Trusted_Connection=True;MultipleActiveResultSets=true"));            
            return services;
        }
    }
}
