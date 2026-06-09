using EntityFrameworkCode.Domain;
using EntityFrameworkCore.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntityFrameworkCore.ConsoleApp;

public static class CommandMethods
{
    private static FootballLeagueDbContext context = new FootballLeagueDbContext();

    public async static Task InsertCoaches()
    {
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

        foreach (var coach in coaches)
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
    }

    public async static Task UpdateCoaches()
    {
        // With Tracking

        var coach = await context.Coaches.FindAsync(4);

        coach.Name = "Nicat Rustamli";
        coach.CreatedTime = DateTime.Now;

        await context.SaveChangesAsync();


        // No Tracking 

        var coach1 = await context.Coaches
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == 3);

        coach1.Name = "Testing Tracking Behaviour";

        Console.WriteLine(context.ChangeTracker.DebugView.LongView);
        //context.Update(coach1);
        context.Entry(coach1).State = EntityState.Modified;
        Console.WriteLine(context.ChangeTracker.DebugView.LongView);
        await context.SaveChangesAsync();
        Console.WriteLine(context.ChangeTracker.DebugView.LongView);
    }

    public async static Task DeleteCoaches()
    {
        var coach = await context.Coaches.FindAsync(2);
        if (coach != null)
        {
            context.Remove(coach);
        }
        await context.SaveChangesAsync();
    }

    public async static Task ExecuteDeleteCoaches()
    {
        //var coaches = await context.Coaches.Where(q => q.Name == "Theodore Whitmore").ToListAsync();
        //context.RemoveRange(coaches);
        //await context.SaveChangesAsync();

        await context.Coaches
            .Where(q => q.Name == "Theodore Whitmore")
            .ExecuteDeleteAsync();
    }

    public async static Task ExecuteUpdateCoaches()
    {
        await context.Coaches
            .Where(q => q.Name == "Qurban Qurbanov")
            .ExecuteUpdateAsync(set => set
                .SetProperty(prop => prop.Name, "Pep Guardiola")
                .SetProperty(prop => prop.CreatedTime, DateTime.Now));
    }


}
