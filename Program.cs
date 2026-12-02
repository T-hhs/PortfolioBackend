using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using PortfolioBackend.Features.Blogs;
using PortfolioBackend.Features.Projects;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddValidation();

builder.Services.AddAuthentication();
builder.Services.AddAuthorization();


var connectionString =
    builder.Configuration.GetConnectionString("backendDB_Correct")
    ?? throw new InvalidOperationException(
        "Connection string 'backendDB_Correct' was not found.");

builder.Services.AddDbContext<backendDB>(options =>
    options.UseNpgsql(connectionString));


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1" });
});

builder.Services.AddIdentityApiEndpoints<User>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<backendDB>();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanEdit", policy => policy.RequireRole("Editor", "Admin"));


var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1");
    });
    
    app.MapOpenApi();
}

app.MapGroup("/auth").MapIdentityApi<User>();
app.MapAllBlogEndpoints();
app.MapAllProjectEndpoints();

await DbSeeder.SeedAsync(app.Services);

app.Run();


