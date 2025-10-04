# Eghal Blog API

A robust RESTful API for a blogging platform built with ASP.NET Core, featuring user authentication, post management, categories, and comments.

## 🚀 Features

- **User Authentication & Authorization**
  - JWT-based authentication
  - User registration and login
  - Profile management
  - Secure password handling with ASP.NET Identity

- **Blog Posts**
  - Create, read, update, and delete posts
  - Search posts by title
  - Filter posts by category
  - User-specific post ownership validation

- **Categories**
  - Manage blog categories
  - Unique category names
  - Associate posts with categories

- **Comments**
  - Add comments to posts
  - Edit and delete own comments
  - View all comments for a post
  - User ownership validation

## 🛠️ Tech Stack

- **Framework**: ASP.NET Core
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: JWT Bearer tokens
- **ORM**: Entity Framework Core with Lazy Loading
- **Mapping**: AutoMapper
- **API Documentation**: Swagger/OpenAPI
- **Architecture**: Repository Pattern with Unit of Work

## 📋 Prerequisites

- .NET 6.0 or higher
- SQL Server
- Visual Studio 2022 or VS Code (optional)

## ⚙️ Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/Abdulrahman-A0/EghalBlog.git
   cd EghalBlog
   ```

2. **Configure the database connection**
   
   Update `appsettings.json` with your SQL Server connection string:
   ```json
   {
     "ConnectionStrings": {
       "cs": "Server=YOUR_SERVER;Database=EghalBlogDB;Trusted_Connection=True;"
     },
     "JWT": {
       "SecretKey": "YOUR_SECRET_KEY_HERE",
       "Issuer": "https://localhost:5001"
     }
   }
   ```

3. **Run database migrations**
   ```bash
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

5. **Access Swagger UI**
   
   Navigate to `https://localhost:5001/swagger` to view API documentation

## 📚 API Endpoints

### Authentication

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/account/register` | Register a new user | No |
| POST | `/api/account/login` | Login and receive JWT token | No |
| PUT | `/api/account/edit` | Update user profile | Yes |

### Categories

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/category` | Get all categories | No |
| GET | `/api/category/{id}` | Get category by ID | No |
| POST | `/api/category` | Create new category | No |
| PUT | `/api/category/{id}` | Update category | Yes |
| DELETE | `/api/category/{id}` | Delete category | Yes |

### Posts

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/post` | Get all posts | No |
| GET | `/api/post/{id}` | Get post by ID | No |
| GET | `/api/post/search/{title}` | Search posts by title | No |
| GET | `/api/post/category/{catId}` | Get posts by category | No |
| POST | `/api/post` | Create new post | Yes |
| PUT | `/api/post/edit/{postId}` | Update post | Yes |
| DELETE | `/api/post/delete/{postId}` | Delete post | Yes |

### Comments

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/comment/{postId}` | Get all comments for a post | No |
| POST | `/api/comment/{postId}` | Add comment to post | Yes |
| PUT | `/api/comment/{commentId}` | Update comment | Yes |
| DELETE | `/api/comment/{commentId}` | Delete comment | Yes |

## 🔐 Authentication

This API uses JWT Bearer tokens for authentication. To access protected endpoints:

1. Register a new user or login with existing credentials
2. Copy the JWT token from the response
3. In Swagger UI, click the "Authorize" button
4. Enter: `Bearer YOUR_TOKEN_HERE`
5. Click "Authorize"

### Example Login Request

```json
POST /api/account/login
{
  "email": "user@example.com",
  "password": "password123"
}
```

### Example Response

```json
{
  "isSuccess": true,
  "data": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

## 📝 Request/Response Examples

### Register User

```json
POST /api/account/register
{
  "name": "John Doe",
  "email": "john@example.com",
  "password": "password123"
}
```

### Create Post

```json
POST /api/post
Authorization: Bearer YOUR_TOKEN

{
  "title": "My First Blog Post",
  "content": "This is the content of my blog post...",
  "categoryId": 1
}
```

### Add Comment

```json
POST /api/comment/1
Authorization: Bearer YOUR_TOKEN

{
  "content": "Great post! Thanks for sharing."
}
```

## 🏗️ Project Structure

```
EghalBlog/
├── Controllers/          # API Controllers
│   ├── AccountController.cs
│   ├── PostController.cs
│   ├── CommentController.cs
│   └── CategoryController.cs
├── Models/              # Domain Models
│   ├── User.cs
│   ├── Post.cs
│   ├── Comment.cs
│   └── Category.cs
├── Repository/          # Data Access Layer
│   ├── IRepository.cs
│   ├── Repository.cs
│   ├── IPostRepository.cs
│   ├── PostRepository.cs
│   ├── ICommentRepository.cs
│   ├── CommentRepository.cs
│   └── unitOfWork/
│       ├── IUnitOfWork.cs
│       └── UnitOfWork.cs
├── DTO/                 # Data Transfer Objects
│   ├── UserDTOs/
│   ├── PostDTOs/
│   ├── CommentDTOs/
│   ├── CategoryDTOs/
│   └── Response/
│       └── GeneralResponse.cs
├── Data/                # Database Context
│   └── AppDbContext.cs
├── Mapping/             # AutoMapper Profiles
│   └── MappingProfile.cs
└── Program.cs           # Application Entry Point
```

## 🔧 Configuration

### Password Requirements

The default password policy requires:
- Minimum 6 characters
- No uppercase required
- No lowercase required
- No special characters required

To modify these settings, edit the Identity configuration in `Program.cs`.

### JWT Token Expiration

Tokens are valid for 3 months by default. To change this, modify the `expires` parameter in `AccountController.cs`:

```csharp
expires: DateTime.Now.AddMonths(3)
```

## 🚦 Response Format

All API responses follow a consistent format:

```json
{
  "isSuccess": true,
  "data": { ... }
}
```

- `isSuccess`: Boolean indicating if the request was successful
- `data`: Contains the response data or error messages


## 📄 License

This project is just for learning feel free to edit

## 👤 Author

Abdulrahman Ahmed - [www.linkedin.com/in/abdulrahman-ahmed-929314282]
