using Microsoft.EntityFrameworkCore;
using ProgettoFinale.Services;
using ProgettoFinale;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();



//aggiuntoINIZIO    
//Data Source=LAPTOP-KTBHCCJK\SQLEXPRESS;Initial Catalog=Azienda_Db;Integrated Security=True;Trust Server Certificate=True
// Add services to the container.
builder.Services.AddControllersWithViews();

//aggiunto con ApplicationProfile.cs per configurare automapper e il contesto del database
//builder.Services.AddAutomapperConfiguration(builder.Configuration);


string conn = builder.Configuration.GetConnectionString("StrConn")
    ?? throw new InvalidOperationException("Connection string 'StrCon' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(conn));

//aggiunto
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
