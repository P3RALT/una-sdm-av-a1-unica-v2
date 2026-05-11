using Microsoft.EntityFrameworkCore;
using PetroAtivo32427229.Models;    
using PetroAtivo32427229.Data;

var builder = WebApplication.CreateBuilder(args);
// SERVIÇOS
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=ativos.db"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "PetroAtivo API V1");
        c.RoutePrefix = string.Empty; // RAIZ
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();