using System.Security.Cryptography;
using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei;
using Shin_Megami_Tensei.UI; 

public class FlowTurns
{
    private Tablero _tablero;   

    public int max_hit { get; set; }
    public int min_hit { get; set; }
    private View _view;

    private ShowConsole _showConsole;  // nuevo

    private PromptService _prompts;    
    public string[] OrderToPlayUnitsPlayer1 { get; set; } = new string[4];
    public string[] OrderToPlayUnitsPlayer2 { get; set; } = new string[4]; 
    
    public bool GiveupPlayer1 { get; set; } = false;
    public bool GiveupPlayer2 { get; set; } = false;
    
    private int FullTurnsPlayer1 = 0; 
    private int FullTurnsPlayer2 = 0;
    private int BlinkingTurnPlayer1 = 0;
    private int BlinkingTurnPlayer2 = 0;
    
    public FlowTurns(Tablero tablero, int maxHit, int minHit ,View view)
    {
        _tablero = tablero;   
        max_hit = maxHit;
        min_hit = minHit;   
        _view = view;   
        _prompts = new PromptService(_view); 
        _showConsole = new ShowConsole(_view); 
    }

    public bool GaveUp()
    {
        if  (GiveupPlayer1 ||  GiveupPlayer2)
        {
            if (GiveupPlayer1)
            { 
                _view.WriteLine(_tablero.ZonePlayer1[0].Name + " (J1) se rinde");
                _view.WriteLine("----------------------------------------");

                _view.WriteLine($"Ganador: {_tablero.ZonePlayer2[0].Name} (J2)");
               // _view.WriteLine("[EndOfFile]");
            }

            if (GiveupPlayer2)
            {
                _view.WriteLine(_tablero.ZonePlayer2[0].Name + " (J2) se rinde");
                _view.WriteLine("----------------------------------------");

                _view.WriteLine($"Ganador: {_tablero.ZonePlayer1[0].Name} (J1)");
               // _view.WriteLine("[EndOfFile]");
            }
            return true;
        }
        return false;
    }
    
    public List<string> PlayOrder(bool isteam1)
    {
        
        Unit? [] playerzone = isteam1 ? _tablero.ZonePlayer1 :_tablero.ZonePlayer2 ;
        int idteam  = isteam1 ? 1 :2 ;
        Unit?[] source = isteam1 ? _tablero.ZonePlayer1 : _tablero.ZonePlayer2;
        

        var orden = source
            .Where(u => u != null && u.Vacio == false && u.Alive)
            .OrderByDescending(u => u.Spd)
            .Select(u => u.Name)
            .ToList();

        string[] destino = isteam1 ? OrderToPlayUnitsPlayer1 : OrderToPlayUnitsPlayer2;

        for (int i = 0; i < destino.Length; i++)
        {
            if (i < orden.Count)
                destino[i] = orden[i];
            else
                destino[i] = null;
        }
        return orden;
    }

    public bool EndConditions()
    {
        if (GaveUp() == true)
        {
            return true;
        }
        
        if (SomeoneWon())
        {
            return true;
        }

        return false;
    }
    
    public int FindUnitIndex(Unit?[] units, string inputName)
    {
        for (int i = 0; i < units.Length; i++)
        {
            if (units[i] != null && units[i].Name == inputName)
            {
                return i; 
            }
        }
        return -1; 
    }

    public int FindUnitInZonePlayers(bool curretIsTeam1, string name)
    {
        if (curretIsTeam1)
        {
            int idxActualunit = FindUnitIndex(_tablero.ZonePlayer1, name);
            return idxActualunit;
        }

        if (curretIsTeam1 == false)
        {
            int idxActualunit = FindUnitIndex(_tablero.ZonePlayer2, name);
            return idxActualunit; 
        }
        
        Console.WriteLine("AL PARECER NO SE ENCONTRO LA UNIDAD");
        return -1;
    }


    public void ShowTurns(bool currentIsTeam1)
    {
        if (currentIsTeam1)
        {
            _view.WriteLine("Full Turns: " + FullTurnsPlayer1);
            _view.WriteLine("Blinking Turns: " + BlinkingTurnPlayer1);
        }
        else
        {
            _view.WriteLine("Full Turns: " + FullTurnsPlayer2);
            _view.WriteLine("Blinking Turns: " + BlinkingTurnPlayer2);
        }
    }

    public bool AreTurnsOver(bool currentIsTeam1)
    {
        return currentIsTeam1 
            ? (FullTurnsPlayer1 <= 0 && BlinkingTurnPlayer1 <= 0)
            : (FullTurnsPlayer2 <= 0 && BlinkingTurnPlayer2 <= 0);
    }

    public bool AllTurnsOver()
    {
        return (FullTurnsPlayer1 <= 0 && BlinkingTurnPlayer1 <= 0)
               && (FullTurnsPlayer2 <= 0 && BlinkingTurnPlayer2 <= 0);
    }

    public void ShowAffinity(AffinityRank rank, List<string> names)
    {
        
        if (rank == AffinityRank.Resist)
        {
            _view.WriteLine($"{names[0]} es resistente el ataque de {names[1]}");
            return;
        }

        if (rank == AffinityRank.Null)
        {
            _view.WriteLine($"{names[0]} bloquea el ataque de {names[1]}");
            return;
        }

        if (rank == AffinityRank.Weak)
        {
            _view.WriteLine($"{names[0]} es débil contra el ataque de {names[1]}");
            return;
        }

        if (rank == AffinityRank.Drain)
        {
            return;
        }
        
    }

