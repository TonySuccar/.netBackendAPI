using Microsoft.EntityFrameworkCore;
using TonySuccarBackendAssessment.Data;
using TonySuccarBackendAssessment.Services;
using TonySuccarBackendAssessment.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add application logging
builder.Services.AddApplicationLogging(builder.Configuration);

// register application services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IOtpService, OtpService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Add request logging middleware early in the pipeline
app.UseRequestLogging();

app.UseAuthorization();

app.MapControllers();

app.Run();
