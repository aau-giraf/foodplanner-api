using FoodplannerDataAccessSql;
using FoodplannerDataAccessSql.Account;
using FoodplannerDataAccessSql.Lunchbox;
using FoodplannerDataAccessSql.Migrations;
using FoodplannerDataAccessSql.Image;
using FoodplannerDataAccessSql.Codes;
using FoodplannerDataAccessSql.Tags;
using FoodplannerDataAccessSql.Tts;
using FoodplannerModels.Interfaces.Repositories;
using FoodplannerModels.Interfaces.Services;
using FoodplannerModels;
using FoodplannerModels.Account;
using FoodplannerModels.FeedbackChat;
using FoodplannerModels.Lunchbox;
using FoodplannerModels.Auth;
using FoodplannerModels.Image;
using FoodplannerModels.Codes;
using FoodplannerModels.Tags;
using FoodplannerModels.Interfaces.ExternalApi;
using FoodplannerModels.Interfaces.Miscellaneous;
using FoodplannerServices.Account;
using FoodplannerServices.Lunchbox;
using FoodplannerServices.Image;
using FoodplannerServices.ExternalApi;
using FoodplannerServices.Auth;
using FoodplannerServices.FeedbackChat;
using FoodplannerServices.Secret;
using FoodplannerServices.Codes;
using FoodplannerServices.Hubs;
using FoodplannerServices.Tags;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Claims;
using System.Text;
using Swashbuckle.AspNetCore.SwaggerGen;
using FluentMigrator.Runner;
using FluentMigrator.Runner.Initialization;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;



// Create a builder for the web application
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllers();




// Configure Dapper to match column names with underscores to property names with PascalCase
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;


// Add environment variables to the builder for Infisical and setup SecretsLoader
builder.Configuration.AddEnvironmentVariables(prefix: "INFISICAL_");

// Load test configuration when running tests
if (builder.Environment.IsEnvironment("Testing"))
{
    builder.Configuration.AddJsonFile(
        Path.Combine(AppContext.BaseDirectory, "appsettings.Testing.json"),
        optional: false);
}

// Initialize SecretsLoader
var secretsLoader = new SecretsLoader(builder.Configuration, builder.Environment.EnvironmentName);

// Ensure that tests only use the test database
if (builder.Environment.IsEnvironment("Testing"))
{
    if (secretsLoader.GetSecret("DB_NAME") != "giraf_test" ||
        secretsLoader.GetSecret("DB_PORT") != "7656" ||
        secretsLoader.GetSecret("DB_HOST") != "localhost")
    {
        throw new InvalidOperationException(
            "E2E tests require the local giraf_test database on port 7656.");
    }
}


// Add CORS policy
builder.Services.AddCors(options =>
{
    // Allows requests from specific origins (intended for the frontend of foodplanner)
    options.AddPolicy("AllowSpecificOrigins",
        policy =>
        {
            policy.WithOrigins("http://localhost:8081") // Replace with your client's URL
                .AllowAnyHeader()
                .AllowAnyMethod();
        });

    // Allows requests from any origin (for development purposes)
    options.AddPolicy("Development",
        policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


// Add Swagger/OpenAPI support to the builder
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Setup Swagger document information
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Foodplanner API",
        Version = "v1"
    });

    // Configure JWT authentication in Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your token in the text input below. Example: \"Bearer 12345abcdef\"",
    });

    // Configure Swagger to allow JWT authentication for API endpoints in bearer scheme
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });

        // Configure Swagger to use inline definitions for enums
        options.SchemaGeneratorOptions = new SchemaGeneratorOptions
        {
            UseInlineDefinitionsForEnums = false
        };
    });


// Add PostgreSQL connection factory as a singleton service using secrets from SecretsLoader
builder.Services.AddSingleton(serviceProvider =>
{
    var host = secretsLoader.GetSecret("DB_HOST");
    var port = secretsLoader.GetSecret("DB_PORT");
    var database = secretsLoader.GetSecret("DB_NAME");
    var username = secretsLoader.GetSecret("DB_USER");
    var password = secretsLoader.GetSecret("DB_PASS");
    return new PostgreSQLConnectionFactory(host, port, database, username, password);
});

// the same as before but just for the core mock database
builder.Services.AddSingleton(serviceProvider =>
{
    var host = secretsLoader.GetSecret("CORE_DB_HOST");
    var port = secretsLoader.GetSecret("CORE_DB_PORT");
    var database = secretsLoader.GetSecret("CORE_DB_NAME");
    var username = secretsLoader.GetSecret("CORE_DB_USER");
    var password = secretsLoader.GetSecret("CORE_DB_PASS");

    return new CorePostgreSQLConnectionFactory(
        host, port, database, username, password);
});