    public void ApplyRankToCounters(ref int fullturns, ref int blinkingturns ,AffinityRank rank)
    {
        
        if (rank == AffinityRank.Repel || rank == AffinityRank.Drain)
        {
            _view.WriteLine($"Se han consumido {fullturns} Full Turn(s) y {blinkingturns} Blinking Turn(s)");

            blinkingturns = 0;
            fullturns = 0;
            _view.WriteLine("Se han obtenido 0 Blinking Turn(s)");
            return;
        }

        if (rank == AffinityRank.Null)
        {
            if (blinkingturns >= 2)
            {
                blinkingturns -= 2;
                _view.WriteLine("Se han consumido 0 Full Turn(s) y 2 Blinking Turn(s)");
                _view.WriteLine("Se han obtenido 0 Blinking Turn(s)");

            }
            else if(blinkingturns == 1 && fullturns >=1)
            {
                blinkingturns -= 1;
                fullturns -= 1;
                _view.WriteLine($"Se han consumido 1 Full Turn(s) y 1 Blinking Turn(s)");
                _view.WriteLine("Se han obtenido 0 Blinking Turn(s)");

            }
            else if(blinkingturns == 0 && fullturns ==1)
            {
                blinkingturns -= 1;
                fullturns -= 1;
                _view.WriteLine($"Se han consumido 1 Full Turn(s) y 0 Blinking Turn(s)");
                _view.WriteLine("Se han obtenido 0 Blinking Turn(s)");
            }
           
            else
            {
                int falta = 2 - blinkingturns;
                blinkingturns = 0;
                fullturns = Math.Max(0, fullturns - falta);
                _view.WriteLine($"Se han consumido {falta} Full Turn(s) y {blinkingturns} Blinking Turn(s)");
                _view.WriteLine("Se han obtenido 0 Blinking Turn(s)");
            }
            return;
        }
        
        if (rank == AffinityRank.Weak)
        {
            if (fullturns > 0)
            {
                fullturns -= 1;
                blinkingturns += 1;
                _view.WriteLine("Se han consumido 1 Full Turn(s) y 0 Blinking Turn(s)");
                _view.WriteLine("Se han obtenido 1 Blinking Turn(s)");
                
            }
            else if (blinkingturns > 0)
            {
                blinkingturns -= 1;
                _view.WriteLine("Se han consumido 0 Full Turn(s) y 1 Blinking Turn(s)");
                _view.WriteLine("Se han obtenido 0 Blinking Turn(s)");
            }
            return;
        }
        
        if (blinkingturns > 0)
        {
            blinkingturns -= 1;
            _view.WriteLine("Se han consumido 0 Full Turn(s) y 1 Blinking Turn(s)");
        }
        else if (fullturns > 0)
        {
            fullturns -= 1;
            _view.WriteLine("Se han consumido 1 Full Turn(s) y 0 Blinking Turn(s)");

        }
        _view.WriteLine("Se han obtenido 0 Blinking Turn(s)");

    }
    public void UpdateTurnsCount(bool currentIsTeam1 , Unit victima, string typeskill)
    {
        var rank = AffinityRank.Normal;

        if (typeskill == "Phys")
        { 
            victima.Affinities.TryGetValue(Element.Phys, out var r);
            rank = r;
        }
        else if (typeskill == "Gun")
        {
            victima.Affinities.TryGetValue(Element.Gun, out var r);
            rank = r;
        }
        else if (typeskill == "Fire")
        {
            victima.Affinities.TryGetValue(Element.Fire, out var r);
            rank = r; 
        }
        else if (typeskill == "Ice")
        {
            victima.Affinities.TryGetValue(Element.Ice, out var r);
            rank = r;
        }
        else if (typeskill == "Elec")
        {
            victima.Affinities.TryGetValue(Element.Elec, out var r);
            rank = r;
        }
        else{  victima.Affinities.TryGetValue(Element.Force, out var r);
            rank = r; }
        
        if (currentIsTeam1)
        {
            ApplyRankToCounters(ref FullTurnsPlayer1, ref BlinkingTurnPlayer1 ,rank);
        }
        else
        {
            ApplyRankToCounters(ref FullTurnsPlayer2, ref BlinkingTurnPlayer2, rank);
        }
    }
    
    
    public List<string> UpdateOrderOnSummon(List<string> currentOrder, string? replacedName, string summonedName)
    {
        if (currentOrder == null)
            currentOrder = new List<string>();

        // Evitar duplicados del que entra
        currentOrder.RemoveAll(n => n == summonedName);

        if (!string.IsNullOrEmpty(replacedName))
        {
            int idx = currentOrder.IndexOf(replacedName);
            if (idx >= 0)
            {
                currentOrder[idx] = summonedName;   
                return currentOrder;
            }
        }
        
        currentOrder.Add(summonedName);
        return currentOrder;
    }

