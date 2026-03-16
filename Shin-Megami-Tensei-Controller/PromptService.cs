using Shin_Megami_Tensei_View;
using System;
using System.Collections.Generic;
using Shin_Megami_Tensei;       
using Shin_Megami_Tensei_View; 

namespace Shin_Megami_Tensei.UI
{
 
    public class PromptService
    {
        private readonly View _view;
        public PromptService(View view) => _view = view;
        
        
        public int ShowHabilities(Unit unit)
        {
            if (unit == null || unit.Vacio) return -1;

            _view.WriteLine($"Seleccione una habilidad para que {unit.Name} use");
            
            IReadOnlyList<Skill> skills = unit switch
            {
                Monster m => m.Skills,
                Samurai s => s.Skills,
                _ => null
            };

            int availableMp = unit switch
            {
                Monster m => m.Mp,
                Samurai s => s.Mp,
                _ => 0
            };

            var indices = new List<int>();
            int shown = 0;

            if (skills != null && skills.Count > 0)
            {
                for (int i = 0; i < skills.Count; i++)
                {
                    var sk = skills[i];
                    if (availableMp >= sk.Cost)
                    {
                        indices.Add(i);
                        shown++;
                        _view.WriteLine($"{shown}-{sk.Name} MP:{sk.Cost}");
                    }
                }
            }

            if (shown == 0)
            {
                _view.WriteLine("(sin habilidades usables)");
                _view.WriteLine("1-Cancelar");
                var none = _view.ReadLine();
                return -1;
            }

            int cancelNum = shown + 1;
            _view.WriteLine($"{cancelNum}-Cancelar");

            var input = _view.ReadLine();
            if (!int.TryParse(input, out int sel)) return -1;
            if (sel == cancelNum) return -1;
            if (sel < 1 || sel > shown) return -1;
            
            return indices[sel - 1];
        }

        
        public string OptionsToPlay(string name)
        {
            _view.WriteLine("1: Atacar");
            _view.WriteLine("2: Disparar");
            _view.WriteLine("3: Usar Habilidad");
            _view.WriteLine("4: Invocar");
            _view.WriteLine("5: Pasar Turno");
            _view.WriteLine("6: Rendirse");
            string opcion = _view.ReadLine();
            _view.WriteLine("----------------------------------------");
            return opcion;
        }
        
        public string OptionsToPlayMonster(string name)
        {
            _view.WriteLine("1: Atacar");
            _view.WriteLine("2: Usar Habilidad");
            _view.WriteLine("3: Invocar");
            _view.WriteLine("4: Pasar Turno");
            string opcion = _view.ReadLine();
            _view.WriteLine("----------------------------------------");
            return opcion;
        }
    }
}
