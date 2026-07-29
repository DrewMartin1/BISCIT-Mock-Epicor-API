var builder = WebApplication.CreateBuilder(args);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBackend", policy =>
    {
        policy.WithOrigins("http://localhost:5003") // Backend api port
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddHttpClient();
builder.Services.AddControllers();

var app = builder.Build();

// use middleware
app.UseCors("AllowBackend");   // must be after Build()
app.UseAuthorization();
app.MapControllers();

app.Run();