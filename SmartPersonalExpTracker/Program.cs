using SmartPersonalExpTracker.Infrastructure;
using SmartPersonalExpTracker.Core;
using SmartPersonalExpTracker.Middlewares;
using SmartPersonalExpTracker.Core.Mappers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Add automapper service
builder.Services.AddAutoMapper(typeof(ApplicationUserMappingProfile).Assembly);

//Adding Infrastructure Service
builder.Services.AddInfrastructure();
builder.Services.AddCore();

var app = builder.Build();

//Middleware
app.UseExceptionHandlingMiddleware();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
