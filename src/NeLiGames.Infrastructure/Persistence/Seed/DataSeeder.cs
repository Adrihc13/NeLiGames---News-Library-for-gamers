using Microsoft.EntityFrameworkCore;
using NeLiGames.Domain.Entities;

namespace NeLiGames.Infrastructure.Persistence.Seed;

public static class DataSeeder
{
    // Synchronous version: used by the EF Core tools (dotnet ef database update).
    public static void Seed(DbContext context)
    {
        if (context.Set<Platform>().Any())
        {
            return;
        }

        AddSampleData(context);
        context.SaveChanges();
    }

    // Asynchronous version: used by the app at runtime (Database.MigrateAsync).
    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken = default)
    {
        if (await context.Set<Platform>().AnyAsync(cancellationToken))
        {
            return;
        }

        AddSampleData(context);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static void AddSampleData(DbContext context)
    {
        var nes = new Platform { Name = "NES", Manufacturer = "Nintendo", ReleaseYear = 1983 };
        var megaDrive = new Platform { Name = "Mega Drive", Manufacturer = "Sega", ReleaseYear = 1988 };
        var snes = new Platform { Name = "Super Nintendo", Manufacturer = "Nintendo", ReleaseYear = 1990 };
        var playStation = new Platform { Name = "PlayStation", Manufacturer = "Sony", ReleaseYear = 1994 };
        var nintendo64 = new Platform { Name = "Nintendo 64", Manufacturer = "Nintendo", ReleaseYear = 1996 };
        var playStation2 = new Platform { Name = "PlayStation 2", Manufacturer = "Sony", ReleaseYear = 2000 };
        var xbox = new Platform { Name = "Xbox", Manufacturer = "Microsoft", ReleaseYear = 2001 };
        var pc = new Platform { Name = "PC" };
        var nintendoSwitch = new Platform { Name = "Nintendo Switch", Manufacturer = "Nintendo", ReleaseYear = 2017 };
        var playStation5 = new Platform { Name = "PlayStation 5", Manufacturer = "Sony", ReleaseYear = 2020 };
        var xboxSeries = new Platform { Name = "Xbox Series X|S", Manufacturer = "Microsoft", ReleaseYear = 2020 };

        context.Set<Platform>().AddRange(
            nes, megaDrive, snes, playStation, nintendo64, playStation2,
            xbox, pc, nintendoSwitch, playStation5, xboxSeries);

        context.Set<Game>().AddRange(
            new Game { Title = "Super Mario Bros.", Platform = nes, ReleaseDate = new DateOnly(1985, 9, 13) },
            new Game { Title = "The Legend of Zelda", Platform = nes, ReleaseDate = new DateOnly(1986, 2, 21) },
            new Game { Title = "Super Mario World", Platform = snes, ReleaseDate = new DateOnly(1990, 11, 21) },
            new Game { Title = "Sonic the Hedgehog", Platform = megaDrive, ReleaseDate = new DateOnly(1991, 6, 23) },
            new Game { Title = "Super Mario 64", Platform = nintendo64, ReleaseDate = new DateOnly(1996, 6, 23) },
            new Game { Title = "Final Fantasy VII", Platform = playStation, ReleaseDate = new DateOnly(1997, 1, 31) },
            new Game { Title = "Metal Gear Solid", Platform = playStation, ReleaseDate = new DateOnly(1998, 9, 3) },
            new Game { Title = "The Legend of Zelda: Ocarina of Time", Platform = nintendo64, ReleaseDate = new DateOnly(1998, 11, 21) },
            new Game { Title = "Halo: Combat Evolved", Platform = xbox, ReleaseDate = new DateOnly(2001, 11, 15) },
            new Game { Title = "Shadow of the Colossus", Platform = playStation2, ReleaseDate = new DateOnly(2005, 10, 18) },
            new Game { Title = "The Witcher 3: Wild Hunt", Platform = pc, ReleaseDate = new DateOnly(2015, 5, 19) },
            new Game { Title = "The Legend of Zelda: Breath of the Wild", Platform = nintendoSwitch, ReleaseDate = new DateOnly(2017, 3, 3) },
            new Game { Title = "Blasphemous", Platform = pc, ReleaseDate = new DateOnly(2019, 9, 10) },
            new Game { Title = "Elden Ring", Platform = playStation5, ReleaseDate = new DateOnly(2022, 2, 25) });
    }
}
