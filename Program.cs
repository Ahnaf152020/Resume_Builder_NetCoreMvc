using Microsoft.EntityFrameworkCore;
using ResumeBuilder.Models;
using QuestPDF.Infrastructure; 

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();


QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Resume}/{action=Index}/{id?}");

app.Run();