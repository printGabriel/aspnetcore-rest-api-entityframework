using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project2026.Data;

namespace Project2026.Configuration
{
    public static class DbContextConfiguration
    {
        public static WebApplicationBuilder AddDbContextConfiguration(this WebApplicationBuilder builder)
        {
            builder.Services.AddDbContext<ApiDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });


            return builder;
        }
    }
}
