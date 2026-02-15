using System.Collections.Generic;







namespace ClashRoyaleRPG.Models;

public class Gobelin : Race
{
    public Gobelin() : base(
        "Gobelin", 
        "Furtivité",
        new List<string> { "Fûts", "Buissons", "Foreuses", "Cages" },
        bonusAttribut: 2)
    {
    }
    
    public override List<string> GetClassesDisponibles(string sexe)
    {
        return new List<string> { "Gobelin" };
    }
}