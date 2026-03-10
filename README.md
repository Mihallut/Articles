# Articles — веб-застосунок для роботи зі статтями та продуктами

## Структура проєкту

- **Articles.Domain** — моделі Article, Tag, Product
- **Articles.Application** — DTO для API
- **Articles.Infrastructure** — EF Core, DbContext, міграції (MS SQL Server)
- **Articles.Api** — REST API (CRUD статей, продукти з FakeStore)
- **Articles.Web** — MVC-інтерфейс (статті, продукти)

## Запуск

1. **База даних**: MS SQL Server (змініть рядок підключення в `Articles.Api/appsettings.json` за потреби).

2. **Застосуйте міграції**:
   ```
   dotnet ef database update --project Articles.Infrastructure --startup-project Articles.Api
   ```

3. **Запустіть Web API** (порт 5296):
   ```
   dotnet run --project Articles.Api
   ```
   При першому запуску продукти автоматично синхронізуються з https://fakestoreapi.com

4. **Запустіть MVC** (порт 5119):
   ```
   dotnet run --project Articles.Web
   ```

5. Відкрийте http://localhost:5119/articles або http://localhost:5119/products

## API (Swagger)

**Статті:**
- `GET /api/articles` — всі статті (query: `tag`, `search`)
- `GET /api/articles/{id}` — стаття за id
- `POST /api/articles` — створити
- `PUT /api/articles/{id}` — оновити
- `DELETE /api/articles/{id}` — видалити

**Продукти:**

- `GET /api/products` — список продуктів з БД
- `GET /api/products/{id}` — деталі продукту
- `POST /api/products/sync` — синхронізація з FakeStore API

Swagger: http://localhost:5296/swagger
