using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Shin_Megami_Tensei;

public class FindingTools
{
    public bool FindThisString(string texto, string busqueda)
    {
        if (string.IsNullOrEmpty(texto) || string.IsNullOrEmpty(busqueda))
            return false;

        return texto.Contains(busqueda);
    }

    public int RepeatedStrings(List<string> TeamList, string busqueda)
    {
        int TimesRepeated = 0;
        foreach (var item in TeamList)
        {
            if (FindThisString(item, busqueda))
            {
                TimesRepeated++;
            }
        }

        return TimesRepeated;
    }

    public int CountValuesInsideParenthesis(string texto)
    {
        Match match = Regex.Match(texto, @"\((.*?)\)");

        if (match.Success)
        {
            string contenido = match.Groups[1].Value;

            string[] valores = contenido.Split(',', StringSplitOptions.RemoveEmptyEntries);

            return valores.Length;
        }

        return 0;
    }
}

public class ValidationTeam
    {
        private FindingTools ValidationTeamTools = new FindingTools();

        public bool IsThereASamurai(List<string> TeamList)
        {
            if (ValidationTeamTools.RepeatedStrings(TeamList, "[Samurai]") == 0)
            {
                return false;
            }

            return true;
        }

        public bool MoreThanOneSamurai(List<string> TeamList)
        {
            if (ValidationTeamTools.RepeatedStrings(TeamList, "[Samurai]") == 0 ||
                ValidationTeamTools.RepeatedStrings(TeamList, "[Samurai]") == 1)
            {
                return false;
            }

            return true;
        }

        public bool ExceedLimit8Units(List<string> TeamList)
        {
            int NumberObjects = TeamList.Count;
           return NumberObjects > 8;

        }

        public bool TeamHasRepeatedUnits(List<string> TeamList)
        {
            return TeamList.GroupBy(x => x).Any(g => g.Count() > 1);
        }

        public int CountHabilitiesSamurai(List<string> TeamList)
        {
            foreach (var item in TeamList)
                if (ValidationTeamTools.FindThisString(item, "[Samurai]"))
                {
                    int NumberHabilities = ValidationTeamTools.CountValuesInsideParenthesis(item);

                    return NumberHabilities;
                }

            return 0;
        }

        public bool SamuraiExceedNumberHabilities(List<string> TeamList)
        {
            int NumberHabilitiesSamurai = CountHabilitiesSamurai(TeamList);
            if (NumberHabilitiesSamurai > 8)
            {
                return true;
            }

            return false;
        }
        
        public int FindDuplicateSamuraiHabilities(List<string> TeamList)
        {
            foreach (var item in TeamList)
                if (ValidationTeamTools.FindThisString(item, "[Samurai]"))
                {
                    int Habilities = ValidationTeamTools.CountValuesInsideParenthesis(item);

                    return Habilities;
                }

            return 0;
        }
        public bool SamuraiHasRepeatedHabilities(List<string> TeamList)
        {
            foreach (var item in TeamList)
            {
                if (ValidationTeamTools.FindThisString(item, "[Samurai]"))
                {
                    var m = Regex.Match(item, @"\((.*?)\)");
                    if (!m.Success) return false; // sin paréntesis => sin habilidades => no hay repetidas
                    var skills = m.Groups[1].Value
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    return skills.GroupBy(s => s).Any(g => g.Count() > 1);
                }
            }
            return false;
        }

    }
    
    
    