using ABCRetailers.Models;
using ABCRetailers.Services;
using ABCRetailers.Services.Implementations;
using ABCRetailers.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Add Entity Framework with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add Identity with roles
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Register services
builder.Services.AddScoped<IDataStorageService, JsonFileStorageService>();
builder.Services.AddScoped<IFunctionsApi, FunctionsApiClient>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICartService, CartService>();

// Add HTTP context accessor for cart
builder.Services.AddHttpContextAccessor();


// Add HttpClient service - ADD THIS LINE
builder.Services.AddHttpClient();


var app = builder.Build();

// Initialize roles and admin user
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await InitializeRolesAndAdmin(services);
}

// Configure the HTTP request pipeline.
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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();

// Initialize roles and admin user
async Task InitializeRolesAndAdmin(IServiceProvider serviceProvider)
{
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    // Create roles
    string[] roleNames = { UserRoles.Admin, UserRoles.Customer };
    foreach (var roleName in roleNames)
    {
        var roleExist = await roleManager.RoleExistsAsync(roleName);
        if (!roleExist)
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    // Create admin user
    var adminUser = await userManager.FindByEmailAsync("admin@abcretailers.com");
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = "admin@abcretailers.com",
            Email = "admin@abcretailers.com",
            FirstName = "System",
            LastName = "Admin",
            EmailConfirmed = true
        };

        var createAdmin = await userManager.CreateAsync(adminUser, "Admin123!");
        if (createAdmin.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, UserRoles.Admin);
        }
    }

    // Create sample customer
    var customerUser = await userManager.FindByEmailAsync("customer@example.com");
    if (customerUser == null)
    {
        customerUser = new ApplicationUser
        {
            UserName = "customer@example.com",
            Email = "customer@example.com",
            FirstName = "John",
            LastName = "Doe",
            ShippingAddress = "123 Main St, City, State",
            EmailConfirmed = true
        };

        var createCustomer = await userManager.CreateAsync(customerUser, "Customer123!");
        if (createCustomer.Succeeded)
        {
            await userManager.AddToRoleAsync(customerUser, UserRoles.Customer);
        }
    }
}