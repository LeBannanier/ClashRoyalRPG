using System.Collections.Generic;



namespace ClashRoyaleRPG.Models;

public class ClassePersonnage
{
    public string Nom { get; set; }
    public int Niveau { get; set; }
    public List<string> EvolutionsPossibles { get; set; }
    public List<string> CompetencesSpeciales { get; set; }
    
    public ClassePersonnage(string nom, int niveau, List<string>? evolutionsPossibles = null, List<string>? competencesSpeciales = null)
    {
        Nom = nom;
        Niveau = niveau;
        EvolutionsPossibles = evolutionsPossibles ?? new List<string>();
        CompetencesSpeciales = competencesSpeciales ?? new List<string>();
    }
}