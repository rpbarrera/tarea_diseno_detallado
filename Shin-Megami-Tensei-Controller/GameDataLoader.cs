namespace Shin_Megami_Tensei;

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;



public class GameData

{
    public List<InfoUnit> Monsters { get; set; }
    public List<InfoUnit> Samurais { get; set; }
    public List<InfoSkill> Skills {get; set; }

    public GameData(List<InfoUnit> monsters, List<InfoUnit> samurais, List<InfoSkill> skills)
    {
        Monsters = monsters;
        Samurais = samurais;
        Skills = skills;
    }
}

public class GameDataLoader //ESTO CUENTA COMO CODIGO REPETIDO ???? AAAAAA
{
    public static string CreatePath(string folder, string fileName)
    {
        return Path.Combine(folder, fileName);
    }

    public static List<InfoUnit>  LoadMonstersData(string monstersPath)
    {
        var monstersFileContent = File.ReadAllText(monstersPath);
        var monsters = GameDataDeserializer.LoadUnitsFromJson(monstersFileContent);
        return monsters;
    }

    public static List<InfoUnit>  LoadSamuraisData(string samuraisPath)
    {
        var samuraisFileContent = File.ReadAllText(samuraisPath);
        var samurais = GameDataDeserializer.LoadUnitsFromJson(samuraisFileContent);

        return samurais;
    }

    public static List<InfoSkill>  LoadSkillsData(string skillsPath)
    {
        var skills = GameDataDeserializer.LoadFromJsonSkill(skillsPath);

        return skills;
    }

    public static GameData Load()
    {
        var monstersPath = CreatePath("data", "monsters.json");
        var samuraisPath = CreatePath("data", "samurai.json");
        var skillsPath = CreatePath("data", "skills.json");

        var monsters = LoadMonstersData(monstersPath);
        var samurais = LoadSamuraisData(samuraisPath);
        var skills = LoadSkillsData(skillsPath);

        return new GameData(monsters, samurais, skills);
    }

}