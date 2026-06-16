using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project2026.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder
    .AddApiConfiguration()
    .AddCorsConfiguration()
    .AddSwaggerConfiguration()
    .AddDbContextConfiguration()
    .AddIdentityConfiguration();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("Developtment");
}
else
    app.UseCors("Production");

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
