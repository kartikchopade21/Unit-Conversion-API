using UnitConverter.Api.Services;
using UnitConverter.Api.Services.Strategies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // The NuGet package you just installed makes this work

// Register Conversion Strategies
builder.Services.AddScoped<IConversionStrategy, LinearConversionStrategy>();
builder.Services.AddScoped<IConversionStrategy, TemperatureConversionStrategy>();

// Register Main Service
builder.Services.AddScoped<IConversionService, ConversionService>();

// Build the app (This fixes the ASP0000 warning!)
var app = builder.Build(); 

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();