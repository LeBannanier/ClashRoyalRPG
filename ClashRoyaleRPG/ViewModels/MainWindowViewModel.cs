using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ClashRoyaleRPG.Models;

namespace ClashRoyaleRPG.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private Personnage _personnage;
    
    [ObservableProperty]
    private ObservableCollection<string> _racesDisponibles;
    
    [ObservableProperty]
    private string? _raceSelectionnee;
    
    [ObservableProperty]
    private string? _sexeSelectionne;
    
    [ObservableProperty]
    private int _pointsADistribuer;
    
    [ObservableProperty]
    private string _messagePoints;
    
    [ObservableProperty]
    private bool _deLance;
    
    [ObservableProperty]
    private ObservableCollection<string> _evolutionsPossibles;
    
    [ObservableProperty]
    private Bitmap? _imagePersonnage;
    
    private readonly Dictionary<string, Race> _races;
    
    [ObservableProperty]
    private ObservableCollection<string> _sexesDisponibles;
    
    public MainWindowViewModel()
    {
        _personnage = new Personnage();
        
        _races = new Dictionary<string, Race>
        {
            { "Gobelin", new Gobelin() },
            { "Royauté", new Royaute() },
            { "Magique", new Magique() },
            { "Squelette", new Squelette() }
        };
        
        _sexesDisponibles = new ObservableCollection<string> { "Masculin", "Féminin" };

        _racesDisponibles = new ObservableCollection<string>(_races.Keys);
        _evolutionsPossibles = new ObservableCollection<string>();
        
        _messagePoints = "Lancez le dé pour obtenir des points à distribuer !";
        _pointsADistribuer = 0;
        _deLance = false;
        _imagePersonnage = null;
    }

    private Bitmap? ChargerImage(string nomFichier)
    {
        try
        {
            var uri = new Uri($"avares://ClashRoyaleRPG/Assets/Images/{nomFichier}.png");
            return new Bitmap(AssetLoader.Open(uri));
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Erreur chargement image {nomFichier}: {ex.Message}");
            return null;
        }
    }

    partial void OnRaceSelectionneeChanged(string? value)
    {
        if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(SexeSelectionne))
            return;
        
        UpdatePersonnage();
    }

    partial void OnSexeSelectionneChanged(string? value)
    {
        if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(RaceSelectionnee))
            return;
        
        UpdatePersonnage();
    }

    private void UpdatePersonnage()
    {
        if (string.IsNullOrEmpty(RaceSelectionnee) || string.IsNullOrEmpty(SexeSelectionne))
            return;
 
        var race = _races[RaceSelectionnee];
        Personnage.Race = race;
        Personnage.Sexe = SexeSelectionne;

        Console.WriteLine($"DEBUG - Race: {RaceSelectionnee}, Sexe: {SexeSelectionne}");
        var classesDisponibles = race.GetClassesDisponibles(SexeSelectionne);
        Console.WriteLine($"DEBUG - Classes disponibles: {string.Join(", ", classesDisponibles)}");

        if (classesDisponibles.Count > 0)
        {
            var classeDepart = classesDisponibles[0];
            var classe = EvolutionManager.GetClasse(classeDepart);
            
            if (classe != null)
            {
                Personnage.ClasseActuelle = classe;
                Personnage.Niveau = classe.Niveau;
 
                Personnage.Competences.Clear();
                foreach (var competence in classe.CompetencesSpeciales)
                {
                    Personnage.Competences.Add(competence);
                }
            }
        }
        
        if (Personnage.ClasseActuelle != null)
        {
            EvolutionsPossibles.Clear();
            var evolutions = EvolutionManager.GetEvolutionsPossibles(Personnage.ClasseActuelle.Nom);
            foreach (var evolution in evolutions)
            {
                EvolutionsPossibles.Add(evolution);
            }
        }
        
        if (Personnage.ClasseActuelle != null)
        {
            string? nomFichier = Personnage.ClasseActuelle.Nom switch
            {
                "Gobelin" => "Gobelin",
                "Chevalier" => "Chevalier",
                "Archère" => "Archere", 
                "Sorcier" => "Sorcier",
                "Sorcière" => "Sorciere", 
                "Squelette" => "Squelette",
                _ => null
            };
            
            if (nomFichier != null)
            {
                ImagePersonnage = ChargerImage(nomFichier);
                Console.WriteLine($"Image chargée : {nomFichier}");
            }
            else
            {
                Console.WriteLine($"Classe non mappée : {Personnage.ClasseActuelle.Nom}");
            }
        }
        
        OnPropertyChanged(nameof(Personnage));
    }
    
    [RelayCommand(CanExecute = nameof(CanLancerDe))]
    private void LancerDe()
    {
        PointsADistribuer = DiceRoller.RollAttributPoints();
        MessagePoints = $"Vous avez obtenu {PointsADistribuer} points à distribuer !";
        DeLance = true;
    }
    
    private bool CanLancerDe()
    {
        return !DeLance;
    }
    
    [RelayCommand]
    private void AjouterPoint(string attribut)
    {
        if (PointsADistribuer <= 0)
        {
            MessagePoints = "Plus de points disponibles !";
            return;
        }
    
        switch (attribut)
        {
            case "Force":
                Personnage.Attributs.Force++;
                break;
            case "Agilite":
                Personnage.Attributs.Agilite++;
                break;
            case "Intelligence":
                Personnage.Attributs.Intelligence++;
                break;
            case "Constitution":
                Personnage.Attributs.Constitution++;
                break;
            case "Charisme":
                Personnage.Attributs.Charisme++;
                break;
        }
    
        PointsADistribuer--;
        MessagePoints = $"Points restants : {PointsADistribuer}";
    }

    [RelayCommand]
    private void RetirerPoint(string attribut)
    {
        int valeurActuelle = attribut switch
        {
            "Force" => Personnage.Attributs.Force,
            "Agilite" => Personnage.Attributs.Agilite,
            "Intelligence" => Personnage.Attributs.Intelligence,
            "Constitution" => Personnage.Attributs.Constitution,
            "Charisme" => Personnage.Attributs.Charisme,
            _ => 0
        };
    
        if (valeurActuelle <= 0)
            return;
    
        switch (attribut)
        {
            case "Force":
                Personnage.Attributs.Force--;
                break;
            case "Agilite":
                Personnage.Attributs.Agilite--;
                break;
            case "Intelligence":
                Personnage.Attributs.Intelligence--;
                break;
            case "Constitution":
                Personnage.Attributs.Constitution--;
                break;
            case "Charisme":
                Personnage.Attributs.Charisme--;
                break;
        }       
    
        PointsADistribuer++;
        MessagePoints = $"Points restants : {PointsADistribuer}";
    }

    [RelayCommand]
    private void AppliquerBonus()
    {
        Personnage.AppliquerBonusRaciaux();
        MessagePoints = "Bonus raciaux appliqués !";
    } 
}