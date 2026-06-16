using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Project2026.Configuration
{
    public static class ApiConfiguration
    {
        public static WebApplicationBuilder AddApiConfiguration(this WebApplicationBuilder builder)
        {
            builder.Services.AddControllers()
                            .ConfigureApiBehaviorOptions(options =>
                            {
                                options.SuppressModelStateInvalidFilter = true;
                            });
            return builder;
        }
    }
}
