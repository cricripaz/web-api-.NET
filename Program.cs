using Microsoft.EntityFrameworkCore;
using testapi.Data;
// opcional si configuras el documento:
// using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// DB MySQL
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("MySqlConnection"),
        new MySqlServerVersion(new Version(8, 0, 36))
    ));

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(/* c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "testapi", Version = "v1" });
} */);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // /swagger
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
