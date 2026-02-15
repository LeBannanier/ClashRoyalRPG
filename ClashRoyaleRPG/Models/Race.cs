using System.Collections.Generic;




namespace ClashRoyaleRPG.Models;

public abstract class Race
{
    public string Nom { get; set; }
    public string CapaciteSpeciale { get; set; }
    public List<string> ArmesDisponibles { get; set; }
    public int BonusAttribut { get; set; }
    
    protected Race(string nom, string capaciteSpeciale, List<string> armesDisponibles, int bonusAttribut = 2)
    {
        Nom = nom;
        CapaciteSpeciale = capaciteSpeciale;
        ArmesDisponibles = armesDisponibles;
        BonusAttribut = bonusAttribut;
    }
    public abstract List<string> GetClassesDisponibles(string sexe);
}