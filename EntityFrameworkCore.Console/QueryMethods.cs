using EntityFrameworkCode.Domain;
using EntityFrameworkCore.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EntityFrameworkCore.ConsoleApp;

// Methods for bringing a Single Record: .First(), .Single(), .Find(PK)

// await GetAllTeams();
// await GetAllTeamsQuerySyntax();
// await GetOneTeam();
// await GetFilteredTeams();
// await GetTeamCount();
// await GetGroupedTeams();
// await GetOrderedTeams();
// await SkipAndTake();
// await ProjectionAndSelect();
// await GetAllTeamsTracking();
// await GetAllTeamsIEnumerable();
// await GetAllTeamsIQueryable();

public static class QueryMethods
{
    private static FootballLeagueDbContext context = new FootballLeagueDbContext();

    async static Task GetAllTeamsIQueryable()
    {
        Console.WriteLine("Enter '1' -> Team with Id '1'\nEnter '2' -> Teams containing 'ar'");
        int option = Convert.ToInt32(Console.ReadLine());
        // List<Team> teamsAsList = new List<Team>();

        var teamsAsQueryable = context.Teams.AsQueryable();

        if (option == 1)
        {
            teamsAsQueryable = teamsAsQueryable.Where(q => q.Id == 1);
        }
        else if (option == 2)
        {
            teamsAsQueryable = teamsAsQueryable.Where(q => q.Name.Contains("i"));
        }

        List<Team> teams = await teamsAsQueryable.ToListAsync();
        foreach (var t in teams)
        {
            Console.WriteLine(t.Name);
        }
    }

    async static Task GetAllTeamsIEnumerable()
    {
        Console.WriteLine("Enter '1' -> Team with Id '1'\nEnter '2' -> Teams containing 'ar'");
        int option = Convert.ToInt32(Console.ReadLine());
        List<Team> teamsAsList = new List<Team>();

        teamsAsList = await context.Teams.ToListAsync();

        if (option == 1)
        {
            teamsAsList = teamsAsList.Where(q => q.Id == 1).ToList();
        }
        else if (option == 2)
        {
            teamsAsList = teamsAsList.Where(q => q.Name.Contains("i")).ToList();
        }

        foreach (var t in teamsAsList)
        {
            Console.WriteLine(t.Name);
        }
    }

    async static Task GetAllTeamsTracking()
    {
        var teamProjection = await context.Teams
            .AsNoTracking()
            .ToListAsync();

        foreach (var item in teamProjection)
        {
            Console.WriteLine(item.Id + " " + item.Name);
        }
    }

    async static Task ProjectionAndSelect()
    {
        var teamProjection = await context.Teams
            .Select(q => new { q.Id, q.Name })
            .ToListAsync();

        foreach (var item in teamProjection)
        {
            Console.WriteLine(item.Id + " " + item.Name);
        }
    }

    async static Task SkipAndTake()
    {
        int recordCount = 3;
        int page = 0;
        bool next = true;
        while (next)
        {
            var teams = await context.Teams.Skip(recordCount * page).Take(recordCount).ToListAsync();
            Console.WriteLine("\n\n");
            Console.Write("-- ");
            foreach (var team in teams)
            {
                Console.Write(team.Name + " -- ");
            }
            Console.WriteLine("\nProceed to the next page? (true/false)");
            next = Convert.ToBoolean(Console.ReadLine());
            Console.WriteLine("\n\n");
            if (!next) break;
            else page++;
        }
    }

    async static Task GetOrderedTeams()
    {
        var orderedTeams = await context.Teams
            .OrderByDescending(q => q.Name)
            .ToListAsync();

        foreach (var team in orderedTeams)
        {
            Console.WriteLine(team.Name);
        }
    }

    async static Task GetGroupedTeams()
    {
        /*
        var groupedTeams = await context.Teams
            .GroupBy(q => new { q.CreatedTime.Month })
            .Select(g => new
            {
                g.Key,
                Count = g.Count()
            })
            .ToListAsync();
        */
        var groupedTeams = await context.Teams
            .GroupBy(q => new { q.CreatedTime.Month })
            .ToListAsync();

        foreach (var group in groupedTeams)
        {
            Console.WriteLine($"{group.Key} Count: {group.Count()}");
            foreach (var team in group)
            {
                Console.Write(team.Name + " ");
            }
            Console.WriteLine();
        }

    }

    async static Task GetTeamCount()
    {
        var numberOfTeams = await context.Teams.CountAsync(q => q.Name.Contains("gh"));
        Console.WriteLine(numberOfTeams);
    }

    async static Task GetFilteredTeams()
    {
        var searchTerm = Console.ReadLine();
        // var teamFiltered = await context.Teams.Where(team => team.Name == searchTerm)
        // .ToListAsync();
        // var teamFiltered = await context.Teams.Where(team => team.Name.Contains(searchTerm))
        // .ToListAsync();
        var teamFiltered = await context.Teams.Where(team => EF.Functions.Like(team.Name, $"%{searchTerm}%"))
            .ToListAsync();
        if (teamFiltered.Any())
        {
            foreach (var team in teamFiltered)
            {
                Console.WriteLine($"{team.Id} {team.Name} {team.CreatedTime.ToShortDateString()}");
            }
        }
        else
        {
            Console.WriteLine("No such team, sorry");
        }

    }

    async static Task GetAllTeamsQuerySyntax()
    {
        var teams = await (from team in context.Teams
                           where team.Id == 1
                           select team)
                        .ToListAsync();
        foreach (var team in teams)
        {
            Console.WriteLine(team.Name);
        }
    }

    async static Task GetAllTeams()
    {
        var teams = await context.Teams
            .ToListAsync();

        foreach (var team in teams)
        {
            Console.WriteLine($"Team: {team.Name}");
        }
    }

    async static Task GetFirstOrDefaultTeam()
    {
        var teamFirst = await context.Teams.FirstOrDefaultAsync();
        if (teamFirst != null)
        {
            Console.WriteLine(teamFirst.Name);
        }
    }
}
