# MyApp - ASP.NET Core MVC Application

A modern, secure ASP.NET Core MVC application with authentication, CRUD operations, and REST API.

## Features

- ✅ User Authentication (Register/Login/Logout)
- ✅ Password Hashing with BCrypt
- ✅ CSRF Protection
- ✅ CRUD Operations for Items
- ✅ REST API Endpoints
- ✅ Memory Caching
- ✅ Error Handling & Logging with Serilog
- ✅ Bootstrap 5 UI
- ✅ Entity Framework Core
- ✅ Secure Cookies (HttpOnly, Secure, SameSite)

## Tech Stack

- **Framework**: ASP.NET Core 8.0 MVC
- **Database**: SQL Server
- **ORM**: Entity Framework Core
- **Authentication**: Cookie-based
- **UI**: Bootstrap 5
- **Logging**: Serilog
- **Password Hashing**: BCrypt.Net

## Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB, Express, or Full)
- Visual Studio 2022 / VS Code / Rider

## Installation

### 1. Clone Repository
```bash
git clone <your-repo-url>
cd MyApp
```

### 2. Update Connection String
Edit `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=MyAppDb;User Id=sa;Password=YourPassword123;TrustServerCertificate=True"
}
```

### 3. Install Dependencies
```bash
dotnet restore
```

### 4. Run Migrations
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 5. Run Application
```bash
dotnet run
```

Navigate to: `https://localhost:5001`

## Project Structure

```
MyApp/
├── Controllers/              # MVC & API Controllers
│   ├── AuthController.cs    # Authentication
│   ├── ItemsController.cs   # CRUD Operations
│   └── Api/
│       └── ItemsController.cs # REST API
├── Models/                   # Entity Models
│   ├── User.cs
│   ├── Item.cs
│   └── ViewModels/          # View Models
├── Views/                    # Razor Views
│   ├── Auth/                # Login/Register
│   ├── Items/               # CRUD Views
│   ├── Home/
│   └── Shared/              # Layout
├── Data/                     # DbContext
│   └── ApplicationDbContext.cs
├── Services/                 # Business Logic
│   └── CacheService.cs
├── Middleware/               # Custom Middleware
│   └── ErrorHandlingMiddleware.cs
├── wwwroot/                 # Static Files
├── logs/                    # Application Logs
├── database/                # SQL Schema
└── postman/                 # API Collection
```

## API Endpoints

### Authentication
- **POST** `/Auth/Register` - Register new user
- **POST** `/Auth/Login` - Login user
- **POST** `/Auth/Logout` - Logout user

### Items API
- **GET** `/api/items` - Get all items
- **GET** `/api/items/{id}` - Get item by ID
- **POST** `/api/items` - Create new item
- **PUT** `/api/items/{id}` - Update item
- **DELETE** `/api/items/{id}` - Delete item

## Security Features

- **Password Hashing**: BCrypt with salt
- **CSRF Protection**: Anti-forgery tokens on all forms
- **XSS Prevention**: Input encoding and validation
- **SQL Injection**: Parameterized queries via EF Core
- **Secure Cookies**: HttpOnly, Secure, SameSite=Strict
- **Authentication**: Cookie-based with 24-hour expiration

## Caching

Memory cache implemented with 5-minute expiration for user items. Cache is automatically invalidated on create/update/delete operations.

## Logging

Serilog configured to log to:
- Console (for development)
- File (`logs/app-{Date}.txt`) with daily rolling

## Testing

Test the API using the provided Postman collection:
1. Import `postman/collection.json` into Postman
2. Update the `baseUrl` variable to your local URL
3. Login first to authenticate
4. Test CRUD operations

## Database Schema

See `database/schema.sql` for the complete database structure.

### Tables
- **Users** - User accounts with email and password hash
- **Items** - User items with name, description, price, quantity

## Deployment

### Development
```bash
dotnet run
```

### Production
```bash
dotnet publish -c Release
```

Deploy the published files to your hosting platform (IIS, Azure, AWS, etc.)

## Environment Variables

For production, set these in your hosting environment:
- `ASPNETCORE_ENVIRONMENT=Production`
- Connection string in `appsettings.Production.json`

## Known Issues

None currently

## Future Improvements

- [ ] Add JWT Authentication for API
- [ ] Implement Redis caching
- [ ] Add unit tests with xUnit
- [ ] Add role-based authorization
- [ ] Implement rate limiting
- [ ] Add Docker support
- [ ] Add API documentation with Swagger

## License

MIT License

## Author

Your Name - 2024

## Contributing

Pull requests are welcome. For major changes, please open an issue first.