using Data;
using Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<GesApprvDbContext>();

builder.Services.AddScoped<IApprovisionnementService, ApprovisionnementService>();
builder.Services.AddScoped<IFournisseurService, FournisseurService>();
builder.Services.AddScoped<IArticleService, ArticleService>();

builder.Services.AddControllersWithViews();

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
    pattern: "{controller=Approvisionnement}/{action=Index}");

app.Run();
