using Microsoft.EntityFrameworkCore;
using DailyFocus.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Adiciona DbContext com SQLite
builder.Services.AddDbContext<DailyFocusContext>(options =>
    options.UseSqlite("Data Source=dailyfocus.db"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
