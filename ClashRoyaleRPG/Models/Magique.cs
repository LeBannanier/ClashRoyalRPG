using System.Collections.Generic;

namespace ClashRoyaleRPG.Models;

public class Magique : Race
{
    public Magique() : base(
        "Magique",
        "Intelligence",
        new List<string> { "Potions", "Esprits" },
        bonusAttribut: 2)
    {
    }
    
    public override List<string> GetClassesDisponibles(string sexe)
    {
        return sexe == "Masculin"
            ? new List<string> { "Sorcier" }
            : new List<string> { "Sorcière" };
    }
}