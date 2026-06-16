using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Project2026.Configuration
{
    public static class CorsConfiguration
    {
        public static WebApplicationBuilder AddCorsConfiguration(this WebApplicationBuilder builder)
        {
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Development", builder =>
                            builder
                            .AllowAnyOrigin()
                            .AllowAnyMethod()
                            .AllowAnyHeader());

                options.AddPolicy("Production", builder =>
                            builder
                            .WithOrigins("https://localhost:9000")
                            .WithMethods("POST")
                            .AllowAnyHeader());
            });

            return builder;
        }
    }
}
