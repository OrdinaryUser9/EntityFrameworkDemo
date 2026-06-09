using EntityFrameworkCode.Domain;
using EntityFrameworkCore.Data;
using EntityFrameworkCore.Data.Migrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Threading.Channels;


using var context = new FootballLeagueDbContext();
Console.WriteLine(context.DbPath);

/*
var newCoach = new Coach
{
    Name = "Jose Mourinho",
    CreatedTime = new DateTime(2026, 3, 17)
};

var newCoach1 = new Coach
{
    Name = "Theodore Whitmore",
    CreatedTime = new DateTime(2026, 4, 20)
};

var newCoach2 = new Coach
{
    Name = "Qurban Qurbanov",
    CreatedTime = new DateTime(2026, 3, 5)
};

List<Coach> coaches = new List<Coach>()
{
    newCoach1,
    newCoach2
};

foreach(var coach in coaches)
{
    await context.Coaches.AddAsync(coach);
}

Console.WriteLine(context.ChangeTracker.DebugView.LongView);
await context.SaveChangesAsync();
Console.WriteLine(context.ChangeTracker.DebugView.LongView);

await context.Coaches.AddRangeAsync(coaches);
Console.WriteLine(context.ChangeTracker.DebugView.LongView);
await context.SaveChangesAsync();
Console.WriteLine(context.ChangeTracker.DebugView.LongView);

////////////////////////////////////////////////////////////////////

*/


