using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using practicaExamenViernes.Data;
using practicaExamenViernes.Helpers;
using practicaExamenViernes.Repositories;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddTransient<CharlasRepository>();
builder.Services.AddTransient<HelperConvertirFoto>();

string connectionString = builder.Configuration.GetConnectionString("Sql");
builder.Services.AddDbContext<CharlasContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
}

app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", context =>
{
    context.Response.Redirect("/scalar");
    return Task.CompletedTask;
});

app.UseHttpsRedirection();
app.UseStaticFiles();

// OPCIÓN ALTERNATIVA: sirve la carpeta Images desde la raíz del proyecto
// (usar si no existe wwwroot)
//string carpetaImagenes = Path.Combine(builder.Environment.ContentRootPath, "Images");
//if (!Directory.Exists(carpetaImagenes))
//    Directory.CreateDirectory(carpetaImagenes);
//app.UseStaticFiles(new StaticFileOptions
//{
//    FileProvider = new PhysicalFileProvider(carpetaImagenes),
//    RequestPath = "/Images"
//});

app.UseAuthorization();
app.MapControllers();
app.Run();