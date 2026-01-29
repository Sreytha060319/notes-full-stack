using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;
using Dapper;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Dtos;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Get JWT configuration
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

// Validate JWT configuration
if (string.IsNullOrEmpty(jwtKey))
{
    jwtKey = "development-key-32-characters-long-here-123456";
    Console.WriteLine("⚠️ WARNING: Using default JWT key for development");
}

if (string.IsNullOrEmpty(jwtIssuer))
{
    jwtIssuer = "notes-api";
}

if (string.IsNullOrEmpty(jwtAudience))
{
    jwtAudience = "notes-client";
}

// Add JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueDev", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Dapper
builder.Services.AddScoped<IDbConnection>(_ =>
    new MySqlConnection(builder.Configuration.GetConnectionString("Default")));

// EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("Default"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("Default"))
    ));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowVueDev");
app.UseAuthentication();
app.UseAuthorization();

// ----------------- Test Endpoint -----------------
app.MapGet("/", () => "Notes API is running! Go to /swagger for API documentation");

app.MapGet("/api/test", () => Results.Ok(new { message = "API is working!" }));

// ----------------- Authentication Endpoints -----------------
app.MapPost("/api/auth/register", async (IDbConnection db, RegisterDto dto) =>
{
    if (string.IsNullOrWhiteSpace(dto.Username) || 
        string.IsNullOrWhiteSpace(dto.Email) || 
        string.IsNullOrWhiteSpace(dto.Password))
        return Results.BadRequest("All fields are required");

    // Check if user exists
    var existing = await db.QueryFirstOrDefaultAsync<UserDto>(
        "SELECT Id FROM Users WHERE Email = @Email OR Username = @Username",
        new { dto.Email, dto.Username });
    
    if (existing != null)
        return Results.BadRequest("User already exists");

    // Create user (using string GUID for ID)
    var id = Guid.NewGuid().ToString();
    var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
    
    await db.ExecuteAsync(
        "INSERT INTO Users (Id, Username, Email, PasswordHash) VALUES (@Id, @Username, @Email, @PasswordHash)",
        new { Id = id, dto.Username, dto.Email, PasswordHash = passwordHash });
    
    return Results.Ok(new { message = "User registered successfully" });
});

app.MapPost("/api/auth/login", async (IDbConnection db, IConfiguration config, LoginDto dto) =>
{
    try
    {
        Console.WriteLine($"Login attempt for email: {dto.Email}");
        
        // Query user with CAST to ensure string type
        var result = await db.QueryFirstOrDefaultAsync(
            "SELECT Id, Username, Email, PasswordHash FROM Users WHERE Email = @Email",
            new { dto.Email });
        
        if (result == null)
        {
            Console.WriteLine($"User with email {dto.Email} not found");
            return Results.Unauthorized();
        }
        
        // Manually map to LoginUserDto to avoid type issues
        var user = new LoginUserDto
        {
            Id = result.Id?.ToString() ?? string.Empty,
            Username = result.Username?.ToString() ?? string.Empty,
            Email = result.Email?.ToString() ?? string.Empty,
            PasswordHash = result.PasswordHash?.ToString() ?? string.Empty
        };
        
        Console.WriteLine($"User found: {user.Username}");
        
        // Verify password
        if (string.IsNullOrEmpty(user.PasswordHash) || 
            !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            Console.WriteLine("Password verification failed");
            return Results.Unauthorized();
        }
        
        Console.WriteLine($"Password verified for user: {user.Username}");
        
        // Generate JWT token
        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        
        // Use the JWT key from configuration (or default)
        var jwtConfigKey = config["Jwt:Key"] ?? jwtKey;
        var key = Encoding.UTF8.GetBytes(jwtConfigKey);
        
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            Issuer = config["Jwt:Issuer"] ?? jwtIssuer,
            Audience = config["Jwt:Audience"] ?? jwtAudience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        
        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);
        
        Console.WriteLine($"JWT token generated for user: {user.Username}");
        
        return Results.Ok(new 
        { 
            token = tokenString,
            user = new { user.Id, user.Username, user.Email }
        });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Login error: {ex.Message}");
        Console.WriteLine($"Stack trace: {ex.StackTrace}");
        return Results.Problem($"Internal server error: {ex.Message}");
    }
});

app.MapGet("/api/auth/me", (ClaimsPrincipal user) =>
{
    try
    {
        Console.WriteLine("🔍 /api/auth/me called");
        
        var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var username = user.FindFirst(ClaimTypes.Name)?.Value;
        var email = user.FindFirst(ClaimTypes.Email)?.Value;
        
        Console.WriteLine($"📋 Claims - UserId: {userId}, Username: {username}, Email: {email}");
        
        if (string.IsNullOrEmpty(userId))
        {
            Console.WriteLine("❌ No user ID in token");
            return Results.Unauthorized();
        }
        
        // SIMPLE: Return data from JWT claims WITHOUT database query
        return Results.Ok(new 
        {
            Id = userId,
            Username = username ?? "User",
            Email = email ?? "user@example.com",
            CreatedAt = DateTime.UtcNow
        });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"💥 /api/auth/me error: {ex.Message}");
        return Results.Problem("Server error");
    }
});

