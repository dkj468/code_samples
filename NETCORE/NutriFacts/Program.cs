using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using NutriFacts.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var objectSerializer = new ObjectSerializer(x => true);
BsonSerializer.RegisterSerializer(objectSerializer);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Database settings -- Also adds to DI container
builder.Services.AddOptions<NutriFactDbSetting>().Bind(builder.Configuration.GetSection("NutriFactDbSetting"));

// Register MongoClient
builder.Services.AddSingleton<IMongoClient>(serviceProvider =>
{
    var settings = serviceProvider.GetRequiredService<IOptions<NutriFactDbSetting>>().Value;
    try
    {
        var mongoClient = new MongoClient(settings.ConnectionString);
        return mongoClient;
    }
    catch(Exception ex) 
    { 
        Console.WriteLine(ex.ToString());
        return null;
    }
});

// register the database provider
builder.Services.AddScoped<IMongoDatabase>(serviceProvider =>
{
    var settings = serviceProvider.GetRequiredService<IOptions<NutriFactDbSetting>>().Value;
    var mongoClient = serviceProvider.GetRequiredService<IMongoClient>();
    try
    {
        var database = mongoClient.GetDatabase(settings.DatabaseName);
        return database;
    }
    catch(Exception ex)
    {
        Console.WriteLine(ex.ToString());
        return null;
    }
    
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("CORSPolicy", policy =>
    {
        policy
            .AllowAnyHeader()
            .AllowAnyOrigin()
            .AllowAnyMethod();


    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();
app.UseCors("CORSPolicy");

app.Run();
