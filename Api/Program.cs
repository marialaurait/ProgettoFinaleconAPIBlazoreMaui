using Microsoft.EntityFrameworkCore;
using Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container. 
var conn = builder.Configuration.GetConnectionString("StrConn") ?? throw new ArgumentException(nameof(args));

builder.Services.AddDbContext<ScuolaDbContext>(options => options.UseSqlServer(conn));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//---MMMM
builder.Services.AddCors(o => o.AddPolicy("AllowPolicy", 
                         r => r.AllowAnyMethod()
                               .AllowAnyOrigin()
                               .AllowAnyHeader()
                          )
);

//-----finMMMM


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

//Cors policy  -aggiunto Moussa 
app.UseCors("AllowPolicy");
//fine Cors policy


app.UseAuthorization();

app.MapControllers();

app.Run();
