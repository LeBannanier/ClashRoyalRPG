using System.Collections.Generic;




namespace ClashRoyaleRPG.Models;

public class Squelette : Race
{
    public Squelette() : base(
        "Squelette",
        "Force",
        new List<string> { "Bombes", "Dragons squelettes", "Fûts" },
        bonusAttribut: 2)
    {
    }
    
    public override List<string> GetClassesDisponibles(string sexe)
    {
        return new List<string> { "Squelette" };
    }
}