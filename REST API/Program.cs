using Microsoft.EntityFrameworkCore;
using PeopleInterestsApi.Data;
using PeopleInterestsApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); 

var app =builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.MapGet("/api/people", async (AppDbContext db) =>
{
    return await db.Persons.ToListAsync();
});

app.MapGet("/api/people/{personId}/interests", async( int personId, AppDbContext db) =>
{
    var interests = await db.PersonInterests
        .Where(pi => pi.PersonId==personId)
        .Select(pi => pi.Interest)
        .ToListAsync();

    return interests; 
});

app.MapGet("/api/people/{personId}/links", async (int personId, AppDbContext db) =>
{
    return await db.Links
        .Where(l => l.PersonInterest.PersonId == personId)
        .ToListAsync();
});

app.MapPost("/api/people/{personId}/interest/{interestId}", async(int personId, int interestId, AppDbContext db)=>
{
    if (await db.PersonInterests.AnyAsync(pi =>
        pi.PersonId == personId && pi.InterestId == interestId))
    {
        return Results.BadRequest("Intresset är redan kopplat.");
    }

    db.PersonInterests.Add(new PersonInterest
    {
        PersonId = personId,
        InterestId = interestId
    });

    await db.SaveChangesAsync();
    return Results.Ok();
});

app.MapPost("/api/people/{personId}/interests/{interestId}/links",
    async (int personId, int interestId, string url, AppDbContext db) =>
{
    var personInterest = await db.PersonInterests
        .FirstOrDefaultAsync(pi =>
            pi.PersonId == personId &&
            pi.InterestId == interestId);

    if (personInterest == null)
        return Results.NotFound("Personen har inte detta intresse.");

    var link = new Link
    {
        URL = url,
        PersonInterestId = personInterest.PersonInterestId
    };

    db.Links.Add(link);
    await db.SaveChangesAsync();

    return Results.Ok(link);
});

var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
db.Database.EnsureCreated();

if (!db.Persons.Any())
{
    var person = new Person
    {
        FirstName = "Aida",
        LastName = "Dehdast",
        PhoneNumber = "0765927653"
    };

    db.Persons.Add(person);

    var interest = new Interest
    {
        Title = "Badminton",
        Description = "playing badminton"
    };
    db.Interests.Add(interest);

    db.SaveChanges();

    var personInterest = new PersonInterest
    {
        PersonId = person.PersonId,
        InterestId = interest.InterestId
    };
    db.PersonInterests.Add(personInterest);

    db.SaveChanges();

    db.Links.Add(new Link
    {
        URL = "https://www.frescatisportscenter.se/badminton",
        PersonInterestId = personInterest.PersonInterestId
    });
    
    db.SaveChanges();
}

app.Run();



