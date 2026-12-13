using Common.Interfaces;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Presentation.Services.DocumentGeneration;
using Presentation.Services.DocumentGeneration.Factory;
using Presentation.Services.DocumentStorage;
using Presentation.Services.DocumentStorage.Interface;
using QuestPDF.Fluent;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<EventDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IEventRepository, EventDbRepository>();

var storageMode = builder.Configuration["DocumentStorage:Mode"];

switch (storageMode)
{
    case "Hosted":
        builder.Services.AddScoped<IDocumentStorage, HostedDocumentStorage>();
        break;
    case "NoSave":
        builder.Services.AddScoped<IDocumentStorage, NoSaveDocumentStorage>();
        break;

    default:
        throw new Exception($"Invalid DocumentStorage mode: {storageMode}");
}

QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

builder.Services.AddScoped<DocumentGenerationService>();
builder.Services.AddScoped<EventDocumentFactory>();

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
    pattern: "{controller=Events}/{action=Index}/{id?}");

app.Run();