    public bool UseHabilitie(bool currentIsTeam1, int idAtacante)
    {
        var atacker = currentIsTeam1 ? _tablero.ZonePlayer1[idAtacante] : _tablero.ZonePlayer2[idAtacante];
        var zone = currentIsTeam1 ? _tablero.ZonePlayer1 : _tablero.ZonePlayer2;
        var zone2 = currentIsTeam1 ? _tablero.ZonePlayer2 : _tablero.ZonePlayer1;
        
        int skillIndex = _prompts.ShowHabilities(atacker);
        if (skillIndex < 0) return false; 
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Seleccione un objetivo para {atacker.Name}");

        int cancelNum = ShowPossibleVictims(currentIsTeam1); 
        
        var idvictim = _view.ReadLine();
        if (!int.TryParse(idvictim, out int sel) || sel == cancelNum) return false; 
        int selected = int.Parse(idvictim);
        var candidates = GetAliveVictimIndices(currentIsTeam1);
        int idxVictim = candidates[selected - 1];

        var victim = currentIsTeam1 ? _tablero.ZonePlayer2[idxVictim] : _tablero.ZonePlayer1[idxVictim];
        _view.WriteLine("----------------------------------------");
        var label = LabelAtack(atacker, skillIndex);
        _view.WriteLine($"{label} a {victim.Name}");
        
        string skillType = "";
        List<string> names = new List<string>();
        names.Add(victim.Name);
        names.Add(atacker.Name);
        
        if (atacker is Monster mon)
        {
            skillType = mon.Skills[skillIndex].TypeSkill;
            var retorno = AfinnityHabilities(victim, skillType);
            ShowAffinity(retorno,names);
            mon.Mp -= mon.Skills[skillIndex].Cost;

            var damage = CalculateDamageHabilitie(mon, skillIndex+1);
            var affinityMultiplier = CalculateDamageMultiplierFromAffinity(currentIsTeam1, int.Parse(idvictim)-1, victim, skillType);
            damage = Math.Floor(damage * affinityMultiplier);
            if (retorno == AffinityRank.Repel)
            {
                zone[idAtacante].TakeDamage((int) damage); 
                //= Math.Max(0, zone[idAtacante].Hp - (int)damage);
                //PREGUNTAR SI ES LEGAL SOLO MOSTRAR ATRIBUTO SIN CAMBIARLO 

                //_view.WriteLine(zone2[idxVictim].Name +" devuelve "+damage+" daño a "+zone[idAtacante].Name);
                //_view.WriteLine( zone[idAtacante].Name+" termina con HP:"+ zone[idAtacante].Hp+"/"+  zone[idAtacante].HpMax);
                //_view.WriteLine("----------------------------------------");
                //CheckAliveStatus(currentIsTeam1,idAtacante);
                _showConsole.ShowAtackIsRepeled(victim, atacker, (int) damage);
            }
            else if (retorno == AffinityRank.Null)
            {
                //_view.WriteLine(  zone2[idxVictim].Name+" termina con HP:"+  zone2[idxVictim].Hp+"/"+   zone2[idxVictim].HpMax);
                //_view.WriteLine("----------------------------------------");
                _showConsole.ShowAtackIsNull(zone2[idxVictim]);
            }
            else if (retorno == AffinityRank.Drain)
            {
                //zone2[idxVictim].Hp += Convert.ToInt32(damage); 
                zone2[idxVictim].Heal((int) damage);
                
                //zone2[idxVictim].Hp = Math.Min(zone2[idxVictim].Hp, zone2[idxVictim].HpMax);

                //_view.WriteLine(  zone2[idxVictim].Name+" absorbe "+damage+" daño");
                //_view.WriteLine(  zone2[idxVictim].Name+" termina con HP:"+  zone2[idxVictim].Hp+"/"+   zone2[idxVictim].HpMax);
                //_view.WriteLine("----------------------------------------");
                _showConsole.ShowAtackIsDrain(victim, atacker, (int) damage);
            }
            else
            {
                //victim.Hp = Math.Max(0, victim.Hp - (int)damage);
                victim.TakeDamage((int) damage);

               // _view.WriteLine(victim.Name + " recibe " + damage + " de daño");
                //_view.WriteLine(victim.Name + " termina con HP:" + victim.Hp+"/"+ victim.HpMax);
                //_view.WriteLine("----------------------------------------");
                _showConsole.SomeoneIsAtacked(atacker, victim, (int) damage);
            }
            UpdateTurnsCount(currentIsTeam1,victim ,skillType );
            //CheckAliveStatus(currentIsTeam1,idxVictim);
            return true;

        }
        else if (atacker is Samurai sam)
        {
            skillType = sam.Skills[skillIndex].TypeSkill;
            var retorno = AfinnityHabilities(victim, skillType);
            ShowAffinity(retorno,names);
            sam.Mp -= sam.Skills[skillIndex].Cost;
            var damage = CalculateDamageHabilitie(sam, skillIndex+1);
            var affinityMultiplier = CalculateDamageMultiplierFromAffinity(currentIsTeam1, idxVictim, victim, skillType);
            damage = Math.Floor(damage * affinityMultiplier);
            
            if (retorno == AffinityRank.Repel)
            {
                //zone[idAtacante].Hp = Math.Max(0, zone[idAtacante].Hp - (int)damage);
                zone[idAtacante].TakeDamage((int) damage);

                //_view.WriteLine( zone2[idxVictim].Name+" devuelve "+damage+" daño a "+ zone[idAtacante].Name);
                //_view.WriteLine(  zone[idAtacante].Name+" termina con HP:"+zone[idAtacante].Hp+"/"+ zone[idAtacante].HpMax);

                //_view.WriteLine("----------------------------------------");
                //CheckAliveStatus(currentIsTeam1,idAtacante);
                _showConsole.ShowAtackIsRepeled(zone2[idxVictim], zone[idAtacante], (int) damage);

                //CACHAR ACA QUE CREO QUE HAY UN ERROR donde sale idatacante :0
            }

            else if (retorno == AffinityRank.Null)
            {
               // _view.WriteLine(  zone2[int.Parse(idvictim)-1].Name+" termina con HP:"+  zone2[int.Parse(idvictim)-1].Hp+"/"+   zone2[int.Parse(idvictim)-1].HpMax);
                //_view.WriteLine("----------------------------------------");
                _showConsole.ShowAtackIsNull(zone2[int.Parse(idvictim)-1] );
            }
            else if (retorno == AffinityRank.Drain)
            {

                //zone2[idxVictim].Hp += Convert.ToInt32(damage); 
                //zone2[idxVictim].Hp = Math.Min(zone2[idxVictim].Hp, zone2[idxVictim].HpMax);

                zone2[idxVictim].Heal((int) damage);

                _showConsole.ShowAtackIsDrain(zone2[idxVictim], sam, (int) damage);

                //_view.WriteLine(  zone2[idxVictim].Name+" absorbe "+damage+" daño");
                //_view.WriteLine(  zone2[idxVictim].Name+" termina con HP:"+  zone2[idxVictim].Hp+"/"+   zone2[idxVictim].HpMax);
                //_view.WriteLine("----------------------------------------");
            }
            
            else
            {
                //zone2[idxVictim].Hp = Math.Max(0, zone2[idxVictim].Hp - (int)damage);
                zone2[idxVictim].TakeDamage((int) damage);
                _showConsole.SomeoneIsAtacked(zone[idAtacante], zone2[idxVictim], (int)damage);
                //_view.WriteLine(zone2[idxVictim].Name+" recibe "+damage+" de daño");
                //_view.WriteLine(zone2[idxVictim].Name+" termina con HP:"+zone2[idxVictim].Hp+"/"+ zone2[idxVictim].HpMax);
                //_view.WriteLine("----------------------------------------");
            }
            
            UpdateTurnsCount(currentIsTeam1, victim, skillType );
           //CheckAliveStatus(currentIsTeam1,idxVictim);
            return true;
        }

        return false; 

    }
    
