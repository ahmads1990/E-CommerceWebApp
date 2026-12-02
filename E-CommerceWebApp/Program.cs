using E_CommerceWebApp;
using E_CommerceWebApp.Models.Email;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
// explicit [Required] messages are localized; skip the implicit English ones for non-nullable strings
builder.Services.AddControllersWithViews(options =>
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true)
    .AddViewLocalization()
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(SharedResource)));

//Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDBContext>(options => 
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", ApplicationDBContext.Schema);
        sqlOptions.EnableRetryOnFailure(10, TimeSpan.FromSeconds(10), null);
    }));

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    // Configure user settings
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = true;
})
    .AddEntityFrameworkStores<ApplicationDBContext>();

//DP
builder.Services.AddScoped<IProductRepo, ProductRepo>();
builder.Services.AddSingleton<ImageService>();
builder.Services.AddScoped<ICategoryRepo, CategoryRepo>();
builder.Services.AddScoped<ILookupRepo, LookupRepo>();

builder.Services.AddScoped<ICartRepo, CartRepo>();
builder.Services.AddScoped<IOrderRepo, OrderRepo>();

// Application Services
builder.Services.AddScoped<E_CommerceWebApp.Services.Interfaces.ICartService, E_CommerceWebApp.Services.CartService>();
builder.Services.AddScoped<E_CommerceWebApp.Services.Interfaces.ICategoryService, E_CommerceWebApp.Services.CategoryService>();
builder.Services.AddScoped<E_CommerceWebApp.Services.Interfaces.IProductService, E_CommerceWebApp.Services.ProductService>();
builder.Services.AddScoped<E_CommerceWebApp.Services.Interfaces.IOrderService, E_CommerceWebApp.Services.OrderService>();
builder.Services.AddScoped<E_CommerceWebApp.Services.Interfaces.IAdminService, E_CommerceWebApp.Services.AdminService>();

builder.Services.AddTransient<IEmailSender, EmailSender>();
builder.Services.Configure<EmailServerSettings>(builder.Configuration.GetSection("EmailServerSettings"));

// Security
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(CustomPolicies.canAccessAdmin,
        policyBuilder => policyBuilder.RequireClaim(CustomClaims.IsAdmin));
});

// Third party login
// Google
builder.AddGoogleLoginProvider();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// friendly 404 / 403 pages in the store's design
app.UseStatusCodePagesWithReExecute("/Home/Status/{0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

// English + Arabic; the choice lives in the culture cookie set by HomeController.SetLanguage
app.UseRequestLocalization(SupportedCultures.Options());

app.UseRouting();
app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

await app.AddSeedDefaultUser();
app.Run();
