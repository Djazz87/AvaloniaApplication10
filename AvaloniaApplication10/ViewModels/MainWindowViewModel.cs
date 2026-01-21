using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication10.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private PurchaseItem _selectedItem;
    public ObservableCollection<PurchaseItem> Items { get; set; }
    public RelayCommand Add {get;set; }
    public RelayCommand remove {get;set; }
    public RelayCommand Save {get;set; }

    public PurchaseItem SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (Equals(value, _selectedItem)) return;
            _selectedItem = value;
            OnPropertyChanged();
        }
    }


    public List<PurchaseItem> LoadFromFile()
    {
        if (File.Exists("purchases.json"))
        {
            using var file1 = File.OpenRead("purchases.json");
            return JsonSerializer.Deserialize<List<PurchaseItem>>(file1);
        }
        else
        {
            return new List<PurchaseItem>();
        }
    }

    public void SaveToFile(List<PurchaseItem>  items)
    {
        using var file = File.Create("purchases.json");
        JsonSerializer.Serialize(file, items);
    }

    public MainWindowViewModel()
    {
      
        Items = new ObservableCollection<PurchaseItem>(LoadFromFile());
        Add = new RelayCommand(add);
        remove = new RelayCommand(Remove);
        Save = new RelayCommand(() => SaveToFile(Items.ToList()));
    }

    public void add()
    {
       
        Items.Add(new PurchaseItem{Id = Items.Max(s=>s.Id)+1});
    }

    public void Remove()
    {
        Items.Remove(SelectedItem);
    }

    

    
}