    public AffinityRank AfinnityHabilities(Unit victim, string skillType)
    {
        var rank2 = victim.GetAffinity(Element.Phys);
        if (skillType == "Phys")
        {
            var rank = victim.GetAffinity(Element.Phys);
            return rank;

        }
        else if (skillType == "Gun")
        {
            var rank = victim.GetAffinity(Element.Gun);
            return rank;
        }
        else if (skillType == "Fire")
        {
            var rank = victim.GetAffinity(Element.Fire);
            return rank;
        }
        else if (skillType == "Ice")
        {
            var rank = victim.GetAffinity(Element.Ice);
            return rank;
        }
        else if (skillType == "Elec")
        {
            var rank = victim.GetAffinity(Element.Elec);
            return rank;
        }
        else if (skillType == "Force")
        {
            var rank = victim.GetAffinity(Element.Force);
            return rank; 
        }
        
        return rank2;
    }
    public string LabelAtack(Unit atacker, int habilitie)
    {
        
        string typeSkill = "";

        if (atacker is Monster mon)
        {
            typeSkill = mon.Skills[habilitie].TypeSkill;
        }
        else if (atacker is Samurai sam)
        {
            typeSkill = sam.Skills[habilitie].TypeSkill;
        }
        if (typeSkill == "Phys")
        {
            return(atacker.Name + " ataca");
        }

        if (typeSkill == "Gun")
        {
            return (atacker.Name + " dispara");
        }

        if (typeSkill == "Fire")
        {
            return (atacker.Name + " lanza fuego");
        }

        if (typeSkill == "Ice")
        {
            return (atacker.Name + " lanza hielo");
        }

        if (typeSkill == "Elec")
        {
            return (atacker.Name + " lanza electricidad");
        }

        if (typeSkill == "Force")
        {
            return (atacker.Name + " lanza viento");
        }
        return atacker.Name + " usa otra habilidad";

    }
    public double CalculateDamageHabilitie( Unit atacante, int idSkill)
    {
        
        string skill = "";
        int str = 0;
        int skl = 0;
        int mag = 0;
        int power = 0;

        if (atacante is Monster mon)
        {
            skill = mon.Skills[idSkill - 1].TypeSkill;
            str = mon.Str;
            skl = mon.Skl;
            mag = mon.Mag;
            power = mon.Skills[idSkill - 1].Power;
        }
        else if (atacante is Samurai sam)
        {
            skill = sam.Skills[idSkill - 1].TypeSkill;
            str = sam.Str;
            skl = sam.Skl;
            mag = sam.Mag;
            power = sam.Skills[idSkill - 1].Power;

        }
        
        double damage;
        if (skill == "Phys")
        {
            damage = Math.Sqrt(str* power) ;
            return damage;
        }
        else if (skill == "Gun")
        {
            damage = Math.Sqrt(skl *power);
            return damage;
        }
        else
        {
            damage = Math.Sqrt(mag * power);
            return damage;
        } 
        return damage;
    }
    public bool ExecuteTeamTurn(bool currentIsTeam1)
{
    var name = currentIsTeam1 ? _tablero.ZonePlayer1[0].Name : _tablero.ZonePlayer2[0].Name;
    var zoneplayer1 = currentIsTeam1 ? _tablero.ZonePlayer1 : _tablero.ZonePlayer2;
    var zoneplayer2 = currentIsTeam1 ? _tablero.ZonePlayer2 : _tablero.ZonePlayer1;

    var label  = currentIsTeam1 ? "J1" : "J2";
    var fixedteam1 = _tablero.ZonePlayer1[0].Name;
    var fixedteam2 = _tablero.ZonePlayer2[0].Name;

    // Orden inicial
    var ordertoshow = PlayOrder(currentIsTeam1).ToList();
    bool first_label = true;

    while (!AreTurnsOver(currentIsTeam1))
    {
        if (first_label)
        {
           // _view.WriteLine("----------------------------------------");
            //_view.WriteLine("Ronda de " + name + " (" + label + ")");
            _showConsole.ShowRoundStart(name, label);
            first_label = false;
        }
        
        var unitName = ordertoshow[0];
        int idxActualunit = FindUnitInZonePlayers(currentIsTeam1, unitName);
        var nameplayer1 = zoneplayer1[idxActualunit].Name;

        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Equipo de {fixedteam1} (J1)");
        _tablero.ShowZonePlayer(_tablero.ZonePlayer1);
        _view.WriteLine($"Equipo de {fixedteam2} (J2)");
        _tablero.ShowZonePlayer(_tablero.ZonePlayer2);

        _view.WriteLine("----------------------------------------");
        ShowTurns(currentIsTeam1);
        _view.WriteLine("----------------------------------------");
        _view.WriteLine("Orden:");
        for (int i = 0; i < ordertoshow.Count; i++)
            _view.WriteLine($"{i + 1}-{ordertoshow[i]}");

        bool consumedTurn = false;
        while (!consumedTurn)
        {
            //_view.WriteLine("----------------------------------------");
            //_view.WriteLine("Seleccione una acción para " + nameplayer1);
            _showConsole.ShowSelectAction(nameplayer1);

            string seleccion = zoneplayer1[idxActualunit] is Monster
                ? _prompts.OptionsToPlayMonster(unitName)
                : _prompts.OptionsToPlay(unitName);

            if (seleccion == "1")
            {
                _view.WriteLine($"Seleccione un objetivo para {nameplayer1}");
                var idvictim = Atack(currentIsTeam1, idxActualunit);
                if (idvictim != "-" && idvictim != "cancel")
                {
                    UpdateTurnsCount(currentIsTeam1, zoneplayer2[int.Parse(idvictim)], "Phys");
                    consumedTurn = true;
                }
            }
            else if (seleccion == "2" && zoneplayer1[idxActualunit] is Monster)
            {
                var HabilityUsed = UseHabilitie(currentIsTeam1, idxActualunit);
                if (HabilityUsed)
                    consumedTurn = true;

            }

            else if (seleccion == "2" && zoneplayer1[idxActualunit] is Samurai)
            {
                _view.WriteLine($"Seleccione un objetivo para {nameplayer1}");
                if (Shoot(currentIsTeam1, idxActualunit))
                    consumedTurn = true;
            }
            else if (seleccion == "3" && zoneplayer1[idxActualunit] is Samurai)
            {
                var used = UseHabilitie(currentIsTeam1, idxActualunit);
                if (used) consumedTurn = true;
            }
            else if (seleccion == "3" && zoneplayer1[idxActualunit] is Monster)
            {

                var cancel = _tablero.ShowUnitsToInvoke(currentIsTeam1);
                var monster = _view.ReadLine();
                //invocar de monstruo
                if (int.Parse(monster) != cancel)
                {
                    int idxReserva = int.Parse(monster) - 1;
                    _view.WriteLine("----------------------------------------");

                    if (ExecuteReserveReplaceInvoker(currentIsTeam1, idxReserva, idxActualunit, ordertoshow))
                    {
                        if (currentIsTeam1)
                            TurnConsumptionWhenPass(ref FullTurnsPlayer1, ref BlinkingTurnPlayer1);
                        else
                            TurnConsumptionWhenPass(ref FullTurnsPlayer2, ref BlinkingTurnPlayer2);

                        consumedTurn = true;
                    }
                }

            }
            else if (seleccion == "4" && zoneplayer1[idxActualunit] is Monster) // pasa turno
            {
                if (currentIsTeam1)
                    TurnConsumptionWhenPass(ref FullTurnsPlayer1, ref BlinkingTurnPlayer1);
                else
                    TurnConsumptionWhenPass(ref FullTurnsPlayer2, ref BlinkingTurnPlayer2);

                consumedTurn = true;
            }
            else if (seleccion == "4" && zoneplayer1[idxActualunit] is Samurai)
            {
                var cancel = _tablero.ShowUnitsToInvoke(currentIsTeam1);
                var monster = _view.ReadLine();
                if (int.Parse(monster) != cancel)
                {
                    _view.WriteLine("----------------------------------------");

                    ShowPlacementsInvoke(currentIsTeam1);
                    var posicion = _view.ReadLine();
                    _view.WriteLine("----------------------------------------");
                    ExecuteReserveToZoneSwap(currentIsTeam1, int.Parse(monster) - 1, int.Parse(posicion), ordertoshow);

                    if (currentIsTeam1)
                        TurnConsumptionWhenPass(ref FullTurnsPlayer1, ref BlinkingTurnPlayer1);
                    else
                        TurnConsumptionWhenPass(ref FullTurnsPlayer2, ref BlinkingTurnPlayer2);
                    consumedTurn = true;
                }
            }
            else if (seleccion == "5" && zoneplayer1[idxActualunit] is Samurai) //pasa turno
            {
                if (currentIsTeam1)
                    TurnConsumptionWhenPass(ref FullTurnsPlayer1, ref BlinkingTurnPlayer1);
                else
                    TurnConsumptionWhenPass(ref FullTurnsPlayer2, ref BlinkingTurnPlayer2);

                consumedTurn = true;
            }
            else if (seleccion == "6")
            {
                if (currentIsTeam1) GiveupPlayer1 = true;
                else GiveupPlayer2 = true;
                return true;
            }

            if (PlayOrder(!currentIsTeam1).Count == 0) return true;
        }

        ordertoshow = ActualizarListaOrden(ordertoshow);
    }

    return false; 
}
    
    
    