// Configure user authentication
var configuration = builder.Configuration;
builder.Services.AddAuthentication(cfg =>
{
    // Set JWT bearer authentication to the default authentication sheme
    cfg.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    cfg.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    cfg.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(x =>
{
    // Configure which parameters are checked for authentication
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = configuration["ApplicationSettings:JWT_Issuer"],
        ValidAudience = configuration["ApplicationSettings:JWT_Audience"],
        RoleClaimType = ClaimTypes.Role,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretsLoader.GetSecret("JWT_SECRET"))
        ),
        ClockSkew = TimeSpan.Zero
    };

    // Adds additional checks after JWT validation
    x.Events = new JwtBearerEvents
    {
        // When recieving feedbackchat message, check if the access token is present in the query string and set it as the token for the request
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            if (!string.IsNullOrEmpty(accessToken) &&
                context.HttpContext.Request.Path.StartsWithSegments("/hubs/chat"))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        },

        // If token is validated, check if users role is approved for endpoint access
        OnTokenValidated = context =>
        {
            // Get the claims principal created from the JWT
            var principal = context.Principal;
            if(principal == null)
            {
                throw new Exception("Principal claim is null");
            }

            // Check whether users role is approved for given scenario
            var claimsIdentity = principal.Identity as ClaimsIdentity;
            var statusClaim = claimsIdentity?.FindFirst("RoleApproved")?.Value;
            if (statusClaim != true.ToString())
            {
                context.Fail("User role is not approved");
            }

            return Task.CompletedTask;
        }
    };
});


// Configure authorization policies and which roles live up to them
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ChildPolicy", policy => policy.RequireRole("Child"));
    options.AddPolicy("ParentPolicy", policy => policy.RequireRole("Parent"));
    options.AddPolicy("TeacherChildPolicy", policy => policy.RequireRole("Child", "Teacher"));
    options.AddPolicy("TeacherPolicy", policy => policy.RequireRole("Teacher", "Admin"));
    options.AddPolicy("AdminPolicy", policy => policy.RequireRole("Admin"));
});


// Adds FluentMigrator to the builder, which is responsible for migrating the database
builder.Services.AddFluentMigratorCore()
    .ConfigureRunner(rb => rb
        .AddPostgres()
        .WithGlobalConnectionString(
            $"Host={secretsLoader.GetSecret("DB_HOST")};" +
            $"Port={secretsLoader.GetSecret("DB_PORT")};" +
            $"Database={secretsLoader.GetSecret("DB_NAME")};" +
            $"Username={secretsLoader.GetSecret("DB_USER")};" +
            $"Password={secretsLoader.GetSecret("DB_PASS")}")
        .ScanIn(typeof(InitTables).Assembly).For.Migrations())
    .Configure<RunnerOptions>(options =>
    {
        // Only run migrations tagged for the Foodplanner database.
        options.Tags = new[] { "FoodPlanner" };
        // Exclude migrations without tags to prevent unintended execution.
        options.IncludeUntaggedMigrations = false;
    })
    .AddLogging(lb => lb.AddFluentMigratorConsole());

//Dependency Injection Starts Here !
// Add Repositories
builder.Services.AddScoped(typeof(IUserRepository), typeof(UserRepository));
builder.Services.AddScoped(typeof(IFoodImageRepository), typeof(FoodImageRepository));
builder.Services.AddScoped(typeof(IChildrenRepository), typeof(ChildrenRepository));
builder.Services.AddScoped(typeof(IClassroomRepository), typeof(ClassroomRepository));
builder.Services.AddScoped(typeof(IChatRepository), typeof(ChatRepository));
builder.Services.AddScoped(typeof(IOneTimePasswordRepository), typeof(OneTimePasswordRepository));
builder.Services.AddScoped<IDapperExecutor, DapperExecutor>();
builder.Services.AddScoped<IIngredientsRepository, IngredientsRepository>();
builder.Services.AddScoped<IMealsRepository, MealsRepository>();
builder.Services.AddScoped<IPackedRepository, PackedRepository>();
builder.Services.AddScoped<ISubIngredientRepository, SubIngredientRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();
builder.Services.AddScoped<IPreferencesRepository, PreferencesRepository>();
builder.Services.AddScoped<ITtsRepository, TtsRepository>();


// Add Services
builder.Services.AddScoped<IChildrenService, ChildrenService>();
builder.Services.AddScoped<IClassroomService, ClassroomService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IFoodImageService, FoodImageService>();
builder.Services.AddScoped<IPixabayService, PixabayService>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<IPasswordHandler, PasswordHandler>();
builder.Services.AddScoped<IOneTimePasswordService, OneTimePasswordService>();
builder.Services.AddSingleton<ISecretLoader, SecretsLoader>(_ => secretsLoader);
builder.Services.AddSingleton<IAuthService, AuthService>();
builder.Services.AddSignalR();
builder.Services.AddScoped<IIngredientsService,IngredientsService>();
builder.Services.AddScoped<IMealsService, MealsService>();
builder.Services.AddScoped<IPackedService,PackedService>();
builder.Services.AddScoped<ISubIngredientService, SubIngredientService>();
builder.Services.AddHttpClient<IPixabayApi, PixabayApi>();
builder.Services.AddTransient<IWebClientWrapper, WebClientWrapper>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddHttpClient<IAiApi, AiApi>();
builder.Services.AddHttpClient<ICoreApi, CoreApi>();
builder.Services.AddTransient<IDelayService, DelayService>();
builder.Services.AddScoped<IPreferencesService, PreferencesService>();
builder.Services.AddScoped<ITtsService, TtsService>();


