using hello2.DataBase;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// va instancé AppDbContext pour les autres claases (fach chi clas kayhtaj appdbco hada kaysaybo wkayrbto b sqlServe) 
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

//
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.AllowAnyOrigin() //authorisation any domain soit localhost soit any server
                   .AllowAnyHeader() //authorisation any header
                   .AllowAnyMethod(); // authorisation des http methiodes
        });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

app.MapGet("/test-db", (AppDbContext db) =>
{
    return db.Database.CanConnect()
        ? Results.Ok("DB Connected ")
        : Results.BadRequest("DB NOT Connected ");
});


app.Run();