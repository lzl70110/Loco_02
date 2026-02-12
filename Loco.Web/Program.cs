
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Localization;
using Loco.Data;
using Loco.Service.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<LocoDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<IdentityUser>(o =>
{
    o.SignIn.RequireConfirmedAccount = false;
    o.Password.RequireDigit = false;
    o.Password.RequireLowercase = false;
    o.Password.RequireUppercase = false;
    o.Password.RequireNonAlphanumeric = false;
    o.Password.RequiredLength = 6;
}).AddRoles<IdentityRole>().AddEntityFrameworkStores<LocoDbContext>();

builder.Services.AddScoped<ILocomotiveService, LocomotiveService>();

builder.Services.AddLocalization();
builder.Services.AddControllersWithViews().AddViewLocalization().AddDataAnnotationsLocalization(o=>{o.DataAnnotationLocalizerProvider=(t,f)=>f.Create(typeof(SharedResource));});
builder.Services.AddRazorPages();

var cultures = new[] { "bg-BG", "en-US" };
var loc = new RequestLocalizationOptions().SetDefaultCulture("bg-BG").AddSupportedCultures(cultures).AddSupportedUICultures(cultures);
loc.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider());

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRequestLocalization(loc);
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapControllerRoute(name:"default",pattern:"{controller=Locomotives}/{action=Index}/{id?}");
app.Run();

public class SharedResource {}
