

using System.Diagnostics.Contracts;
using Shin_Megami_Tensei;
using Shin_Megami_Tensei_View;

public class ShowConsole
{
    private View _view;

    public ShowConsole(View view)
    {
        _view = view;
    }

    public void SomeoneWon(string nameWinner)
    {
        _view.WriteLine($"El ganador es: {nameWinner}"); 
    }

    public void SomeoneIsAtacked(Unit atacker, Unit victim, int damage)
    {
        _view.WriteLine(victim.Name+" recibe "+damage+" de daño");
        _view.WriteLine(victim.Name+" termina con HP:"+ victim.Hp+"/"+ victim.HpMax);
        _view.WriteLine("----------------------------------------");
    }

    public void ShowAtackIsRepeled(Unit victim, Unit atacker, int damage)
    {
        _view.WriteLine(victim.Name+" devuelve "+damage+" daño a "+atacker.Name);
        _view.WriteLine(atacker.Name+" termina con HP:"+ atacker.Hp+"/"+ atacker.HpMax);
        _view.WriteLine("----------------------------------------");
    }

    public void ShowAtackIsNull(Unit victim)
    {
        _view.WriteLine(victim.Name+" termina con HP:"+ victim.Hp+"/"+ victim.HpMax);
        _view.WriteLine("----------------------------------------");
    }

    public void ShowAtackIsDrain(Unit victim, Unit atacker, int damage)
    {
        _view.WriteLine(victim.Name+" absorbe "+damage+" daño");
        _view.WriteLine(victim.Name+" termina con HP:"+ victim.Hp+"/"+ victim.HpMax);
        _view.WriteLine("----------------------------------------");
    }

    public void ShowRoundStart(string name, string label)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Ronda de "+ name + " (" + label + ")");
    }

    public void ShowSelectAction(string name)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine("Seleccione una acción para "+ name);
    }

    public void UserGaveUp(Unit player)
    {
        _view.WriteLine(player.Name + " se rinde");
        _view.WriteLine("----------------------------------------");
    }

}