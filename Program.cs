using MinhaApi.Services;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// ...existing code...
builder.Services.AddControllers();
builder.Services.AddHttpClient<CepService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
// ...existing code...


if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.MapControllers();


app.Run();
