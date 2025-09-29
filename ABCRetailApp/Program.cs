using ABCRetailApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

// Register AzureStorageService with your connection strings
builder.Services.AddSingleton(new AzureStorageService(
    builder.Configuration["Azure:TableConn"],
    builder.Configuration["Azure:BlobConn"],
    builder.Configuration["Azure:QueueConn"],
    builder.Configuration["Azure:FileConn"]
));

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
