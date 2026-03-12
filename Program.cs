using IMC.Data;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

var defaultCulture = new CultureInfo("pt-BR");
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(defaultCulture),
    SupportedCultures = new List<CultureInfo> { defaultCulture },
    SupportedUICultures = new List<CultureInfo> { defaultCulture }
};

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<IMCContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("IMCContext") ?? throw new InvalidOperationException("Connection string 'IMCContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

AppDomain.CurrentDomain.SetData("DataDirectory", AppContext.BaseDirectory);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseRequestLocalization(localizationOptions);

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<IMCContext>();
    context.Database.Migrate(); //cria o banco e as tabelas se elas não existirem
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Medidas}/{action=Index}/{id?}");

app.Run();