// ----------------- Protected Notes Endpoints -----------------



app.MapGet("/api/debug/notes", async (IDbConnection db, ClaimsPrincipal user) =>
{
    var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();

    try
    {
        // Check if table exists
        var tableExists = await db.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = DATABASE() AND table_name = 'Notes'");
        
        if (tableExists == 0)
            return Results.Ok(new { error = "Notes table does not exist" });
        
        // Check table structure
        var columns = await db.QueryAsync(
            "SELECT column_name, data_type FROM information_schema.columns WHERE table_schema = DATABASE() AND table_name = 'Notes'");
        
        // Count notes for this user
        var count = await db.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Notes WHERE UserId = @UserId", new { UserId = userId });
        
        return Results.Ok(new 
        { 
            tableExists = true,
            columns,
            noteCount = count,
            userId
        });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Debug error: {ex.Message}");
    }
});

app.MapGet("/api/notes/{id}", async (IDbConnection db, string id, ClaimsPrincipal user) =>
{
    var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();

    var note = await db.QuerySingleOrDefaultAsync<NoteDto>(
        @"SELECT Id, UserId, Title, Content, CreatedAt, UpdatedAt 
          FROM Notes 
          WHERE Id=@Id AND UserId=@UserId",
        new { Id = id, UserId = userId });

    return note is null ? Results.NotFound() : Results.Ok(note);
});

// ADD CREATE ENDPOINT HERE (after line 189):
app.MapPost("/api/notes", async (IDbConnection db, CreateNoteDto dto, ClaimsPrincipal user) =>
{
    var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();

    if (string.IsNullOrWhiteSpace(dto.Title))
        return Results.BadRequest("Title is required");

    var id = Guid.NewGuid().ToString();
    var now = DateTime.UtcNow;

    var sql = @"INSERT INTO Notes (Id, UserId, Title, Content, CreatedAt, UpdatedAt)
                VALUES (@Id, @UserId, @Title, @Content, @Now, @Now);";

    await db.ExecuteAsync(sql, new { Id = id, UserId = userId, dto.Title, dto.Content, Now = now });
    return Results.Created($"/api/notes/{id}", new { id });
});

// THEN KEEP THIS /api/notes GET ENDPOINT (with search):
app.MapGet("/api/notes", async (
    IDbConnection db,
    ClaimsPrincipal user,
    string? search = null,
    string? sort = "createdAt_desc",
    int skip = 0,
    int take = 5
) =>
{
    try
    {
        var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Results.Unauthorized();

        var sql = $@"
            SELECT 
                CAST(Id AS CHAR(36)) as Id,
                CAST(UserId AS CHAR(36)) as UserId,
                Title,
                Content,
                CreatedAt,
                UpdatedAt
            FROM Notes 
            WHERE UserId = @UserId 
              AND (@search IS NULL OR Title LIKE CONCAT('%', @search, '%') OR Content LIKE CONCAT('%', @search, '%'))
            ORDER BY {(sort == "title_asc" ? "Title ASC" : sort == "title_desc" ? "Title DESC" : sort == "createdAt_asc" ? "CreatedAt ASC" : "CreatedAt DESC")}
            LIMIT {take} OFFSET {skip}";

        var countSql = "SELECT COUNT(*) FROM Notes WHERE UserId = @UserId AND (@search IS NULL OR Title LIKE CONCAT('%', @search, '%') OR Content LIKE CONCAT('%', @search, '%'))";

        var items = await db.QueryAsync<NoteDto>(sql, new { 
            UserId = userId, 
            search = search
        });
        var total = await db.ExecuteScalarAsync<int>(countSql, new { 
            UserId = userId, 
            search = search
        });

        return Results.Ok(new { items, total });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"ERROR: {ex}");
        return Results.Ok(new { items = new List<NoteDto>(), total = 0 });
    }
});



app.MapPut("/api/notes/{id}", async (IDbConnection db, string id, UpdateNoteDto dto, ClaimsPrincipal user) =>
{
    var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();

    if (string.IsNullOrWhiteSpace(dto.Title))
        return Results.BadRequest("Title is required");

    var sql = @"UPDATE Notes
                SET Title=@Title, Content=@Content, UpdatedAt=@Now
                WHERE Id=@Id AND UserId=@UserId;";

    var rows = await db.ExecuteAsync(sql, new { Id = id, UserId = userId, dto.Title, dto.Content, Now = DateTime.UtcNow });
    return rows == 0 ? Results.NotFound() : Results.NoContent();
});

app.MapDelete("/api/notes/{id}", async (IDbConnection db, string id, ClaimsPrincipal user) =>
{
    var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (string.IsNullOrEmpty(userId))
        return Results.Unauthorized();

    var rows = await db.ExecuteAsync("DELETE FROM Notes WHERE Id=@Id AND UserId=@UserId",
        new { Id = id, UserId = userId });

    return rows == 0 ? Results.NotFound() : Results.NoContent();
});

app.Run();