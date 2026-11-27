using System;
using System.Collections.Generic;

class Team
{
    public string Name { get; set; }
    public List<string> Members { get; set; }

    public Team(string name)
    {
        Name = name;
        Members = new List<string>();

        for (int i = 1; i <= 15; i++)
        {
            Members.Add("Участник " + i);
        }
    }
}

interface IGame
{
    void Play(Team team);
}

class Beach : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " проходит испытание Пляж");
    }
}

class Mousetrap : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " проходит испытание Мышеловка");
    }
}

class Sea : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " проходит испытание Море");
    }
}

class Fishing : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " проходит испытание Рыбалка");
    }
}

class Postmen : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " проходит испытание Почтальоны");
    }
}

class Slide : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " проходит испытание Горка");
    }
}

class TreasureHunt : IGame
{
    public void Play(Team team)
    {
        Console.WriteLine(team.Name + " проходит дополнительное испытание Поиск сокровищ");
    }
}

class BigRaces
{
    private List<Team> teams;
    private List<IGame> games;

    public BigRaces()
    {
        teams = new List<Team>();
        games = new List<IGame>();
    }

    public void AddTeam(Team team)
    {
        teams.Add(team);
    }

    public void AddGame(IGame game)
    {
        games.Add(game);
    }

    public void Start()
    {
        Console.WriteLine("\nНачало Больших гонок!");

        foreach (IGame game in games)
        {
            Console.WriteLine("\nНовое испытание:");

            foreach (Team team in teams)
            {
                game.Play(team);
            }
        }

        Console.WriteLine("\nВсе испытания завершены!");
    }

    public void PlayAdditionalGame(IGame game)
    {
        Console.WriteLine("\nДополнительное испытание:");

        foreach (Team team in teams)
        {
            game.Play(team);
        }
    }
}

class Program
{
    static void Main()
    {

        BigRaces races = new BigRaces();

        Team russia = new Team("Россия");
        Team france = new Team("Франция");
        Team china = new Team("Китай");
        Team kazakhstan = new Team("Казахстан");

        races.AddTeam(russia);
        races.AddTeam(france);
        races.AddTeam(china);
        races.AddTeam(kazakhstan);

        races.AddGame(new Beach());
        races.AddGame(new Mousetrap());
        races.AddGame(new Sea());
        races.AddGame(new Fishing());
        races.AddGame(new Postmen());
        races.AddGame(new Slide());

        races.Start();

        races.AddGame(new TreasureHunt());

        races.PlayAdditionalGame(new TreasureHunt());
    }
}
