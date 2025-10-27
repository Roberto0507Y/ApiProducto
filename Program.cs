using Microsoft.EntityFrameworkCore;
using TiendaApi.Data;
using TiendaApi.Repositories;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

var provider = configuration.GetValue<string>("DatabaseProvider")?.ToLower() ?? "sqlserver";
var connectionString = provider == "mysql"
    ? configuration.GetConnectionString("MySql")
    : configuration.GetConnectionString("SqlServer");

if (provider == "mysql")
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
}
else
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(connectionString));
}

builder.Services.AddScoped<IProductRepository, ProductRepository>();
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
