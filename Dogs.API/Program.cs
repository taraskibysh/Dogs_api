using System.Reflection;
using Dogs.BLL.Command;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using Dogs.BLL.Validator;
using Dogs.DAL.Context;
using Dogs.DAL.Repositories;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

var rateSettings = builder.Configuration.GetSection("RateLimiting");
builder.Services.AddRateLimiter(options => 
{

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddFixedWindowLimiter(policyName: rateSettings["PolicyName"] ?? "DefaultPolicy", limiterOptions =>
    {
       
        limiterOptions.PermitLimit = int.Parse(rateSettings["PermitLimit"] ?? "10");
        limiterOptions.Window = TimeSpan.FromSeconds(int.Parse(rateSettings["WindowSeconds"] ?? "1"));
        limiterOptions.QueueLimit = int.Parse(rateSettings["QueueLimit"] ?? "0");
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        
    });
});

builder.Services.AddDbContext<DogsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Dog API", Version = "v1" });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblies(
        Assembly.GetExecutingAssembly(),
        typeof(CreateDogCommandHandler).Assembly
    );
});

builder.Services.AddScoped<IDogRepository, DogRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddAutoMapper(cfg => { }, typeof(CreateDogCommandHandler).Assembly);

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssembly(typeof(CreateDogDtoValidator).Assembly);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<DogsDbContext>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Database init error");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Dogs API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers().RequireRateLimiting(rateSettings["PolicyName"] ?? "DefaultPolicy");

app.Run();