    public bool ExecuteReserveReplaceInvoker(bool currentTeam, int idxReserva, int idxInvokerZone, List<string> orden)
    {
        var zona    = currentTeam ? _tablero.ZonePlayer1    : _tablero.ZonePlayer2;
        var reserva = currentTeam ? _tablero.ReservePlayer1 : _tablero.ReservePlayer2;

        if (zona == null || reserva == null)
         { _view.WriteLine("Zona o reserva no inicializada."); return false; }
        if (idxInvokerZone < 0 || idxInvokerZone >= zona.Length) 
        { _view.WriteLine("Índice de zona del invocador inválido."); return false; }
        if (idxReserva < 0 || idxReserva >= reserva.Length) 
        { _view.WriteLine("Índice de reserva inválido."); return false; }

        var invoker = zona[idxInvokerZone];
        if (invoker == null || invoker.Vacio) { _view.WriteLine("No hay invocador en esa posición."); return false; }

        var incoming = reserva[idxReserva];
        if (incoming is not Monster m || m.Vacio || !m.Alive)
        {
            _view.WriteLine("La selección de reserva no es un monstruo invocable.");
            return false;
        }
        
        ReserveRemoveAt(reserva, idxReserva);
        
        zona[idxInvokerZone] = incoming;        
        incoming.Vacio = false;

        ReserveInsertFront(reserva, invoker);
        
        _view?.WriteLine($"{incoming.Name} ha sido invocado");
        _view?.WriteLine("----------------------------------------");

        UpdateOrderReplaceInvoker(orden, invoker.Name, incoming.Name);

        return true;
    }
    public List<string> UpdateOrderReplaceInvoker(List<string> orden, string invokerName, string summonedName)
    {
        if (orden == null) return new List<string>();
        orden.RemoveAll(n => n == summonedName);     
        int idx = orden.IndexOf(invokerName);
        if (idx >= 0) orden[idx] = summonedName;
        else orden.Add(summonedName);                
        return orden;
    }

    public bool ExecuteReserveToZoneSwap(bool currentTeam, int idxReserva, int idxZona, List<string> orden )
    {
        var zona    = currentTeam ? _tablero.ZonePlayer1     : _tablero.ZonePlayer2;
        var reserva = currentTeam ? _tablero.ReservePlayer1  : _tablero.ReservePlayer2;
        
        if (zona == null || reserva == null) { _view.WriteLine("Zona o reserva no inicializada."); return false; }
        if (idxReserva < 0 || idxReserva >= reserva.Length) { _view.WriteLine("Índice de reserva inválido."); return false; }
        if (idxZona < 1 || idxZona >= zona.Length)          { _view.WriteLine("Solo puedes colocar en puestos 2..4."); return false; }
        if (zona[idxZona] is Samurai)                        { _view.WriteLine("No se puede reemplazar al Samurai."); return false; }

        var incoming = reserva[idxReserva];
        if (incoming is not Monster m || m.Vacio || !m.Alive)
        {
            _view.WriteLine("La selección de reserva no es un monstruo invocable.");
            return false;
        }
        
        ReserveRemoveAt(reserva, idxReserva);

        
       var outgoing = zona[idxZona];        
        zona[idxZona] = incoming;            
        incoming.Vacio = false;
        
        if (outgoing != null)
        {
            ReserveInsertFront(reserva, outgoing);
            outgoing.Vacio = false;
        }

        
        _view?.WriteLine($"{incoming.Name} ha sido invocado");
        _view.WriteLine("----------------------------------------");

        UpdateOrderOnSummon(orden ,outgoing.Name, incoming.Name );

        return true;
    }
    
    public void ShowPlacementsInvoke(bool currentIsTeam1)
    {
        var reserva = currentIsTeam1 ? _tablero.ReservePlayer1 : _tablero.ReservePlayer2;
        var zona    = currentIsTeam1 ? _tablero.ZonePlayer1     : _tablero.ZonePlayer2;
        
        var zoneChoices = new List<int>(); 
        int shownZone = 0;
        _view.WriteLine("Seleccione una posición para invocar");
        for (int i = 1; i < zona.Length; i++) 
        {
            var u = zona[i];
            shownZone++;
            zoneChoices.Add(i);

            if (u == null || u.Vacio)
                _view.WriteLine($"{shownZone}-Vacío (Puesto {i + 1})");
            else
                _view.WriteLine($"{shownZone}-{u.Name} HP:{Math.Max(0,u.Hp)}/{u.HpMax} MP:{u.Mp}/{u.MpMax} (Puesto {i + 1})");
        }
        _view.WriteLine($"{shownZone + 1}-Cancelar");
        
        
    }
    
    
    private static void ReserveRemoveAt(Unit?[] reserva, int index)
    {
        for (int i = index; i < reserva.Length - 1; i++)
            reserva[i] = reserva[i + 1];
        reserva[^1] = null;
    }

