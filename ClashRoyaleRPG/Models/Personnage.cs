using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ClashRoyaleRPG.Models;

public partial class Personnage : ObservableObject
{
    [ObservableProperty]
    private string _nom;
    
    [ObservableProperty]
    private string _sexe;
    
    [ObservableProperty]
    private Race? _race;
    
    [ObservableProperty]
    private ClassePersonnage? _classeActuelle;
    
    [ObservableProperty]
    private Attributs _attributs;
    
    [ObservableProperty]
    private List<string> _competences;
    
    [ObservableProperty]
    private List<ObjetInventaire> _inventaire;
    
    [ObservableProperty]
    private int _niveau;
    
    public Personnage()
    {
        _nom = "";
        _sexe = "Masculin";
        _race = null;
        _classeActuelle = null;
        _attributs = new Attributs();
        _competences = new List<string>();
        _inventaire = new List<ObjetInventaire>();
        _niveau = 1;
    }
    
    public void AppliquerBonusRaciaux()
    {
        if (Race == null) return;
        
        switch (Race.CapaciteSpeciale)
        {
            case "Force":
                Attributs.Force += Race.BonusAttribut;
                break;
            case "Agilité":
                Attributs.Agilite += Race.BonusAttribut;
                break;
            case "Intelligence":
                Attributs.Intelligence += Race.BonusAttribut;
                break;
            case "Furtivité":
                Attributs.Agilite += Race.BonusAttribut;
                break;
        }
    }

    public bool Evoluer(string nouvelleClasse)
    {
        if (ClasseActuelle == null) return false;
        
        var evolutionsPossibles = EvolutionManager.GetEvolutionsPossibles(ClasseActuelle.Nom);
        
        if (!evolutionsPossibles.Contains(nouvelleClasse))
            return false;
        
        var nouvelleClasseObj = EvolutionManager.GetClasse(nouvelleClasse);
        if (nouvelleClasseObj == null)
            return false;
        
        ClasseActuelle = nouvelleClasseObj;
        Niveau = nouvelleClasseObj.Niveau;

        foreach (var competence in nouvelleClasseObj.CompetencesSpeciales)
        {
            if (!Competences.Contains(competence))
                Competences.Add(competence);
        }
        
        return true;
    }
    public void AjouterObjet(ObjetInventaire objet)
    {
        Inventaire.Add(objet);
    }

    public string GetResume()
    {
        return $"{Nom} - {Race?.Nom} {ClasseActuelle?.Nom} (Niveau {Niveau})";
    }
}