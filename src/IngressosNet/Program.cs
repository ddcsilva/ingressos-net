using IngressosNet.Services;
using System.Globalization;
using IngressosNet.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<IngressosNetContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("IngressosNetConnection")));
builder.Services.AddScoped<Carrinho>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options => options.Cookie.Name = ".IngressosNet.Carrinho");
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

var app = builder.Build();
var cultura = CultureInfo.GetCultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Erro");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStatusCodePagesWithReExecute("/Erro/{0}");
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.MapControllerRoute("default", "{controller=Filmes}/{action=Index}/{id?}");

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IngressosNetContext>();
    await db.Database.MigrateAsync();
    await AppDbInitializer.SeedAsync(db);
}

app.Run();

public partial class Program;
