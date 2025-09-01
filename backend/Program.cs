using System.Data;
using MySqlConnector;
using Dapper;

var builder = WebApplication.CreateBuilder(args);

// CORS for Vue dev server
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueDev", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MySQL connection
builder.Services.AddScoped<IDbConnection>(_ =>
    new MySqlConnection(builder.Configuration.GetConnectionString("Default")!));

var app = builder.Build();

// Middleware
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowVueDev");

// ----------------- Endpoints -----------------

// GET notes with optional search, sort, pagination
app.MapGet("/api/notes", async (IDbConnection db, string? search, string? sort, int skip = 0, int take = 20, Guid? userId = null) =>
{
    var uid = userId?.ToString() ?? "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";

    var sortMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["createdAt_asc"] = "CreatedAt ASC",
        ["createdAt_desc"] = "CreatedAt DESC",
        ["title_asc"] = "Title ASC",
        ["title_desc"] = "Title DESC"
    };
    var orderBy = sortMap.TryGetValue(sort ?? "createdAt_desc", out var s) ? s : "CreatedAt DESC";

    var sql = $"""
        SELECT Id, UserId, Title, Content, CreatedAt, UpdatedAt
        FROM Notes
        WHERE UserId=@UserId
          AND (@Search IS NULL OR Title LIKE CONCAT('%', @Search, '%') OR Content LIKE CONCAT('%', @Search, '%'))
        ORDER BY {orderBy}
        LIMIT @Take OFFSET @Skip;

        SELECT COUNT(*) 
        FROM Notes
        WHERE UserId=@UserId
          AND (@Search IS NULL OR Title LIKE CONCAT('%', @Search, '%') OR Content LIKE CONCAT('%', @Search, '%'));
    """;

    using var multi = await db.QueryMultipleAsync(sql, new { UserId = uid, Search = search, Skip = skip, Take = take });
    var items = await multi.ReadAsync<NoteDto>();
    var total = await multi.ReadSingleAsync<int>();

    return Results.Ok(new { items, total });
});

// GET note by ID
app.MapGet("/api/notes/{id:guid}", async (IDbConnection db, Guid id, Guid? userId = null) =>
{
    var uid = userId?.ToString() ?? "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";

    var note = await db.QuerySingleOrDefaultAsync<NoteDto>(
        @"SELECT Id, UserId, Title, Content, CreatedAt, UpdatedAt 
          FROM Notes 
          WHERE Id=@Id AND UserId=@UserId",
        new { Id = id.ToString(), UserId = uid });

    return note is null ? Results.NotFound() : Results.Ok(note);
});

// CREATE note
app.MapPost("/api/notes", async (IDbConnection db, CreateNoteDto dto, Guid? userId = null) =>
{
    if (string.IsNullOrWhiteSpace(dto.Title))
        return Results.BadRequest("Title is required");

    var uid = userId?.ToString() ?? "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";
    var id = Guid.NewGuid();
    var now = DateTime.UtcNow;

    var sql = @"INSERT INTO Notes (Id, UserId, Title, Content, CreatedAt, UpdatedAt)
                VALUES (@Id, @UserId, @Title, @Content, @Now, @Now);";

    await db.ExecuteAsync(sql, new { Id = id.ToString(), UserId = uid, dto.Title, dto.Content, Now = now });
    return Results.Created($"/api/notes/{id}", new { id });
});

// UPDATE note
app.MapPut("/api/notes/{id:guid}", async (IDbConnection db, Guid id, UpdateNoteDto dto, Guid? userId = null) =>
{
    if (string.IsNullOrWhiteSpace(dto.Title))
        return Results.BadRequest("Title is required");

    var uid = userId?.ToString() ?? "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";

    var sql = @"UPDATE Notes
                SET Title=@Title, Content=@Content, UpdatedAt=@Now
                WHERE Id=@Id AND UserId=@UserId;";

    var rows = await db.ExecuteAsync(sql, new { Id = id.ToString(), UserId = uid, dto.Title, dto.Content, Now = DateTime.UtcNow });
    return rows == 0 ? Results.NotFound() : Results.NoContent();
});

// DELETE note
app.MapDelete("/api/notes/{id:guid}", async (IDbConnection db, Guid id, Guid? userId = null) =>
{
    var uid = userId?.ToString() ?? "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";

    var rows = await db.ExecuteAsync("DELETE FROM Notes WHERE Id=@Id AND UserId=@UserId",
        new { Id = id.ToString(), UserId = uid });

    return rows == 0 ? Results.NotFound() : Results.NoContent();
});

app.Run();

// ----------------- DTOs -----------------
public class NoteDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = null!;
    public string? Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}


public class CreateNoteDto
{
    public string Title { get; set; } = null!;
    public string? Content { get; set; }
}

public class UpdateNoteDto
{
    public string Title { get; set; } = null!;
    public string? Content { get; set; }
}
