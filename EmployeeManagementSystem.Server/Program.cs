using EmployeeManagementSystem.Server.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

//var builder = WebApplication.CreateBuilder(args);
//// Add services to the container.

//builder.Services.AddControllers();
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("Con")));

//builder.Services.AddControllers().AddJsonOptions(options =>
//{
//    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
//});
//var app = builder.Build();

//app.UseDefaultFiles();
//app.MapStaticAssets();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowReactApp",
//        policy =>
//        {
//            policy.WithOrigins("http://localhost:7058") // Vite dev server
//                  .AllowAnyHeader()
//                  .AllowAnyMethod();
//        });
//});


//app.UseHttpsRedirection();
//app.UseCors("AllowAll");
//app.UseAuthorization();

//app.MapControllers();

//app.MapFallbackToFile("/index.html");

//app.Run();

var builder = WebApplication.CreateBuilder(args);

// 1. Database Connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Con")));

// 2. Add CORS (Oboshoy builder.Build() er upore thakbe)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.AllowAnyOrigin() // Ekhonkar moto sob origin allow kora holo jate error na ase
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 3. Controllers with JSON Cycle Handling
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

builder.Services.AddOpenApi();

var app = builder.Build();

// 4. Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// 5. Static Files (Image dekhar jonno dorkar)
app.UseStaticFiles();

// 6. Use CORS (Oboshoy UseAuthorization er age)
app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

// Default fallback
app.MapFallbackToFile("/index.html");

app.Run();

