using Microsoft.EntityFrameworkCore;
using PlatformService;
using PlatformService.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// dbcontext
builder.Services.AddDbContext<AppDataContext>(options =>
{
    options.UseInMemoryDatabase("PlatformDB");
});

// Automapper
builder.Services.AddAutoMapper(typeof(Program));
// PlatformRepo service
builder.Services.AddScoped<IPlatformRepo, PlatformRepo>();



var app = builder.Build();

// Configure the HTTP request pipeline.

// exception middleware
app.UseMiddleware<ExceptionMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseAuthorization();

app.MapControllers();

// migrate the database and seed it 

try
{
    var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDataContext>();
    //await context.Database.MigrateAsync();
    await Seed.SeedDatabase(context);
}
catch (Exception ex)
{
    var _logger = app.Services.GetRequiredService<ILogger<Program>>();
    _logger.LogError(ex, "Error occoured while applying migrations");
}

app.Run();