    private static void ReserveInsertFront(Unit?[] reserva, Unit unit)
    {
        int count = 0;
        for (int i = 0; i < reserva.Length; i++)
        {
            if (reserva[i] != null) count++; else break; 
        }
        for (int i = Math.Min(count, reserva.Length - 1); i >= 1; i--)
            reserva[i] = reserva[i - 1];

        unit.Vacio = false;
        reserva[0] = unit;
    }

    public void TurnConsumptionWhenPass(ref int FullTurnsPlayer, ref int BlinkingTurnPlayer)
    {
        if (BlinkingTurnPlayer > 0)
        {  _view.WriteLine("Se han consumido 0 Full Turn(s) y 1 Blinking Turn(s)");
            _view.WriteLine("Se han obtenido 0 Blinking Turn(s)");

            BlinkingTurnPlayer -= 1;
        }
        else if (FullTurnsPlayer > 0)
        {
            FullTurnsPlayer -= 1;
            BlinkingTurnPlayer += 1;
            _view.WriteLine("Se han consumido 1 Full Turn(s) y 0 Blinking Turn(s)");

            _view.WriteLine("Se han obtenido 1 Blinking Turn(s)");
        }
        
    }
    
    public List<string> ActualizarListaOrden(List<string> listaOrdenoriginal)
    {
        if (listaOrdenoriginal == null || listaOrdenoriginal.Count <= 1)
            return listaOrdenoriginal;
        
        var resultado = new List<string>(listaOrdenoriginal.Count);
        for (int i = 1; i < listaOrdenoriginal.Count; i++)
            resultado.Add(listaOrdenoriginal[i]);

        resultado.Add(listaOrdenoriginal[0]);
        return resultado;
    }
    
    public int  ShowPossibleVictims(bool currentIsTeam1)
    {
        var zone = currentIsTeam1 ? _tablero.ZonePlayer2 : _tablero.ZonePlayer1; 
        
        if (zone == null)
        {
            Console.WriteLine("La zona del oponente no está inicializada.");
            return 0;
        }

        int i = 1;
        foreach (var u in zone)
        {
            if (u == null || u.Vacio || !u.Alive) continue;
            _view.WriteLine($"{i}-{u.Name} HP:{u.Hp}/{u.HpMax} MP:{u.Mp}/{u.MpMax}");
            i++;                         
               
        }
        _view.WriteLine($"{i}-Cancelar");
        return i;

    }
    
    private List<int> GetAliveVictimIndices(bool currentIsTeam1)
    {
        var defZone = currentIsTeam1 ? _tablero.ZonePlayer2 : _tablero.ZonePlayer1;
        var candidates = new List<int>();

        for (int i = 0; i < defZone.Length; i++)
        {
            var u = defZone[i];
            if (u == null || u.Vacio || !u.Alive) continue; 
            candidates.Add(i); 
        }

        return candidates;
    }


    public double CalculateDamageAtak(bool currentIsTeam1, int idAtacante)
    {
        var zone = currentIsTeam1 ? _tablero.ZonePlayer1 : _tablero.ZonePlayer2;
        double damage =  zone[idAtacante].Str *54* 0.0114; 
        return damage;
    }
    
    public double CalculateDamageShoot(bool currentIsTeam1, int idAtacante)
    {
        var zone = currentIsTeam1 ? _tablero.ZonePlayer1 : _tablero.ZonePlayer2;

        double damage =  zone[idAtacante].Skl *80* 0.0114; 
        damage = Math.Floor(damage);
        return damage;
    }

    public AffinityRank rankFromElement(string typeSkill,Unit victim)
    {
        if (typeSkill == "Phys")
        {
            var rank1 = victim.GetAffinity(Element.Phys);
            return rank1; 

        }
        else if (typeSkill == "Gun")
        {
            var rank2 = victim.GetAffinity((Element.Gun));
            return rank2;
        }
        else if (typeSkill == "Fire")
        {
            var rank3 = victim.GetAffinity((Element.Fire));
            return rank3;
        }
        else if (typeSkill == "Ice")
        {
            var rank4 = victim.GetAffinity((Element.Ice));
            return rank4;
        }
        else if (typeSkill == "Elec")
        {
            var rank5 = victim.GetAffinity((Element.Elec));
            return rank5;

        }
        else
        {
            var rank6 = victim.GetAffinity((Element.Force));
            return rank6;

        }

    }
    public double CalculateDamageMultiplierFromAffinity(bool currentIsTeam1, int idVictima, Unit victim, string typeskill)
    {
        var zone = currentIsTeam1 ? _tablero.ZonePlayer2 :_tablero.ZonePlayer1;

        var rank = rankFromElement(typeskill, victim);
        
        if (rank == AffinityRank.Repel)
        {
            return 1;
        }
        if (rank == AffinityRank.Resist)
        {
            return 0.5 ;
        }

        
        if (rank == AffinityRank.Null)
        {
            return 0;
        }

        // Weak:
        if (rank == AffinityRank.Weak)
        { 
            return 1.5;
        }

        if (rank == AffinityRank.Drain)
        {
            //listo
            return 1;
        }
        return 1; 
    }

