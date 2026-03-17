namespace Shin_Megami_Tensei;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Shin_Megami_Tensei_View;


public class Tablero 
{
    private View _view;

    //NUEVO DE PRUEBA

    private readonly TeamData _team1 = new TeamData();
    private readonly TeamData _team2 = new TeamData();
    public TeamData GetTeam(bool isTeam1) => isTeam1 ? _team1 : _team2;
 //Recibe el bool y devuelve el TeamData correspondiente. Toda la lógica de "¿qué equipo es?" queda centralizada aquí
    private const int BoardSlots = 4;
    private const int ReserveSlots = 8;
    public Unit?[] ZonePlayer1 { get; } = new Unit?[BoardSlots];
    public Unit?[] ZonePlayer2 { get; } = new Unit?[BoardSlots];
    public Unit?[] ReservePlayer1 { get; } = new Unit?[ReserveSlots];
    public Unit?[] ReservePlayer2 { get; } = new Unit?[ReserveSlots];
    
    private bool IsZone1Ocupied = false;
    private bool IsZone2Ocupied = false;

    private int FullTurnsPlayer1 = 0; 
    private int FullTurnsPlayer2 = 0;
    private int BlinkingTurnPlayer1 = 0;
    private int BlinkingTurnPlayer2 = 0;
    
    
    private List<InfoUnit> _catalogoMonsters = new();
    private Dictionary<string, InfoUnit> _MonstersDict = new(StringComparer.OrdinalIgnoreCase);
    
    private List<InfoUnit> _catalogosamurai = new();
    private Dictionary<string, InfoUnit> _SamuraisDict = new(StringComparer.OrdinalIgnoreCase);
    
    private List<InfoSkill> _catalogoskills = new();
    private Dictionary<string, InfoSkill> _SkillsDict = new(StringComparer.OrdinalIgnoreCase);
    
    public Tablero(View view){
        _view = view;   
    }
    
    public int CalculateInitialFullTurns(Unit?[] zonePlayer)
    {
        int UnitsAlive = 0;
        for (int i = 0; i < zonePlayer.Length; i++)
        {
            var u = zonePlayer[i];
            if (u != null && u.Alive)
            {
                UnitsAlive++;
            }
        }
        return(UnitsAlive);
    }

    private static int GetFirstEmptyIndex(Unit?[] zone)
    {
        for (int i = 0; i < zone.Length; i++)
        {
            if (zone[i] == null || zone[i]!.Vacio)
                return i;
        }
        return -1;
    }

    public void AddInfoMonsters(IEnumerable<InfoUnit> catalogoMonsters, string tipo)
    {
        var lista = (catalogoMonsters ?? Enumerable.Empty<InfoUnit>()).ToList();
        if (tipo == "Monsters")
        {
            _catalogoMonsters = lista;
            _MonstersDict = lista.ToDictionary(m => m.Name, m => m, StringComparer.OrdinalIgnoreCase);
        }

        if (tipo == "Samurai")
        {
            _catalogosamurai = lista;
            _SamuraisDict = lista.ToDictionary(m => m.Name, m => m, StringComparer.OrdinalIgnoreCase);
            
        }
        
    }

    public void AddInfoSkill(IEnumerable<InfoSkill> catalogoSkills, string tipo)
    {
        var lista = (catalogoSkills ?? Enumerable.Empty<InfoSkill>()).ToList();
        _catalogoskills = lista;
        _SkillsDict = lista.ToDictionary(m => m.name, m => m, StringComparer.OrdinalIgnoreCase);
       /* foreach (var skill in catalogoSkills)
        {
            Console.WriteLine(skill.name);
        }*/
    }
    
    public InfoUnit? FindMonster(string name,string tipo)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;

        var key = name.Trim();

        if (tipo == "Samurai")
        {
            var ObjectSamurai = FindSamurai(key);
            return ObjectSamurai; 
        }

