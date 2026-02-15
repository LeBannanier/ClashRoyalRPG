namespace ClashRoyaleRPG.Models;

public enum RareteObjet
{
    Commune,
    Rare,
    Epique,
    Legendaire
}

public enum TypeObjet
{
    Arme,
    Charme,
    Livre,
    Potion,
    Autre
}

public class ObjetInventaire
{
    public string Nom { get; set; }
    public TypeObjet Type { get; set; }
    public RareteObjet Rarete { get; set; }
    public string Description { get; set; }
    
    public ObjetInventaire(string nom, TypeObjet type, RareteObjet rarete, string description = "")
    {
        Nom = nom;
        Type = type;
        Rarete = rarete;
        Description = description;
    }
    
    public string GetCouleurRarete()
    {
        return Rarete switch
        {
            RareteObjet.Commune => "#808080",      
            RareteObjet.Rare => "#0080FF",         
            RareteObjet.Epique => "#A020F0",       
            RareteObjet.Legendaire => "#FFD700",   
            _ => "#FFFFFF"
        };
    }
}