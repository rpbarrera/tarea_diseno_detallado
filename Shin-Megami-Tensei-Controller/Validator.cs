using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Shin_Megami_Tensei;


public class Validator
{
    private FindingTools ValidationTeamTools = new FindingTools();


    public Validator()
    {

    }
    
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

    public bool ComprobateRequisitesForValidTeam(List<string> team)
    {
        if (!IsThereASamurai(team)) return true;                 // no tiene samurai
        if (MoreThanOneSamurai(team)) return true;               // más de un samurai
        if (ExceedLimit8Units(team)) return true;                // > 8 unidades
        if (TeamHasRepeatedUnits(team)) return true;             // unidad repetida
        if (SamuraiExceedNumberHabilities(team)) return true;    // samurai con > 8 habs
        if (SamuraiHasRepeatedHabilities(team)) return true;     // habs repetidas
        return false;

    }

}