Full-Stack Notes App

+ A full-stack note-taking application built with Vue.js (frontend), C# .NET minimal API (backend), and MySQL (via WAMP server) as the database.

Features

User can create, update, delete, and view notes.
Search notes by title or content.
Sort notes by creation date or title (ascending/descending).
Pagination support for listing notes.
Fully functional REST API with C# .NET and Dapper.

Tech Stack
Frontend: Vue.js 3 + Axios

Backend: C# .NET 7 Minimal API

Database: MySQL (using WAMP server)
ORM: Dapper
Dev Tools: Swagger for API testing
Database Setup

+ Run the following commands in MySQL/WAMP to create the database and tables:

CREATE DATABASE IF NOT EXISTS notesdb;
USE notesdb;

CREATE TABLE Users (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    Email VARCHAR(256) NOT NULL UNIQUE,
    PasswordHash BLOB NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE Notes (
    Id CHAR(36) NOT NULL PRIMARY KEY,
    UserId CHAR(36) NOT NULL,
    Title VARCHAR(200) NOT NULL,
    Content TEXT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT FK_Notes_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

CREATE INDEX IX_Notes_UserId_CreatedAt ON Notes(UserId, CreatedAt DESC);

+ How to Run

+ Backend

cd backend
dotnet run


API runs on: http://localhost:5000

+ Frontend

cd frontend
npm install
npm run dev


+ Frontend runs on: http://localhost:5173

+ Use Swagger at http://localhost:5000/swagger to test the backend APIs.

+ Notes

This project uses a fixed demo user with GUID aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa for simplicity.

Make sure MySQL is running in WAMP before starting the backend.