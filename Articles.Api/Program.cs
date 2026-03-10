using Articles.Api.Middlewares;
using Articles.Application;
using Articles.Application.Interfaces.Services;
using Articles.Application.Services;
using Articles.Infrastructure;
using Articles.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<GlobalExceptionHandlingMiddleware>();

builder.Services.AddHttpClient<IExternalProductSource, FakeStoreProductSource>();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection")!);

builder.Services.AddScoped<IArticlesService, ArticlesService>();
builder.Services.AddScoped<ITagsService, TagsService>();
builder.Services.AddScoped<IProductsService, ProductsService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ArticlesDbContext>();
    await db.Database.MigrateAsync();

    var externalSource = scope.ServiceProvider.GetRequiredService<IExternalProductSource>();
    await DataSeeder.SeedAsync(db, externalSource);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();
