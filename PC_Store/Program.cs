using PC_Store.Models;
using PC_Store.Data;

var builder = WebApplication.CreateBuilder(args);

// ---------------------- Services ----------------------
builder.Services.Configure<MyStoreDatabaseSettings>(
    builder.Configuration.GetSection("MyStoreDatabase"));

builder.Services.AddSingleton<MongoDBService>();

builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "PC Store API", Version = "v1" });
});

// for Angular (localhost:4200)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy
            .WithOrigins("http://localhost:4200") // Angular dev server
            .AllowAnyMethod()
            .AllowAnyHeader());
}); 

var app = builder.Build();

// ---------------------- Middleware ----------------------
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PC Store API v1");
    c.RoutePrefix = "swagger";
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Enable for Angular
app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers(); // API controllers
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
