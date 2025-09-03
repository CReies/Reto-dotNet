using Microsoft.EntityFrameworkCore;
using WebApplication1.Config;
using WebApplication1.Database;
using WebApplication1.Database.Interfaces;
using WebApplication1.Models.Persistence;
using WebApplication1.Repositories;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services;
using WebApplication1.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<Database>(options => options.UseSqlServer(builder.Configuration["SQLConnectionString"]));

builder.Services.AddScoped<IDatabase, Database>();
builder.Services.AddScoped<ICellsRepository, CellsRepository>();
builder.Services.AddTransient<IGetAvailableCellsService, GetAvailableCellsService>();
builder.Services.AddScoped<IOccupyCellService, OccupyCellService>();

builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection("RabbitMQ"));
builder.Services.AddSingleton<RabbitMqProducer>();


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
