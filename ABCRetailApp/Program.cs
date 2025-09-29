var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

// Read Azure Storage connection strings
string storageConn = builder.Configuration["AzureStorage:ConnectionString"]
    ?? throw new Exception("AzureStorage connection string is missing.");
string filesConn = builder.Configuration["AzureFiles:ConnectionString"]
    ?? throw new Exception("AzureFiles connection string is missing.");
string shareName = builder.Configuration["AzureFiles:ShareName"] ?? "logs";

// Register the AzureStorageService as a singleton
builder.Services.AddSingleton(new ABCRetailApp.Services.AzureStorageService(
    tableConn: storageConn,
    blobConn: storageConn,
    queueConn: storageConn,
    fileConn: filesConn
));

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Map default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
