using EvaHelp.Data;
using EvaHelp.Models;
using EvaHelp.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddScoped<IPasswordService, PasswordService>();


// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IFoodItemRepository, FoodItemRepository>();
builder.Services.AddScoped<IBundlePlanner, BundlePlanner>();
// Counting
builder.Services.AddSingleton<ICombinationCalculator, CombinationCalculator>();
builder.Services.AddSingleton<IPermutationCalculator, PermutationCalculator>();
builder.Services.AddSingleton<IMultiplicationPrincipleCalculator, MultiplicationPrincipleCalculator>();
builder.Services.AddSingleton<ICombinationEnumerator, CombinationEnumerator>();

// Bundle planning
builder.Services.AddSingleton<IUsableStockSelector, UsableStockSelector>();
builder.Services.AddSingleton<IBundleRankingStrategy, CoverageFirstRanking>();
builder.Services.AddSingleton<IBundleSuggester, BundleSuggester>();
builder.Services.AddScoped<IBundlePlanner, BundlePlanner>();

// Food inventory
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IFoodItemRepository, FoodItemRepository>();
builder.Services.AddScoped<IInventoryLogReader, InventoryLogRepository>();
builder.Services.AddScoped<IInventoryLogStore, InventoryLogRepository>();
builder.Services.AddSingleton<IFoodItemChangeDetector, FoodItemChangeDetector>();
builder.Services.AddScoped<IInventoryLogWriter, InventoryLogWriter>();
builder.Services.AddScoped<IFoodInventoryService, FoodInventoryService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// Add Identity services? and password requirement
builder.Services.AddIdentity<Users, IdentityRole>(options => 
{ 
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireDigit = true;
    options. Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = false;
    options.SignIn.RequireConfirmedEmail = false;
    options.SignIn.RequireConfirmedPhoneNumber = false;
    options.SignIn.RequireConfirmedAccount = false;

})
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