    public string Atack(bool currentIsTeam1, int idAtacante)
    {
        var atacker = currentIsTeam1 ? _tablero.ZonePlayer1[idAtacante] : _tablero.ZonePlayer2[idAtacante];

        var selection = ShowPossibleVictims(currentIsTeam1);
        double damage = CalculateDamageAtak(currentIsTeam1, idAtacante);

        string idvictim = _view.ReadLine();
        int selected = int.Parse(idvictim);

        var candidates = GetAliveVictimIndices(currentIsTeam1);
        if (selected == candidates.Count + 1)
        {
            return "cancel";
        }

        int idxVictim = candidates[selected - 1];
        var victim = currentIsTeam1 ? _tablero.ZonePlayer2[idxVictim] : _tablero.ZonePlayer1[idxVictim];

        var affinityMultiplier = CalculateDamageMultiplierFromAffinity(currentIsTeam1, idxVictim, victim, "Phys");
        damage = Math.Floor(damage * affinityMultiplier);

        if (currentIsTeam1)
        {
            _view.WriteLine("----------------------------------------");
            List<string> names = new List<string> { _tablero.ZonePlayer2[idxVictim].Name, atacker.Name };

            _view.WriteLine(atacker.Name + " ataca a " + _tablero.ZonePlayer2[idxVictim].Name);
            var rank = victim.GetAffinity(Element.Phys);
            ShowAffinity(rank, names);
            if (victim.Affinities[Element.Phys] == AffinityRank.Repel)
            {
                _view.WriteLine($"{_tablero.ZonePlayer2[idxVictim].Name} devuelve el daño {damage} a {atacker.Name}");
                atacker.TakeDamage((int) damage);
                //atacker.Hp = Math.Max(0, atacker.Hp - (int)damage);
                _view.WriteLine(atacker.Name + " termina con HP:" + atacker.Hp + "/" + atacker.HpMax);
                

            }

            else if (victim.Affinities[Element.Phys] == AffinityRank.Null)
            {
                //_view.WriteLine(_tablero.ZonePlayer2[idxVictim].Name + " termina con HP:" +
                  //              _tablero.ZonePlayer2[idxVictim].Hp + "/" + _tablero.ZonePlayer2[idxVictim].HpMax);
                //_view.WriteLine("----------------------------------------");
                _showConsole.ShowAtackIsNull(_tablero.ZonePlayer2[idxVictim]);

            }
            else if (victim.Affinities[Element.Phys] == AffinityRank.Resist)
            {
                //_view.WriteLine(victim.Name+" es resistente el ataque de "+atacker.Name);
                _view.WriteLine(victim.Name + " recibe " + damage + " de daño");
                _view.WriteLine(_tablero.ZonePlayer2[idxVictim].Name + " termina con HP:" +
                                _tablero.ZonePlayer2[idxVictim].Hp + "/" + _tablero.ZonePlayer2[idxVictim].HpMax);

            }
            else
            {
                //_tablero.ZonePlayer2[idxVictim].Hp = Math.Max(0, _tablero.ZonePlayer2[idxVictim].Hp - (int)damage);
                _tablero.ZonePlayer2[idxVictim].TakeDamage((int) damage);
                //VER SI PUEDO CREAR ALGO QUE SOLO ME MUESTRE LOS STATS 
                _showConsole.SomeoneIsAtacked(atacker,_tablero.ZonePlayer2[idxVictim],(int) damage );
                //_view.WriteLine(_tablero.ZonePlayer2[idxVictim].Name + " recibe " + damage + " de daño");
                //_view.WriteLine(_tablero.ZonePlayer2[idxVictim].Name + " termina con HP:" +
                  //              _tablero.ZonePlayer2[idxVictim].Hp + "/" + _tablero.ZonePlayer2[idxVictim].HpMax);
                //_view.WriteLine("----------------------------------------");

            }

            //CheckAliveStatus(currentIsTeam1, idxVictim);
            return idxVictim.ToString();

        }
        else if (!currentIsTeam1)
        {
            _view.WriteLine("----------------------------------------");


            //_tablero.ZonePlayer1[idxVictim].Hp = Math.Max(0, _tablero.ZonePlayer1[idxVictim].Hp - (int)damage);
            _tablero.ZonePlayer1[idxVictim].TakeDamage((int) damage);
            //CheckAliveStatus(currentIsTeam1, idxVictim);
            _view.WriteLine(atacker.Name + " ataca a " + _tablero.ZonePlayer1[idxVictim].Name);

            List<string> names = new List<string> { _tablero.ZonePlayer1[idxVictim].Name, atacker.Name };

            if (victim.GetAffinity(Element.Phys) == AffinityRank.Null)
            {
                 
                //_view.WriteLine($"{victim.Name} bloquea el ataque de {atacker.Name}");
                //_view.WriteLine(_tablero.ZonePlayer1[idxVictim].Name + " termina con HP:" +
                            //    _tablero.ZonePlayer1[idxVictim].Hp + "/" + _tablero.ZonePlayer1[idxVictim].HpMax);
                //_view.WriteLine("----------------------------------------");
                // UpdateTurnsCount(currentIsTeam1, victim, "Phys");
                return idxVictim.ToString();


            }
            else if (victim.GetAffinity(Element.Phys) == AffinityRank.Resist)
            {
                _view.WriteLine(victim.Name + " es resistente el ataque de " + atacker.Name);
                _view.WriteLine(victim.Name + " recibe " + damage + " de daño");
                _view.WriteLine(victim.Name + " termina con HP:" + victim.Hp + "/" + victim.HpMax);
                _view.WriteLine("----------------------------------------");
                //UpdateTurnsCount(currentIsTeam1,victim,"Phys");
                return idxVictim.ToString();
            }
            else
            {

                _view.WriteLine(_tablero.ZonePlayer1[idxVictim].Name + " recibe " + damage + " de daño");
                _view.WriteLine(_tablero.ZonePlayer1[idxVictim].Name + " termina con HP:" +
                                _tablero.ZonePlayer1[idxVictim].Hp + "/" + _tablero.ZonePlayer1[idxVictim].HpMax);
                _view.WriteLine("----------------------------------------");

                //CheckAliveStatus(currentIsTeam1, idxVictim);
                return idxVictim.ToString();
            }

            return "-";
        }
        return "-";
    }