        if (tipo == "Monsters")
        {
            var ObjectMonster = FindMonster(key);
            return ObjectMonster; 
        }
       /* if (_MonstersDict.ContainsKey(key))
            return _MonstersDict[key];
        return null;*/
       return null;
    }

    public InfoUnit? FindSamurai(string name)
    {
        if (_SamuraisDict.ContainsKey(name))
            return _SamuraisDict[name];
        return null;
    }
    public InfoUnit? FindMonster(string name)
    {
        if (_MonstersDict.ContainsKey(name))
            return _MonstersDict[name];
        return null;
    }
    
    public int FindIndexSamurai(List<string> team)
    {
        for (int index = 0; index < team.Count; index++)
        {
            string unit = team[index];
            if (unit?.IndexOf("[Samurai]", StringComparison.OrdinalIgnoreCase) >= 0)
                return index;
        }
        return -1;
    }
    
    public List<int> FindIndexMonsters(List<string> team)
    {
        var indices = new List<int>();

        for (int index = 0; index < team.Count; index++)
        {
            string unit = team[index];

            // chequea que no sea nulo y que no contenga "[Samurai]"
            if (unit == null || unit.IndexOf("[Samurai]", StringComparison.OrdinalIgnoreCase) < 0)
            {
                indices.Add(index);

                
            }
        }

        return indices;
    }

    
    public void CreateAndPosicionarSamurai(List<string> team, string idteam)
    {
        int idx = FindIndexSamurai(team);
        if (idx < 0) return; // no hay Samurai

        const string marker = "[Samurai]";
        string raw = team[idx] ?? string.Empty;

        int p = raw.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (p < 0) return; 

        string name = raw.Substring(p + marker.Length)
            .TrimStart(' ', '\t', '-', ':', ',', ';')
            .Trim();

        var skills = ExtractSkills(name); 
            

        int idxParen = name.IndexOf("(");
        if (idxParen >= 0)
        {
            name = name.Substring(0, idxParen).Trim();
        }
        
        if (string.IsNullOrWhiteSpace(name)) return; 

        var info = FindMonster(name,"Samurai");

        if (info is null) return; 
        string typeunit = "Samurai";
        
        var datosSamurai = new List<string> { typeunit };
        datosSamurai.AddRange(skills);
        
        
        // 4) posicionar en la primera casilla de ZonePlayer1
        if (idteam == "team1")
        {
            ZonePlayer1[0] = CreateSamuraiFromInfo(info, datosSamurai);
            ZonePlayer1[0].Vacio = false; 
            IsZone1Ocupied = ZonePlayer1[0] is not null && ZonePlayer1[0]!.Vacio == false;

        }

        if (idteam == "team2")
        {
            ZonePlayer2[0] = CreateSamuraiFromInfo(info, datosSamurai);
            ZonePlayer2[0].Vacio = false;
            IsZone2Ocupied = ZonePlayer2[0] is not null && ZonePlayer2[0]!.Vacio == false;

        }
    }


    public List<string> FindMonstersFromIndex(List<string> team, List<int> ListIndex)
    {
        var nameMonsters = new List<string>();
        foreach (var idx in ListIndex)
        {
            if (idx >= 0 && idx < team.Count)
            { nameMonsters.Add(team[idx]);  }
        }
        return nameMonsters;
    }

    private void PlaceUnitInTeam(Unit unit, string idteam)
    {
        // Asegurar que entra marcada como ocupada
        unit.Vacio = false;

        if (idteam == "team1")
        {
            int pos = GetFirstEmptyIndex(ZonePlayer1);
            if (pos >= 0)
            {
                ZonePlayer1[pos] = unit;
                IsZone1Ocupied = ZonePlayer1[pos] is not null && ZonePlayer1[pos]!.Vacio == false;
                return;
            }

            // Zona llena → intentar en reserva
            int posRes = GetFirstEmptyIndex(ReservePlayer1);
            if (posRes >= 0)
            {
                ReservePlayer1[posRes] = unit;
                // si quieres, puedes loguear que se fue a reserva:
                // _view.WriteLine($"[INFO] {unit.Name} colocado en ReservePlayer1[{posRes}]");
                return;
            }

            // Si también la reserva está llena, no hacemos nada (o puedes avisar):
            // _view.WriteLine($"[WARN] No hay espacio para {unit.Name} en team1 (zona y reserva llenas).");
        }
        else if (idteam == "team2")
        {
            int pos = GetFirstEmptyIndex(ZonePlayer2);
            if (pos >= 0)
            {
                ZonePlayer2[pos] = unit;
                IsZone2Ocupied = ZonePlayer2[pos] is not null && ZonePlayer2[pos]!.Vacio == false;
                return;
            }

            // Zona llena → intentar en reserva
            int posRes = GetFirstEmptyIndex(ReservePlayer2);
            if (posRes >= 0)
            {
                ReservePlayer2[posRes] = unit;
                // _view.WriteLine($"[INFO] {unit.Name} colocado en ReservePlayer2[{posRes}]");
                return;
            }

            // _view.WriteLine($"[WARN] No hay espacio para {unit.Name} en team2 (zona y reserva llenas).");
        }
    }


    

    public void CreateAndPosicionarMonsters(List<string> team, string idteam)
    {
        var idx_monsters = FindIndexMonsters(team);
        var name_monsters = FindMonstersFromIndex(team, idx_monsters);
        

        string typeunit = "Monsters";
        

        foreach (var name in name_monsters)
        {
            if (string.IsNullOrWhiteSpace(name))
                continue;

            var info = FindMonster(name, "Monsters");
            
            if (info == null)
                continue;
            var skills = info.Skills;


           

            var datosMonster = new List<string> { "Monsters" };
            datosMonster.AddRange(skills);

            var unit = CreateMonsterFromInfo(info, datosMonster);
            if (unit == null)
                continue;

            PlaceUnitInTeam(unit, idteam);

           
        }
    }
    


    public List<string> ExtractSkills(string rawString)
    {
        if (string.IsNullOrWhiteSpace(rawString))
            return new List<string>();
        
        var matches = Regex.Matches(rawString, @"\(([^)]*)\)");
        
        var skills = new List<string>();
        foreach (Match m in matches)
        {
            // lo que está dentro de los paréntesis
            var inner = m.Groups[1].Value;

            // separar por coma y limpiar espacios
            var parts = inner.Split(',')
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrWhiteSpace(s));

            skills.AddRange(parts);
        }

        return skills;
    }
    
    
    private Samurai CreateSamuraiFromInfo(InfoUnit GeneralStats, List<string> typeAndSkills)
    {
        var stats = GeneralStats.Stats ?? new Stats();
        string team = typeAndSkills[0];
        var skills = GenerateListSkills(typeAndSkills);
        
        var samurai = new Samurai
        {
            Name = GeneralStats.Name,
            Team = team,
            HpMax = stats.HP,
            Hp = stats.HP,
            MpMax = stats.MP,
            Mp = stats.MP,
            Str = stats.Str,
            Skl = stats.Skl,
            Mag = stats.Mag,
            Spd = stats.Spd,
            Lck = stats.Lck,
            Affinities = MapAffinities(GeneralStats.Affinity)
        };
        samurai.Skills = skills;

        return samurai;
        
    }
    
    private Monster CreateMonsterFromInfo(InfoUnit GeneralStats, List<string> typeAndSkills)
    {
        var stats = GeneralStats.Stats ?? new Stats();
        string team = typeAndSkills[0];
        var skills = GenerateListSkills(typeAndSkills);
        
        var monster = new Monster
        {
            Name = GeneralStats.Name,
            Team = team,
            HpMax = stats.HP,
            Hp = stats.HP,
            MpMax = stats.MP,
            Mp = stats.MP,
            Str = stats.Str,
            Skl = stats.Skl,
            Mag = stats.Mag,
            Spd = stats.Spd,
            Lck = stats.Lck,
            Affinities = MapAffinities(GeneralStats.Affinity)
        };
        
        monster.Skills = skills;


        return monster;
        
    }

    
    public List<Skill> GenerateListSkills(List<string> typeAndSkills)
    {
        var result = new List<Skill>();

        foreach (var skillName in typeAndSkills.Skip(1))
        {
            if (_SkillsDict.TryGetValue(skillName, out var info))
            {

                result.Add(MapToSkill(info));
            }
            else
            
                _view.WriteLine($"⚠️ Skill '{skillName}' no encontrada en catálogo InfoSkill");
        }

        return result;
    }
    
    
    private static Skill MapToSkill(InfoSkill info)
    {
        string hitsStr = info.hits ?? "1";
        int minHit, maxHit;

        if (hitsStr.Contains("-"))
        {
            var parts = hitsStr.Split('-', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 2 &&
                int.TryParse(parts[0].Trim(), out var left) &&
                int.TryParse(parts[1].Trim(), out var right))
            {
                minHit = left;
                maxHit = right;
            }
            else
            {
                minHit = maxHit = 1;
            }
        }
        else
        {
            if (!int.TryParse(hitsStr, out minHit))
                minHit = 1;
            maxHit = minHit;
        }

        if (minHit <= 0) minHit = 1;
        if (maxHit <= 0) maxHit = 1;

        return new Skill(
            name: info.name,
            power: info.power,
            cost: info.cost,
            typeskill: info.type,
            target: info.target,
            hits: maxHit,     // puedes decidir cuál usar como "hits" base
            effect: info.effect,
            maxHit: maxHit,
            minHit: minHit
        );
    }

    
    public void ShowZonePlayer(Unit?[] zonePlayer)
    {
        string[] letras = { "A", "B", "C", "D" };

        if (zonePlayer is null)
        {
            _view.WriteLine("(zona nula)");
            return;
        }

        for (int i = 0; i < zonePlayer.Length; i++)
        {
            var u = zonePlayer[i];

            if (u is null || u.Vacio)
            {
                _view.WriteLine($"{letras[i]}-");
                continue;
            }
            
            string skillsStr = "(sin skills)";

            if (u is Monster m && m.Skills?.Count > 0)
            {
                skillsStr = string.Join(", ", m.Skills.Select(s => s.Name));
            }
            else if (u is Samurai s && s.Skills?.Count > 0)
            {
                skillsStr = string.Join(", ", s.Skills.Select(sk => sk.Name));
            }
            /*
            if (u.Hp <= 0) // opcional: || !u.Alive
            {
                _view.WriteLine($"{letras[i]}-");
                continue;
            }*/
           // _view.WriteLine($"{letras[i]}-{u.Name} HP:{u.Hp}/{u.HpMax} MP:{u.Mp}/{u.MpMax}");
            
            if (u is Monster)
            {
                // Monstruo KO -> solo letra
                if (u.Hp <= 0)
                {
                    _view.WriteLine($"{letras[i]}-");
                    continue;
                }

                // Monstruo vivo -> stats
                _view.WriteLine($"{letras[i]}-{u.Name} HP:{u.Hp}/{u.HpMax} MP:{u.Mp}/{u.MpMax}");
                continue;
            }

            if (u is Samurai)
            {
                // Samurai: siempre mostrar stats (incluso KO)
                int hpShown = Math.Max(0, u.Hp); // evita negativos
                string ko = u.Hp <= 0 ? " (KO)" : "";
                _view.WriteLine($"{letras[i]}-{u.Name} HP:{hpShown}/{u.HpMax} MP:{u.Mp}/{u.MpMax}");
                continue;
            }

            // Cualquier otro tipo de Unit: trata como antes
            if (u.Hp <= 0)
            {
                _view.WriteLine($"{letras[i]}-");
                continue;
            }

            _view.WriteLine($"{letras[i]}-{u.Name} HP:{u.Hp}/{u.HpMax} MP:{u.Mp}/{u.MpMax}");
        }
        
    }

    public int ShowUnitsToInvoke(bool currentTeam)
    {
        
        var reserva = currentTeam ? ReservePlayer1 : ReservePlayer2;
        _view.WriteLine("Seleccione un monstruo para invocar");
        int shown = 0;
        if (reserva != null)
        {
            for (int i = 0; i < reserva.Length; i++)
            {
                var u = reserva[i];

                // Solo mostramos monstruos realmente colocados (no nulos/“vacíos”) y vivos
                if (u is Monster m && !m.Vacio)
                {
                    shown++;
                    _view.WriteLine($"{shown}-{m.Name} HP:{Math.Max(0, m.Hp)}/{m.HpMax} MP:{m.Mp}/{m.MpMax}");
                }
            }
        }

        // Si no hay ninguno, igualmente se ofrece cancelar como opción 1
        _view.WriteLine($"{shown + 1}-Cancelar");
        return (shown+1);

    }
    
    public static string ExtractNameAfterMarker(string raw, string marker)
    {
        if (string.IsNullOrEmpty(raw) || string.IsNullOrEmpty(marker))
            return string.Empty;

        int p = raw.IndexOf(marker);
        if (p == -1)
            return string.Empty;

        // Tomar lo que viene después del marker y limpiar separadores comunes
        string name = raw.Substring(p + marker.Length)
            .TrimStart(' ', '\t', '-', ':', ',', ';')
            .Trim();

        // Si hay paréntesis, quedarse solo con lo que está antes
        int idxParen = name.IndexOf("(");
        if (idxParen >= 0)
        {
            name = name.Substring(0, idxParen).Trim();
        }

        return name;
    }
    
    private static AffinityRank ParseRank(string? s)
    {
        if (string.IsNullOrWhiteSpace(s)) return AffinityRank.Normal;
        s = s.Trim().ToLowerInvariant();
        return s switch
        {
            "wk" or "weak"        => AffinityRank.Weak,
            "rs" or "resist" or "res" => AffinityRank.Resist,
            "nu" or "null" or "nul"   => AffinityRank.Null,
            "rp" or "repel"           => AffinityRank.Repel,
            "dr" or "drain"           => AffinityRank.Drain,
            "-" or "none"             => AffinityRank.Normal,
            _                          => AffinityRank.Normal
        };
    }

    private static Dictionary<Element, AffinityRank> MapAffinities(Affinity a)
    {
        var d = new Dictionary<Element, AffinityRank>();
        if (a == null) return d;
        d[Element.Phys]  = ParseRank(a.Phys);
        d[Element.Gun]   = ParseRank(a.Gun);
        d[Element.Fire]  = ParseRank(a.Fire);
        d[Element.Ice]   = ParseRank(a.Ice);
        d[Element.Elec]  = ParseRank(a.Elec);
        d[Element.Force] = ParseRank(a.Force);
        d[Element.Light] = ParseRank(a.Light);
        d[Element.Dark]  = ParseRank(a.Dark);
        d[Element.Bind]  = ParseRank(a.Bind);
        d[Element.Sleep] = ParseRank(a.Sleep);
        d[Element.Sick]  = ParseRank(a.Sick);
        d[Element.Panic] = ParseRank(a.Panic);
        d[Element.Poison]= ParseRank(a.Poison);
        return d;
    }


    
}

