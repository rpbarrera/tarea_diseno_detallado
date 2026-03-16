using System.Collections.Generic;
using System.IO; 

using Shin_Megami_Tensei_View;

namespace Shin_Megami_Tensei;

public class Game
{
    private View _view;
    private string _teamsFolder;
    private ValidationTeam TeamValidator = new ValidationTeam();
    private readonly GameData _gameData;
    private readonly Validator _validator = new Validator();

    public Game(View view, string teamsFolder)
    {
        _view = view;
        _teamsFolder = teamsFolder;
        _gameData = GameDataLoader.Load();

    }
    
    private string[] GetAvailableTeams()
    {
        if (!Directory.Exists(_teamsFolder))
            return Array.Empty<string>();

        string[] dirs = Directory.GetFiles(_teamsFolder, "*", SearchOption.TopDirectoryOnly);

        return dirs;
    }
    
    private void ShowArrayOfOptions(string[] options)
    { 
        for (int i = 0; i < options.Length; i++)
            _view.WriteLine($"{i}: {Path.GetFileName(options[i])}");
    }

    //PUEDE IR EN UNA CLASE EXTERNA ? 
    private Dictionary<int, string> SaveArrayOfOptions(string[] options)
    {
        var indexToFile = new Dictionary<int, string>(options.Length);
        for (int i = 0; i < options.Length; i++)
            indexToFile[i] = options[i];
        return indexToFile;
    }

    private int AskForInput()
    {
        string input = _view.ReadLine();
        return int.Parse(input);
    }

    //PUEDE IR EN UNA CLASE EXTERNA
    private string ReadInfoTeams(string PathTeamSelected)
    {
        var content = string.Empty;
        content = File.ReadAllText(PathTeamSelected);
        return content;
    }

    //PUEDE IR EN UNA CLASE EXTERNA 
    private List<string> SaveTeamsIntoList(string StringTeamSelected)
    {
        var LinesTeams = StringTeamSelected
            .Split(new[] { "\r\n", "\n" }, StringSplitOptions.None) 
            .ToList();
        return LinesTeams;
    }
    
    private void PrintList(List<string> items)
    {
        foreach (var item in items)
        {
            _view.WriteLine($"{item} [EOL]");
        }
    }

    private List<string> ObtainPlayer2Team(List<string> original)
    {
        int index = original.IndexOf("Player 2 Team");

        if (index == -1)
        {
            // Si no se encuentra el separador,retorna una lista vacia 
            return new List<string>();
        }

        // Todo lo que está después del separador
        var lista2 = original.GetRange(index +1, original.Count - (index + 1));

        return (lista2);
    }

    private List<string> ObtainPlayer1Team(List<string> original)
    {
        int index = original.IndexOf("Player 2 Team");

        if (index == -1)
        {
            return (new List<string>(original));
        }

        // Todo lo que está antes del separador
        var lista1 = original.GetRange(1, index-1);
        return (lista1);
    }
    
    //PUEDE IR EN UNA CLASE EXTERNA
    public int FindSamurai(List<string> team)
    {
        for (int index = 0; index < team.Count; index++)
        {
            string unit = team[index];
            if (unit?.IndexOf("[Samurai]", StringComparison.OrdinalIgnoreCase) >= 0)
                return index;
        }
        return -1;
    }

    private void ShowConsoleMessage(string message)
    {
        _view.WriteLine(message);
    }
    

    public void Play()
    {
        ShowConsoleMessage("Elige un archivo para cargar los equipos");
        
        string[] teamsRoutes = GetAvailableTeams();                                      //obtener ruta team 
        if (teamsRoutes.Length == 0)                                                     // chequear haya carpetas
        {
            ShowConsoleMessage($"No se encontraron carpetas dentro de: {_teamsFolder}");
            return;
        }

        var listaTeams = SaveArrayOfOptions(teamsRoutes);              // crear diccionario opciones
        ShowArrayOfOptions(teamsRoutes);                                                //mostrar opciones
        int IntTeamSelected = AskForInput(); //seleccion de equipo
        var RouteTeamSelected = listaTeams[IntTeamSelected]; //indexacion de team elegido
        
        var ArchiveTeamSelected = Path.GetFileName(RouteTeamSelected);            
        var RawContentArchiveTeam = ReadInfoTeams(RouteTeamSelected);             //leer informacion equipo
        var ListofTeams = SaveTeamsIntoList(RawContentArchiveTeam);          //guardar info equipo en lista

        var Player1Team = ObtainPlayer1Team(ListofTeams);                   // obtener equipo1
        var Player2Team = ObtainPlayer2Team(ListofTeams);                   // obtener equipo2
        
        if (_validator.ComprobateRequisitesForValidTeam(Player1Team) || _validator.ComprobateRequisitesForValidTeam(Player2Team))
        {
            ShowConsoleMessage("Archivo de equipos inválido");
            ShowConsoleMessage("[EndOfFile]");
            return; 
        }
        
        int indexsamuraipl1 = FindSamurai(Player1Team);
        int indexsamuraipl2 = FindSamurai(Player2Team);
    
        Tablero tablero = new Tablero(_view);
        tablero.AddInfoMonsters(_gameData.Monsters, "Monsters");
        tablero.AddInfoMonsters(_gameData.Samurais, "Samurai");
        tablero.AddInfoSkill(_gameData.Skills, "Skills");

        tablero.CreateAndPosicionarSamurai(Player1Team, "team1");
        
        tablero.CreateAndPosicionarSamurai(Player2Team, "team2");
        
        tablero.CreateAndPosicionarMonsters(Player1Team, "team1");
        tablero.CreateAndPosicionarMonsters(Player2Team, "team2");
        
        var monsterprueba = tablero.ZonePlayer2[1] as Monster;

        FlowTurns flow = new FlowTurns(tablero, maxHit: 3, minHit: 1, _view);
        
        flow.GameFlow();
        
    }
}
