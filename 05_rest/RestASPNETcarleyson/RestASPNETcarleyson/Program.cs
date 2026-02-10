using RestASPNETcarleyson.Configurations;
using RestASPNETcarleyson.Repositories;
using RestASPNETcarleyson.Repositories.Implement;
using RestASPNETcarleyson.Services;
using RestASPNETcarleyson.Services.Implement;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogLogging();

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDataBaseConfiguration(builder.Configuration);
builder.Services.AddEvolveMigration(builder.Configuration, builder.Environment);

builder.Services.AddScoped<IPersonServices, PersonServicesImplent>();
builder.Services.AddScoped<IBookService, BookServicesImplement>();
builder.Services.AddScoped<PersonServicesImplentV2>();

builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));


var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
