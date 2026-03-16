namespace Shin_Megami_Tensei;

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;


public class Affinity
{
    [JsonPropertyName("phys")]  public string Phys  { get; set; }
    [JsonPropertyName("gun")]   public string Gun   { get; set; }
    [JsonPropertyName("fire")]  public string Fire  { get; set; }
    [JsonPropertyName("ice")]   public string Ice   { get; set; }
    [JsonPropertyName("elec")]  public string Elec  { get; set; }
    [JsonPropertyName("force")] public string Force { get; set; }
    [JsonPropertyName("light")] public string Light { get; set; }
    [JsonPropertyName("dark")]  public string Dark  { get; set; }
    [JsonPropertyName("bind")]  public string Bind  { get; set; }
    [JsonPropertyName("sleep")] public string Sleep { get; set; }
    [JsonPropertyName("sick")]  public string Sick  { get; set; }
    [JsonPropertyName("panic")] public string Panic { get; set; }
    [JsonPropertyName("poison")]public string Poison{ get; set; }
}

public class Stats
{
    [JsonPropertyName("hp")]  public int HP  { get; set; }
    [JsonPropertyName("mp")]  public int MP  { get; set; }
    [JsonPropertyName("str")] public int Str { get; set; }
    [JsonPropertyName("skl")] public int Skl { get; set; }
    [JsonPropertyName("mag")] public int Mag { get; set; }
    [JsonPropertyName("spd")] public int Spd { get; set; }
    [JsonPropertyName("lck")] public int Lck { get; set; }
}

public class InfoUnit
{
    [JsonPropertyName("name")]     public string Name     { get; set; }
    [JsonPropertyName("stats")]    public Stats Stats     { get; set; }
    [JsonPropertyName("affinity")] public Affinity Affinity { get; set; }
    [JsonPropertyName("skills")]   public List<string> Skills { get; set; }
}

public class InfoSkill
{
    public string name { get; set; }
    public string type { get; set; }
    public int cost { get; set; }
    public int power { get; set; }
    public string target { get; set; }
    public string hits { get; set; }
    public string effect { get; set; }
    
}


public class GameDataDeserializer

{ //SERA NECESARIO HABER SEPARADO UNO POCO LOADUNITSFROMJSON ?

    public static List<InfoUnit> DeserializeUnitsFromJson(string json, JsonSerializerOptions options)
    {
        var units = JsonSerializer.Deserialize<List<InfoUnit>>(json, options);
        if (units == null)
        {
            return new List<InfoUnit>();
        }
        return units;
    }
    
    public static List<InfoUnit> LoadUnitsFromJson(string json)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var deserializedUnits = DeserializeUnitsFromJson(json, options);
        return deserializedUnits;
    }

    public static string ReadJsonFile(string path)
    {
        var json = File.ReadAllText(path);
        return json; 
    }

    public static List<InfoSkill> LoadFromJsonSkill(string path)
    {
        var json = File.ReadAllText(path);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<List<InfoSkill>>(json, options) ?? new List<InfoSkill>();
    }

    public static void PrintBasicUnit(List<InfoUnit> monsters)
    {
        foreach (var m in monsters)
        {
            Console.WriteLine($"{m.Name} HP:{m.Stats.HP} MP:{m.Stats.MP}");
        }
    }
    
    public static void PrintBasicSkills(List<InfoSkill> skills)
    {
        foreach (var m in skills)
        {
            Console.WriteLine($"{m.name} HP:{m.target} MP:{m.effect}");
        }
    }
}




/*
public class MonsterLoader

{
    public static List<InfoUnit> LoadFromJsonUnit(string path)
    {
        var json = File.ReadAllText(path);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<List<InfoUnit>>(json, options) ?? new List<InfoUnit>();
    }
    
    public static List<InfoSkill> LoadFromJsonSkill(string path)
    {
        var json = File.ReadAllText(path);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<List<InfoSkill>>(json, options) ?? new List<InfoSkill>();
    }


    public static void PrintBasicUnit(List<InfoUnit> monsters)
    {
        foreach (var m in monsters)
        {
            Console.WriteLine($"{m.Name} HP:{m.Stats.HP} MP:{m.Stats.MP}");
        }
    }
    
    public static void PrintBasicSkills(List<InfoSkill> skills)
    {
        foreach (var m in skills)
        {
            Console.WriteLine($"{m.name} HP:{m.target} MP:{m.effect}");
        }
    }
}

*/