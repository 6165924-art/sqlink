using Microsoft.EntityFrameworkCore;
using Service;
using auction.Core.Services;
using auction.Data;
using auction.Api;
// ודאי שיש לך את ה-using הזה עבור SignalR (החלפי בשם ה-Namespace של ה-Hub שלך אם הוא שונה)
// using auction.API.Hubs; 

var builder = WebApplication.CreateBuilder(args);

// 1. חיבור ל-SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. הגדרת SignalR
builder.Services.AddSignalR();

// 3. הגדרת CORS - מאפשר לאנגולר (פורט 4200) להתחבר לשרת
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // כתובת ה-Frontend שלך
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // חובה עבור SignalR
    });
});

// 4. DI – חיבור Service ל-Core
builder.Services.AddScoped<IAuctionService, AuctionService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// הגדרות Middleware - הסדר חשוב!
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 5. הפעלת ה-CORS (חייב להיות לפני Authorization)
app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();

// 6. מיפוי ה-SignalR Hub (החליפי את AuctionHub בשם הכתה שיצרת ב-Backend)
app.MapHub<AuctionHub>("/auctionHub");
app.Run();


//using auction.Data;
//using Microsoft.EntityFrameworkCore;
//using System;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.

//builder.Services.AddControllers();
//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//var app = builder.Build();  

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();
