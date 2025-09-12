using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Minggu5.Validators.User;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddNewtonsoftJson(options =>
{
    // contoh config
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
    options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
    options.SerializerSettings.Formatting = Newtonsoft.Json.Formatting.Indented;
}); ;
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
             .Where(e => e.Value.Errors.Count > 0)
             .ToDictionary(
                 kvp => NormalizeKey(kvp.Key),
                 kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
             );

        return new BadRequestObjectResult(new
        {
            status = false,
            message = "Validation failed",
            errors
        });
    };

    static string NormalizeKey(string key)
    {
        if (string.IsNullOrEmpty(key)) return key;

        // kalau key nya "$.age" → ambil "age"
        if (key.StartsWith("$.")) return key.Substring(2);

        // kalau properti DTO (Age) → bikin huruf kecil biar konsisten
        return char.ToLowerInvariant(key[0]) + key.Substring(1);
    }
});


// Konfigurasi Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/app.log", rollingInterval: RollingInterval.Day)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();


//panggil fluent validation
builder.Services.AddControllers()
    .AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<CreateUserValidator>());



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
