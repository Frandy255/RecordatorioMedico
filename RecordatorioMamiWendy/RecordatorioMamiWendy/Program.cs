using RecordatorioMamiWendy.Data;
using Microsoft.EntityFrameworkCore;
using RecordatorioMamiWendy.Controllers;
using RecordatorioMamiWendy.Services;
using RecordatorioMamiWendy.Interface;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<RecordatorioDbContext>(options => options.UseSqlite(
    builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Add services to the container.

builder.Services.AddControllers();

/*Agregamos la interfaz y el servicio juntos para que EntityFramework los relacione
esto sirve para la inyeccion de dependencias*/
builder.Services.AddScoped<IMedicamentoService, medicamentoService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();



app.Run();

