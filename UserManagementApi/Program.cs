using UserManagementApi.Models;
using UserManagementApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddLogging();
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.WriteIndented = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Only redirect to HTTPS in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// MIDDLEWARE PIPELINE CONFIGURATION (Order is critical)
// 1. Error Handling Middleware - First (catches all exceptions)
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Authentication Middleware - Second (validates tokens)
app.UseMiddleware<AuthenticationMiddleware>();

// 3. Logging Middleware - Last (logs all requests after auth)
app.UseMiddleware<LoggingMiddleware>();

// In-memory user storage
var users = new List<User>
{
    new User { Id = 1, Name = "John Doe", Email = "john@example.com", PhoneNumber = "555-0001" },
    new User { Id = 2, Name = "Jane Smith", Email = "jane@example.com", PhoneNumber = "555-0002" },
    new User { Id = 3, Name = "Bob Johnson", Email = "bob@example.com", PhoneNumber = "555-0003" }
};

var nextUserId = 4;
var logger = app.Services.GetRequiredService<ILogger<Program>>();

// GET: Retrieve all users
app.MapGet("/api/users", () =>
{
    try
    {
        logger.LogInformation("Retrieving all users. Total users: {UserCount}", users.Count);
        logger.LogInformation("Users data: {UsersJson}", System.Text.Json.JsonSerializer.Serialize(users));
        return Results.Ok(users);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error retrieving all users");
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.Produces<List<User>>(StatusCodes.Status200OK)
.WithName("GetAllUsers");

// GET: Retrieve a specific user by ID
app.MapGet("/api/users/{id}", (int id) =>
{
    try
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid user ID provided: {UserId}", id);
            return Results.BadRequest(new ErrorResponse { Message = "User ID must be a positive integer" });
        }

        var user = users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            logger.LogWarning("User not found with ID: {UserId}", id);
            return Results.NotFound(new ErrorResponse { Message = $"User with ID {id} not found" });
        }

        logger.LogInformation("User retrieved successfully. ID: {UserId}", id);
        return Results.Ok(user);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error retrieving user with ID: {UserId}", id);
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("GetUserById");

// POST: Add a new user
app.MapPost("/api/users", (User newUser) =>
{
    try
    {
        // Sanitize inputs
        var sanitizedName = ValidationHelper.SanitizeInput(newUser.Name);
        var sanitizedEmail = ValidationHelper.SanitizeInput(newUser.Email);
        var sanitizedPhone = ValidationHelper.SanitizeInput(newUser.PhoneNumber);

        // Validate inputs
        var (isValid, errorMessage) = ValidationHelper.ValidateUserInput(sanitizedName, sanitizedEmail, sanitizedPhone);
        if (!isValid)
        {
            logger.LogWarning("Invalid user input provided. Error: {ErrorMessage}", errorMessage);
            return Results.BadRequest(new ErrorResponse { Message = errorMessage ?? "Invalid user data" });
        }

        // Check for duplicate email
        if (users.Any(u => u.Email.Equals(sanitizedEmail, StringComparison.OrdinalIgnoreCase)))
        {
            logger.LogWarning("Attempt to create user with duplicate email: {Email}", sanitizedEmail);
            return Results.BadRequest(new ErrorResponse { Message = "A user with this email already exists" });
        }

        var user = new User
        {
            Id = nextUserId++,
            Name = sanitizedName,
            Email = sanitizedEmail,
            PhoneNumber = string.IsNullOrWhiteSpace(sanitizedPhone) ? null : sanitizedPhone
        };

        users.Add(user);
        logger.LogInformation("New user created successfully. ID: {UserId}, Email: {Email}", user.Id, user.Email);
        return Results.Created($"/api/users/{user.Id}", user);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error creating new user");
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("CreateUser");

// PUT: Update an existing user
app.MapPut("/api/users/{id}", (int id, User updatedUser) =>
{
    try
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid user ID provided for update: {UserId}", id);
            return Results.BadRequest(new ErrorResponse { Message = "User ID must be a positive integer" });
        }

        var user = users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            logger.LogWarning("User not found for update. ID: {UserId}", id);
            return Results.NotFound(new ErrorResponse { Message = $"User with ID {id} not found" });
        }

        // Sanitize inputs
        var sanitizedName = ValidationHelper.SanitizeInput(updatedUser.Name);
        var sanitizedEmail = ValidationHelper.SanitizeInput(updatedUser.Email);
        var sanitizedPhone = ValidationHelper.SanitizeInput(updatedUser.PhoneNumber);

        // Validate inputs
        var (isValid, errorMessage) = ValidationHelper.ValidateUserInput(sanitizedName, sanitizedEmail, sanitizedPhone);
        if (!isValid)
        {
            logger.LogWarning("Invalid user input provided for update. Error: {ErrorMessage}", errorMessage);
            return Results.BadRequest(new ErrorResponse { Message = errorMessage ?? "Invalid user data" });
        }

        // Check for duplicate email (excluding current user)
        if (users.Any(u => u.Id != id && u.Email.Equals(sanitizedEmail, StringComparison.OrdinalIgnoreCase)))
        {
            logger.LogWarning("Attempt to update user with duplicate email: {Email}", sanitizedEmail);
            return Results.BadRequest(new ErrorResponse { Message = "A user with this email already exists" });
        }

        user.Name = sanitizedName;
        user.Email = sanitizedEmail;
        user.PhoneNumber = string.IsNullOrWhiteSpace(sanitizedPhone) ? null : sanitizedPhone;

        logger.LogInformation("User updated successfully. ID: {UserId}", id);
        return Results.Ok(user);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error updating user with ID: {UserId}", id);
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("UpdateUser");

// DELETE: Remove a user by ID
app.MapDelete("/api/users/{id}", (int id) =>
{
    try
    {
        if (id <= 0)
        {
            logger.LogWarning("Invalid user ID provided for deletion: {UserId}", id);
            return Results.BadRequest(new ErrorResponse { Message = "User ID must be a positive integer" });
        }

        var user = users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            logger.LogWarning("User not found for deletion. ID: {UserId}", id);
            return Results.NotFound(new ErrorResponse { Message = $"User with ID {id} not found" });
        }

        users.Remove(user);
        logger.LogInformation("User deleted successfully. ID: {UserId}", id);
        return Results.Ok(new ErrorResponse { Message = $"User with ID {id} has been deleted successfully" });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error deleting user with ID: {UserId}", id);
        return Results.StatusCode(StatusCodes.Status500InternalServerError);
    }
})
.WithName("DeleteUser");

app.Run();
