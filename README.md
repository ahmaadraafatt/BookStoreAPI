# BookStore API

A RESTful Web API for managing a bookstore, built with **ASP.NET Core 9** and **Entity Framework Core 9** on **SQL Server**. It manages books, authors, and categories, supports a many-to-many relationship between books and authors, and includes a search endpoint with filtering and pagination.

## Features

- Full CRUD for **Books**, **Authors**, and **Categories**.
- Many-to-many relationship between Books and Authors, modeled with an explicit join entity and a composite key.
- Assign several authors to a book in one request, list the authors of a book, and remove an author from a book.
- **Search endpoint** with filtering by title, price range, and category, plus pagination.
- Input validation with Data Annotations on every DTO.
- Correct HTTP status codes: `201`, `204`, `400`, `404`, and `409 Conflict`.
- Deleting an author or category that is still linked to books is blocked with a `409 Conflict`.
- Async database access with `AsNoTracking` on read queries.
- EF Core migrations and Swagger / OpenAPI documentation.

## Technologies

- C#
- ASP.NET Core 9 Web API
- Entity Framework Core 9 (SQL Server / LocalDB)
- Swagger / Swashbuckle
- Git & GitHub

## Database Design

| Entity | Fields |
|---|---|
| `Book` | `BookId`, `Title`, `Description`, `Price`, `CategoryId`, `PublishedDate` |
| `Author` | `AuthorId`, `Name`, `Bio` |
| `Category` | `CategoryId`, `Name` |
| `BookAuthor` | `BookId`, `AuthorId` (composite primary key) |

Relationships:

- A Category has many Books, and each Book belongs to one Category (delete behavior: `Restrict`).
- Books and Authors are many-to-many through `BookAuthor`.

## API Endpoints

### Books

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Books` | Get all books |
| GET | `/api/Books/{id}` | Get a book by ID |
| POST | `/api/Books` | Create a book |
| PUT | `/api/Books/{id}` | Update a book |
| DELETE | `/api/Books/{id}` | Delete a book |
| POST | `/api/Books/{id}/authors` | Assign one or more authors to a book |
| GET | `/api/Books/{id}/authors` | Get the authors of a book |
| DELETE | `/api/Books/{id}/authors/{authorId}` | Remove an author from a book |
| GET | `/api/Books/search` | Search books with filters and pagination |

### Authors

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Authors` | Get all authors |
| GET | `/api/Authors/{id}` | Get an author by ID |
| POST | `/api/Authors` | Create an author |
| PUT | `/api/Authors/{id}` | Update an author |
| DELETE | `/api/Authors/{id}` | Delete an author (`409` if assigned to books) |

### Categories

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Categories` | Get all categories |
| GET | `/api/Categories/{id}` | Get a category by ID |
| POST | `/api/Categories` | Create a category |
| PUT | `/api/Categories/{id}` | Update a category |
| DELETE | `/api/Categories/{id}` | Delete a category (`409` if it has books) |

### Search books

**GET** `/api/Books/search`

| Parameter | Type | Description |
|---|---|---|
| `nameOfBook` | string | Filter by part of the title |
| `minPrice` | decimal | Minimum price |
| `maxPrice` | decimal | Maximum price |
| `categoryId` | int | Filter by category |
| `pageNumber` | int | Page number (default `1`) |
| `pageSize` | int | Items per page (default `10`, maximum `100`) |

Example:

```text
GET /api/Books/search?nameOfBook=clean&minPrice=10&maxPrice=100&categoryId=1&pageNumber=1&pageSize=10
```

Response:

```json
{
  "books": [ ],
  "totalCount": 25,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 3
}
```

A `400 Bad Request` is returned if `minPrice` is greater than `maxPrice`, if `pageNumber` or `pageSize` is less than 1, or if `pageSize` is greater than 100.

### Create a book

**POST** `/api/Books`

```json
{
  "title": "Clean Code",
  "description": "A handbook of agile software craftsmanship.",
  "price": 45.50,
  "categoryId": 1,
  "publishedDate": "2008-08-01T00:00:00"
}
```

### Assign authors to a book

**POST** `/api/Books/{id}/authors`

```json
{
  "authorIds": [1, 2]
}
```

Duplicate IDs are ignored, unknown author IDs return `400`, and if all the authors are already assigned to the book the API returns `409 Conflict`.

## Validation Rules

| DTO | Rules |
|---|---|
| Book | `Title` required (max 200), `Description` max 500, `Price` at least 0.01, `CategoryId` must be positive and must exist |
| Author | `Name` required (max 100), `Bio` max 1000 |
| Category | `Name` required (max 100) |
| Assign authors | `AuthorIds` must contain at least one ID |

## Getting Started

### Prerequisites

- .NET 9 SDK
- SQL Server LocalDB
- Visual Studio or Visual Studio Code

### Installation

1. Clone the repository:

```bash
git clone https://github.com/ahmaadraafatt/BookStoreApi.git
cd BookStoreApi
```

2. Check the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreDB;Integrated Security=True;"
  }
}
```

3. Create the database by applying the migrations:

```bash
dotnet ef database update
```

4. Run the API:

```bash
dotnet run
```

5. Open Swagger UI at the URL shown in the terminal, for example `http://localhost:5082/swagger`.

## Project Structure

```text
BookStoreApi/
├── Controllers/    # BooksController, AuthorsController, CategoriesController
├── DTOs/           # Request models for books, authors, categories, book-author assignment
├── Data/           # ApplicationDbContext and relationship configuration
├── Entities/       # Book, Author, Category, BookAuthor
├── Migrations/     # EF Core migrations
└── Program.cs
```

## What I Practiced

- Designing a many-to-many relationship in EF Core with an explicit join entity and a composite key.
- Writing filtered and paginated queries with LINQ.
- Validating input with DTOs and Data Annotations.
- Choosing the right HTTP status code for each case, including `409 Conflict` for business-rule violations.
- Managing the database schema with EF Core migrations.

## Roadmap

- [ ] Response DTOs instead of returning entities directly
- [ ] Pagination for `GET /api/Books`
- [ ] Unique constraints on category and author names
- [ ] Authentication and authorization with JWT
- [ ] Unit tests
