using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;





public class backendDB : IdentityDbContext<User>
{
    public backendDB(DbContextOptions<backendDB> options) : base(options)
    {}
    public DbSet<Blog> Blogs => Set<Blog>();

    public DbSet<Project> Projects => Set<Project>();
}