    public bool Shoot(bool currentIsTeam1,int idAtacante)
    {
        var atacker = currentIsTeam1 ? _tablero.ZonePlayer1[idAtacante] : _tablero.ZonePlayer2[idAtacante];
        var zone2 =  currentIsTeam1 ? _tablero.ZonePlayer2 : _tablero.ZonePlayer1;
        
        var decision = ShowPossibleVictims(currentIsTeam1);
        double damage = CalculateDamageShoot(currentIsTeam1, idAtacante);
        string idvictim = _view.ReadLine();

        if (decision.ToString() == idvictim)
        {
            return false;
        }
        _view.WriteLine("----------------------------------------");

        int selected = int.Parse(idvictim);

        var candidates = GetAliveVictimIndices(currentIsTeam1);
        
        if (selected == candidates.Count + 1)
            return false;

        int idxVictim = candidates[selected - 1];
        var victim = currentIsTeam1 ? _tablero.ZonePlayer2[idxVictim] : _tablero.ZonePlayer1[idxVictim];
        
        List<string> names = new List<string> { zone2[idxVictim].Name , atacker.Name};
        
        _view.WriteLine(atacker.Name+" dispara a "+  zone2[idxVictim].Name);
            
        var rank = zone2[idxVictim].GetAffinity(Element.Gun);
        ShowAffinity(rank, names);
        
        var affinityMultiplier = CalculateDamageMultiplierFromAffinity(currentIsTeam1, idxVictim,victim, "Gun");
        damage = Math.Floor(damage * affinityMultiplier);
        
        
        if (currentIsTeam1)
        {
            if (zone2[idxVictim].Affinities[Element.Gun] == AffinityRank.Repel)
            {
                //_view.WriteLine( $"{ zone2[idxVictim].Name} devuelve {damage} daño a {atacker.Name}");

                //atacker.Hp = Math.Max(0, atacker.Hp - (int)damage);
                atacker.TakeDamage((int)damage);
                //_view.WriteLine(atacker.Name+" termina con HP:"+atacker.Hp+"/"+atacker.HpMax);
                //_view.WriteLine("----------------------------------------");
                _showConsole.ShowAtackIsRepeled(zone2[idxVictim], atacker, (int)damage);
                
            }
            else
            {
                //zone2[idxVictim].Hp = Math.Max(0, zone2[idxVictim].Hp - (int)damage);
                zone2[idxVictim].TakeDamage((int) damage);  
                
                //CheckAliveStatus(currentIsTeam1,idxVictim);
                _showConsole.SomeoneIsAtacked(atacker, zone2[idxVictim], (int)damage);
                
                //_view.WriteLine(zone2[idxVictim].Name+" recibe "+damage+" de daño");
                //_view.WriteLine(zone2[idxVictim].Name+" termina con HP:"+ zone2[idxVictim].Hp+"/"+ zone2[idxVictim].HpMax);
                //_view.WriteLine("----------------------------------------");
            }

            UpdateTurnsCount(currentIsTeam1,victim,"Gun");
            return true;
           
        }
        else{
            

            //_tablero.ZonePlayer1[idxVictim].Hp = Math.Max(0, _tablero.ZonePlayer1[idxVictim].Hp - (int)damage);
            _tablero.ZonePlayer1[idxVictim].TakeDamage((int) damage);
            //CheckAliveStatus(currentIsTeam1,idxVictim);
            //_view.WriteLine(atacker.Name+" dispara a "+  _tablero.ZonePlayer1[idxVictim].Name);
            _showConsole.SomeoneIsAtacked(atacker, _tablero.ZonePlayer1[idxVictim],  (int)damage  );
           // _view.WriteLine(_tablero.ZonePlayer1[idxVictim].Name+" recibe "+damage+" de daño");
           // _view.WriteLine(_tablero.ZonePlayer1[idxVictim].Name+" termina con HP:"+_tablero.ZonePlayer1[idxVictim].Hp+"/"+_tablero.ZonePlayer1[idxVictim].HpMax);
            //_view.WriteLine("----------------------------------------");
            
            UpdateTurnsCount(currentIsTeam1,victim,"Gun");
            
            return true;
            
        }
        _view.WriteLine("----------------------------------------");
        return false;
        _view.WriteLine("Se han consumido 1 Full Turn(s) y 0 Blinking Turn(s)");
        _view.WriteLine("Se han obtenido 0 Blinking Turn(s)");
        
    }

    public string EndOfShowhabilities(string name,int idCancel)
    {
        _view.WriteLine($"{idCancel}-Cancelar");
        string opcion = _view.ReadLine();
        return opcion; 
    }

/*
    public void CheckAliveStatus(bool currentIsTeam1,int idVictim)
    {
        if (currentIsTeam1)
        {
            if (_tablero.ZonePlayer2[idVictim].Hp <= 0)
            {
                _tablero.ZonePlayer2[idVictim].Alive = false;
            }
        }
        else
        {
            if (_tablero.ZonePlayer1[idVictim].Hp <= 0)
            {
                _tablero.ZonePlayer1[idVictim].Alive = false;
            }
        }
    }
*/
    
    public bool SomeoneWon()
    {
        bool team1Alive = _tablero.ZonePlayer1.Any(u => u != null && u.Alive);
        bool team2Alive = _tablero.ZonePlayer2.Any(u => u != null && u.Alive);

        if ((!team1Alive && team2Alive) || (!team2Alive && team1Alive))
        { 
            _view.WriteLine("----------------------------------------");
            if (team2Alive)
            {
                _view.WriteLine($"Ganador: {_tablero.ZonePlayer2[0].Name} (J2)");
                //_view.WriteLine("----------------------------------------");
               // _view.WriteLine("[EndOfFile]");
                
            }
            else
            {
                _view.WriteLine($"Ganador: {_tablero.ZonePlayer1[0].Name} (J1)");
                //_view.WriteLine("[EndOfFile]");
            }
        };
        return (!team1Alive && team2Alive) || (!team2Alive && team1Alive);
    }
    
    
    public void GameFlow()
    {
        FullTurnsPlayer1 = _tablero.CalculateInitialFullTurns(_tablero.ZonePlayer1);
        FullTurnsPlayer2 = _tablero.CalculateInitialFullTurns(_tablero.ZonePlayer2);
        BlinkingTurnPlayer1 = 0;
        BlinkingTurnPlayer2 = 0;
        //parte team1
        bool currentIsTeam1 = true; 

        int safetyCounter = 0, safetyMax = 1000; 
        
        while (!EndConditions())
        {
            if (currentIsTeam1)
            {
                FullTurnsPlayer1 = _tablero.CalculateInitialFullTurns(_tablero.ZonePlayer1);
                BlinkingTurnPlayer1 = 0;
            }
            else
            {
                FullTurnsPlayer2 = _tablero.CalculateInitialFullTurns(_tablero.ZonePlayer2);
                BlinkingTurnPlayer2 = 0;
            }

            ExecuteTeamTurn(currentIsTeam1);
            if (EndConditions()) break;

            // Cambia de equipo solo si el actual ya no tiene full ni blinking
            if (AreTurnsOver(currentIsTeam1))
            {
                currentIsTeam1 = !currentIsTeam1;
            }

            if (++safetyCounter > safetyMax) break;
        }
        
    }
}

    