using Microsoft.EntityFrameworkCore;
using PeopleInterestsApi.Models;

namespace PeopleInterestsApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
   : base(options)
   {

   }
    public DbSet <Person> Persons {get; set;} = null!;
    public DbSet <Interest> Interests {get; set;} = null!;
    public DbSet <PersonInterest> PersonInterests {get; set;} = null!;
    public DbSet <Link> Links {get; set;} = null!;
}