// Builds the application
var app = builder.Build();


// Run Foodplanner migrations
/*
// Original setup, can be used when mock database is gone
using (var scope = app.Services.CreateScope())
{
    var runner = scope.ServiceProvider
        .GetRequiredService<IMigrationRunner>();
        
    // Goes through any migrations not yet applied
    if (runner.HasMigrationsToApplyUp())
    {
        runner.ListMigrations();
        runner.MigrateUp();
    }
}
*/

// Database migrations are handled by DatabaseFixture during testing
if (!app.Environment.IsEnvironment("Testing"))
{
    // Run Foodplanner migrations up to version 15
    using (var scope = app.Services.CreateScope())
    {
        var runner = scope.ServiceProvider
            .GetRequiredService<IMigrationRunner>();

        runner.MigrateUp(15);
    }


    // Only initialize CoreMock in development
    if (app.Environment.IsDevelopment())
    {
        var connectionBuilder = new NpgsqlConnectionStringBuilder
        {
            Host = secretsLoader.GetSecret("CORE_DB_HOST"),
            Port = int.Parse(secretsLoader.GetSecret("CORE_DB_PORT")), // CoreMock's separate PostgreSQL container
            Username = secretsLoader.GetSecret("CORE_DB_USER"),
            Password = secretsLoader.GetSecret("CORE_DB_PASS"),
            Database = "core-postgres"
        };

        // Configure CoreMock connection
        connectionBuilder.Database = "giraf_core_mock";

        // Connection to the original Foodplanner database
        var sourceConnection = new NpgsqlConnectionStringBuilder
        {
            Host = secretsLoader.GetSecret("DB_HOST"),
            Port = int.Parse(secretsLoader.GetSecret("DB_PORT")),
            Database = secretsLoader.GetSecret("DB_NAME"),
            Username = secretsLoader.GetSecret("DB_USER"),
            Password = secretsLoader.GetSecret("DB_PASS")
        }.ConnectionString;

        // Run CoreMock migrations separately
        #pragma warning disable ASP0000
        using var serviceProvider = new ServiceCollection()
            .AddSingleton(new DataMigrationSource(sourceConnection))
            .AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
                .AddPostgres()
                .WithGlobalConnectionString(connectionBuilder.ConnectionString)
                .ScanIn(typeof(CreateCoreMockDatabase).Assembly)
                .For.Migrations())
            .Configure<RunnerOptions>(options =>
            {
                // Only run migrations tagged for the CoreMock database.
                options.Tags = new[] { "CoreMock" };
                // Exclude migrations without tags to prevent unintended execution.
                options.IncludeUntaggedMigrations = false;
            })
            .AddLogging(lb => lb.AddFluentMigratorConsole())
            .BuildServiceProvider();
        #pragma warning restore ASP0000
        
        using var scope = serviceProvider.CreateScope();

        var runner = scope.ServiceProvider
            .GetRequiredService<IMigrationRunner>();

        if (runner.HasMigrationsToApplyUp())
        {
            runner.ListMigrations();
            runner.MigrateUp();
        }
    }

    // Run remaining Foodplanner migrations after data migration
    using (var scope = app.Services.CreateScope())
    {
        var runner = scope.ServiceProvider
            .GetRequiredService<IMigrationRunner>();

        runner.MigrateUp();
    }
}


// Generates swagger page if the application is in development mode
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(c =>
    {
        c.RouteTemplate = "swagger/{documentName}/swagger.json";
        c.PreSerializeFilters.Add((swaggerDoc, httpReq) =>
        {
            swaggerDoc.Servers = new List<OpenApiServer>
                { new OpenApiServer { Url = $"{httpReq.Scheme}://{httpReq.Host.Value}" } };
        });
    });
    app.UseSwaggerUI();
}


// Apply CORS policy
if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
    app.UseCors("Development");
else app.UseCors("AllowSpecificOrigins");


// Initializes various parts of the application
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<ChatHub>("/hubs/chat");


// Creates a new end-point to test PostgreSQL connection
app.MapGet("/test-db-connection", async (PostgreSQLConnectionFactory connectionFactory) =>
    {
        try
        {
            using (var connection = connectionFactory.Create())
            {
                await connection.OpenAsync();
                return Results.Ok("Database connection successful.");
            }
        }
        catch (NpgsqlException ex)
        {
            return Results.Problem($"Database connection failed: {ex.Message}");
        }
    })
    .WithName("TestDbConnection");


// Configure the application to listen on all network interfaces
var backendPort = secretsLoader.GetSecret("BACKEND_PORT");
app.Urls.Add($"http://0.0.0.0:{backendPort}");


// Runs the finalized application
app.Run();

//  E2E test functionality
public class ProgramTest { }
