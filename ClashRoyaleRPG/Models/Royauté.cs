using System.Collections.Generic;

namespace ClashRoyaleRPG.Models;

public class Royaute : Race
{
    public Royaute() : base(
        "Royauté",
        "Agilité",
        new List<string> { "Lances", "Épées", "Arcs", "Flèches", "Chevaux", "Charrettes" },
        bonusAttribut: 2)
    {
    }
    
    public override List<string> GetClassesDisponibles(string sexe)
    {
        return sexe == "Masculin" 
            ? new List<string> { "Chevalier" }
            : new List<string> { "Archère" };
    }
}