using In_MemoryDataEngine.Models;
using In_MemoryDataEngine.Services;
using In_MemoryDataEngine.Services.Logger;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var database = new Database("TestDB");
database.Logger.Subscribe(new TableLogger());
builder.Services.AddSingleton(database);
builder.Services.AddSingleton(database.Logger);
builder.Services.AddSingleton<DatabaseClient>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAngular");
app.UseAuthorization();
app.MapControllers();

app.Run();
