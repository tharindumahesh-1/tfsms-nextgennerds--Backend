using Microsoft.EntityFrameworkCore;
using paymentManager.Data;
using paymentManager.Models;

namespace paymentManager.Extentions
{
    public static class EFCoreExtentions
    {
        public static IServiceCollection InjectDbContext(
            this IServiceCollection services,
            IConfiguration config)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                     options.UseSqlServer(config.GetConnectionString("DefaultConnection")));
            return services;
        }
    }
}
