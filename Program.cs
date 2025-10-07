

using Api_Spotify_29_09_25.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// Configura a conexão com o banco (ajuste sua string de conexão no appsettings.json)
builder.Services.AddDbContext<SpotifyDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoPadrao"))
);

// Configura CORS para permitir qualquer origem (ajuste conforme desejar)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger para ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Serve arquivos estáticos da pasta wwwroot
app.UseStaticFiles();

// Serve arquivos estáticos da subpasta wwwroot/musicas em /musicas
// app.UseStaticFiles(); // para wwwroot

// app.UseStaticFiles(new StaticFileOptions
// {
//     FileProvider = new PhysicalFileProvider(
//         Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "musicas")),
//     RequestPath = "/musicas"
// });


app.UseCors("PermitirTudo");

app.UseAuthorization();

app.MapControllers();

app.Run();