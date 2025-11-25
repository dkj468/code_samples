using System.Web.Http;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//foreach (var formatter in GlobalConfiguration.Configuration.Formatters)
//{
//    Console.WriteLine(formatter.GetType().FullName);
//}


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
