using BackEnd.DataBase;
using BackEnd.Services;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity; 

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Configurando Swwager

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Configurando Banco de Dados


builder.Services.AddDbContext<ApplicationDbContext>( option => option.UseSqlite ("Data Source = cliente.db") );


// Configurando Identity
builder.Services.AddAuthorization();

builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// injeção de Depedencia do Controller


builder.Services.AddControllers();
builder.Services.AddScoped< IClienteService, ClienteServices > ();
builder.Services.AddScoped<IoSService, OsService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});




var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.MapIdentityApi<IdentityUser>();

app.MapControllers();






app.Run();
