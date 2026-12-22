using Npgsql;
using NmdBooking.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Conexiunea la PostgreSQL (setările sunt în appsettings.json)
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Lipsește ConnectionStrings:Default din appsettings.json");
builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));
builder.Services.AddSingleton<BookingRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Permite frontend-ului React (alt port) să apeleze API-ul
var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? new[] { "http://localhost:5173" };
builder.Services.AddCors(o => o.AddPolicy("frontend", p => p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("frontend");
app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger"));

app.Run();
