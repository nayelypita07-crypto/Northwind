using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using NorthwindWeb.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddDbContext<NorthwindContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("NorthwindConnection")));

builder.Services.AddDbContext<ApplicationIdentityContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("NorthwindIdentity")));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationIdentityContext>();

builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.Zero;
});

var googleId     = builder.Configuration["Authentication:Google:ClientId"];
var googleSecret = builder.Configuration["Authentication:Google:ClientSecret"];

var auth = builder.Services.AddAuthentication();

if (!string.IsNullOrWhiteSpace(googleId)     && googleId     != "CONFIGURAR_EN_SECRETS" &&
    !string.IsNullOrWhiteSpace(googleSecret) && googleSecret != "CONFIGURAR_EN_SECRETS")
{
    auth.AddGoogle(o =>
    {
        o.ClientId     = googleId;
        o.ClientSecret = googleSecret;
        o.Events.OnRemoteFailure = ctx =>
        {
            ctx.HandleResponse();
            ctx.Response.Redirect("/Identity/Account/Login?error=cancelled");
            return System.Threading.Tasks.Task.CompletedTask;
        };
    });
}

builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();
builder.Services.AddTransient<IOrderNotificationService, OrderNotificationService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await NorthwindWeb.Security.IdentitySeed.RunAsync(
        app.Services, app.Configuration);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();
