using CommunityToolkit.Mvvm.ComponentModel;

namespace ClashRoyaleRPG.Models;

public partial class Attributs : ObservableObject
{
    [ObservableProperty]
    private int _force;
    
    [ObservableProperty]
    private int _agilite;
    
    [ObservableProperty]
    private int _intelligence;
    
    [ObservableProperty]
    private int _constitution;
    
    [ObservableProperty]
    private int _charisme;
    
    public Attributs()
    {
        _force = 0;
        _agilite = 0;
        _intelligence = 0;
        _constitution = 0;
        _charisme = 0;
    }
    
    public int GetTotal()
    {
        return Force + Agilite + Intelligence + Constitution + Charisme;
    }
}