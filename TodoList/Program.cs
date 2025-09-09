using Application;
using Domain;
using Infra;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddCors(options =>
{
    options.AddPolicy("AcessoFront", policy =>
    {
        policy.WithOrigins("https://localhost:7109")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IGerenciador, GerenciadorBLL>();
builder.Services.AddScoped<IConfig, Config>();


var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AcessoFront");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
