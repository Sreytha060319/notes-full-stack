Full-Stack Notes App:

A full-stack note-taking application with authentication, built with Vue.js 3, C# .NET 8 Minimal API, MySQL, and JWT authentication.

+  Features
- User Authentication: Register, login, and JWT-based session management
- CRUD Operations: Create, read, update, delete notes
- Advanced Search: Search notes by title or content
- Sorting: Sort by creation date or title (ascending/descending)
- Pagination: Browse notes with page navigation
- Responsive UI: Clean, modern interface
- Protected API: JWT authentication for all endpoints

+ Tech Stack
Frontend: Vue.js 3 + Composition API + Pinia + Vue Router + Tailwind CSS

+ Backend: C# .NET 8 Minimal API

- Database: MySQL (WAMP/XAMPP/microsoftSQL Server)
- Data Access: Dapper (micro-ORM)
- Authentication: JWT (JSON Web Tokens)
- API Docs: Swagger/OpenAPI

📋 Prerequisites
- .NET 8 SDK
- Node.js 18+
- MySQL (via WAMP/XAMPP/Microsoft SQL Server)
- Git

+ How to Run

+ Backend

cd backend

+ install package:
dotnet add package Microsoft.EntityFrameworkCore --version 9.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.0
dotnet add package Pomelo.EntityFrameworkCore.MySql --version 9.0.0
dotnet tool install --global dotnet-ef


+ Run the following commands in MySQL/WAMP or xamp just change connection db at appsetting.json if use Microsoft sql server :

- must create db name:  NotesDb ; 
- run donet command to migrate:  
	+ dotnet ef migrations add InitialCreate ;
	+ dotnet ef database update ; 
	+ dotnet build ;
        + dotnet run ; 


API runs on: http://localhost:5217

+ Frontend

cd frontend
npm install
npm run dev


+ Frontend runs on: http://localhost:5173

+ Use Swagger at http://localhost:5000/swagger to test the backend APIs.

+ now can be testing.



