namespace Shin_Megami_Tensei;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Shin_Megami_Tensei_View;




public class TeamData
{
    public Unit?[] Zone { get; } = new Unit?[4];
    public Unit?[] Reserve { get; } = new Unit?[8];
    public int FullTurns { get; set; }
    public int BlinkingTurns { get; set; }
    public bool IsZoneOccupied { get; set; }
    public string[] OrderToPlayUnits { get; set; } = new string[4];
    public bool GaveUp { get; set; }
}