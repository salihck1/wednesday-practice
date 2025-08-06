var builder = WebApplication.CreateBuilder(args);

// ✅ Add support for controllers
builder.Services.AddControllers();

// Optional: Swagger support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger setup
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// ✅ Map controller routes
app.MapControllers();

app.Run();
