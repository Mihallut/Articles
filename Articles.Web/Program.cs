var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("ArticlesApi", (sp, client) =>
{
    var baseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5296";
    if (!baseUrl.EndsWith("/")) baseUrl += "/";
    client.BaseAddress = new Uri(baseUrl);
});
builder.Services.AddScoped<Articles.Web.Services.ArticlesApiClient>();

builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Articles}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
