using Articles.Application.Interfaces.Services;
using Articles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Articles.Infrastructure;

public static class DataSeeder
{
    public static async Task SeedAsync(ArticlesDbContext db, IExternalProductSource externalSource, CancellationToken ct = default)
    {
        if (!await db.Products.AnyAsync(ct))
        {
            try
            {
                var fakeProducts = await externalSource.GetProductsAsync(ct);
                var syncedAt = DateTime.UtcNow;
                foreach (var fp in fakeProducts)
                {
                    db.Products.Add(new Product
                    {
                        ExternalId = fp.Id,
                        Title = fp.Title,
                        Price = fp.Price,
                        Description = fp.Description,
                        Category = fp.Category,
                        ImageUrl = fp.ImageUrl,
                        Rating = fp.Rating,
                        RatingCount = fp.RatingCount,
                        SyncedAt = syncedAt
                    });
                }
                await db.SaveChangesAsync(ct);
            }
            catch { /* External API unavailable */ }
        }

        if (!await db.Articles.AnyAsync(ct))
        {
            var tagAspnet = new Tag { Name = "aspnet" };
            var tagEf = new Tag { Name = "ef" };
            db.Tags.AddRange(tagAspnet, tagEf);
            await db.SaveChangesAsync(ct);

            db.Articles.AddRange(
                new Article { Title = "Перша стаття", Text = "Текст першої статті. ASP.NET Core — сучасний фреймворк.", CreatedAt = DateTime.UtcNow.AddDays(-2), IsPublished = true, Tags = [tagAspnet] },
                new Article { Title = "Друга стаття", Text = "Текст другої статті. Entity Framework Core спрощує роботу з БД.", CreatedAt = DateTime.UtcNow.AddDays(-1), IsPublished = true, Tags = [tagEf] },
                new Article { Title = "Чернетка статті", Text = "Ця стаття ще не опублікована.", CreatedAt = DateTime.UtcNow, IsPublished = false, Tags = [tagAspnet] });
            await db.SaveChangesAsync(ct);
        }
    }
}
