using System.Collections.Generic;







namespace ClashRoyaleRPG.Models;

public static class EvolutionManager
{
    private static readonly Dictionary<string, ClassePersonnage> Classes = new()
    {
        { "Gobelin", new ClassePersonnage("Gobelin", 1, 
            new List<string> { "Gobelin à lance", "Gobelin à sarbacane" },
            new List<string> { "Discrétion", "Vitesse" }) },
        { "Gobelin à lance", new ClassePersonnage("Gobelin à lance", 2, 
            new List<string> { "Gobelin géant" },
            new List<string> { "Attaque perforante", "Portée augmentée" }) },
        { "Gobelin à sarbacane", new ClassePersonnage("Gobelin à sarbacane", 2, 
            new List<string> { "Machine gobeline" },
            new List<string> { "Tir rapide", "Poison" }) },
        { "Gobelin géant", new ClassePersonnage("Gobelin géant", 3, 
            new List<string>(),
            new List<string> { "Force colossale", "Résistance accrue" }) },
        { "Machine gobeline", new ClassePersonnage("Machine gobeline", 3, 
            new List<string>(),
            new List<string> { "Tir automatique", "Ingénierie" }) },

        { "Chevalier", new ClassePersonnage("Chevalier", 1, 
            new List<string> { "Prince", "Prince ténébreux" },
            new List<string> { "Maniement d'épée", "Défense" }) },
        { "Prince", new ClassePersonnage("Prince", 2, 
            new List<string> { "Chevalier d'or" },
            new List<string> { "Charge", "Équitation" }) },
        { "Prince ténébreux", new ClassePersonnage("Prince ténébreux", 2, 
            new List<string> { "Mégachevalier" },
            new List<string> { "Charge sombre", "Aura de terreur" }) },
        { "Chevalier d'or", new ClassePersonnage("Chevalier d'or", 3, 
            new List<string>(),
            new List<string> { "Maîtrise légendaire", "Armure divine" }) },
        { "Mégachevalier", new ClassePersonnage("Mégachevalier", 3, 
            new List<string>(),
            new List<string> { "Saut destructeur", "Force brutale" }) },

        { "Archère", new ClassePersonnage("Archère", 1, 
            new List<string> { "Artificière" },
            new List<string> { "Tir précis", "Vision perçante" }) },
        { "Artificière", new ClassePersonnage("Artificière", 2, 
            new List<string> { "Princesse" },
            new List<string> { "Explosifs", "Ingénierie" }) },
        { "Princesse", new ClassePersonnage("Princesse", 3, 
            new List<string> { "Reine des archères" },
            new List<string> { "Tir longue portée", "Commandement" }) },
        { "Reine des archères", new ClassePersonnage("Reine des archères", 4, 
            new List<string>(),
            new List<string> { "Salve royale", "Aura de précision", "Maîtrise absolue" }) },

        { "Sorcier", new ClassePersonnage("Sorcier", 1, 
            new List<string> { "Électro-sorcier", "Sorcier de glace" },
            new List<string> { "Boule de feu", "Magie élémentaire" }) },
        { "Électro-sorcier", new ClassePersonnage("Électro-sorcier", 2, 
            new List<string>(),
            new List<string> { "Chaîne d'éclairs", "Paralysie" }) },
        { "Sorcier de glace", new ClassePersonnage("Sorcier de glace", 2, 
            new List<string>(),
            new List<string> { "Gel", "Blizzard" }) },

        { "Sorcière", new ClassePersonnage("Sorcière", 1, 
            new List<string> { "Sorcière de la nuit" },
            new List<string> { "Invocation", "Malédiction" }) },
        { "Sorcière de la nuit", new ClassePersonnage("Sorcière de la nuit", 2, 
            new List<string> { "Mamie sorcière" },
            new List<string> { "Invocation de chauve-souris", "Magie noire" }) },
        { "Mamie sorcière", new ClassePersonnage("Mamie sorcière", 3, 
            new List<string>(),
            new List<string> { "Sagesse ancestrale", "Sorts puissants", "Invocation massive" }) },

        { "Squelette", new ClassePersonnage("Squelette", 1, 
            new List<string> { "Ballon", "Garde", "Bombardier" },
            new List<string> { "Non-mort", "Agilité osseuse" }) },
        { "Ballon", new ClassePersonnage("Ballon", 2, 
            new List<string>(),
            new List<string> { "Vol", "Bombardement aérien" }) },
        { "Garde", new ClassePersonnage("Garde", 2, 
            new List<string> { "Roi squelette" },
            new List<string> { "Bouclier", "Défense" }) },
        { "Bombardier", new ClassePersonnage("Bombardier", 2, 
            new List<string> { "Géant squelette" },
            new List<string> { "Lancer de bombes", "Explosifs" }) },
        { "Roi squelette", new ClassePersonnage("Roi squelette", 3, 
            new List<string>(),
            new List<string> { "Invocation de squelettes", "Commandement" }) },
        { "Géant squelette", new ClassePersonnage("Géant squelette", 3, 
            new List<string>(),
            new List<string> { "Bombe mortelle", "Force colossale" }) }
    };
    
    public static ClassePersonnage? GetClasse(string nomClasse)
    {
        return Classes.TryGetValue(nomClasse, out var classe) ? classe : null;
    }
    
    public static List<string> GetEvolutionsPossibles(string classeActuelle)
    {
        var classe = GetClasse(classeActuelle);
        return classe?.EvolutionsPossibles ?? new List<string>();
    }
}