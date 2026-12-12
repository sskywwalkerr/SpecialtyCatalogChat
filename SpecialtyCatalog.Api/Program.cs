using Microsoft.EntityFrameworkCore;
using SpecialtyCatalog.Api.Data;
using SpecialtyCatalog.Api.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Контроллеры 
builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddCors(options => options.AddPolicy("ChatClient", policy =>
    policy.WithOrigins("http://localhost:5113", "https://localhost:7134")
        .AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// создание и наполение бд
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("ChatClient");
app.MapControllers();
app.MapHub<ChatHub>("/hubs/chat");

app.Run();