//DE AQUI HACIA ABAJO DEBERIA PONERLAS EN OTRO ARCHIVO QUE SE IMPORTE

public class Skill
{
    public string Name { get; set; }
    public int Power { get; set; }
    public int Cost { get; set; }
    public string TypeSkill { get; set; }
    public string Target { get; set; }
    public int Hits { get; set; }
    public string Effect { get; set; }
    public int max_hit { get; set; }
    public int min_hit { get; set; }

    

    public Skill(string name, int power, int cost, string typeskill, string target, int hits, string effect, int maxHit, int minHit )
    {
        Name = name;
        Power = power;
        Cost = cost;
        TypeSkill = typeskill;
        Target = target;
        Hits = hits; 
        Effect = effect;
        max_hit = maxHit;
        min_hit = minHit;   
        
    }
}

public enum Element { Phys, Gun, Fire, Ice, Elec, Force, Light, Dark, Bind, Sleep, Sick, Panic, Poison }
public enum AffinityRank { Normal, Weak, Resist, Null, Repel, Drain }

//VOY A TENER QUE ARREGLAR LO DEL PRIVATE EN HP D: 

public class Unit
{
    public string Name { get; set; }
    public string Team { get; set; }
    public int HpMax { get; set; }
    public int Hp { get; set; }
    public int MpMax { get; set; }
    public int Mp { get; set; }
    public int Str { get; set; }
    public int Skl { get; set; }
    public int Mag {get;set;}
    public int Spd {get;set;}
    public int Lck{get;set;}
    public bool Vacio = true;
    public bool Alive = true;
    
    public Dictionary<Element, AffinityRank> Affinities { get; set; } =  Enum.GetValues<Element>().ToDictionary(el => el, _ => AffinityRank.Normal);
    
    public AffinityRank GetAffinity(Element e)
        => Affinities[e];

    public void TakeDamage(int damage)
    {
        Hp -= damage;
        if (Hp <= 0)
        {
            Hp = 0;
            Alive = false;
        }
    }

    public void Heal(int amount)
    {
        if (!Alive) return; // no se puede curar a un KO
        Hp = Math.Min(HpMax, Hp + amount);
    }
    
    
    



}

class Monster : Unit
{
    public List<Skill> Skills { get; set; } = new();
    public Monster() { Vacio = false; }
    
}

class Samurai : Unit
{
    public List<Skill> Skills { get; set; } = new();
    public Samurai() { Vacio = false; }
    
}
