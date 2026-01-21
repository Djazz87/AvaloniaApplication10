using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AvaloniaApplication10.ViewModels;

public class PurchaseItem : INotifyPropertyChanged
{
    public int Id {get; set;}
    private string _ItemName;
    public string ItemName
    {
        get  => _ItemName;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentException("ItemName cannot be empty");
            }
            _ItemName = value;
        }
        
    }
    public int UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int DiscountPercent {get; set;}

    public double Total
    {
        get =>  UnitPrice * Quantity * (1 - DiscountPercent / 100.0);
        
    }
    

    
    
    
    
    public event PropertyChangedEventHandler? PropertyChanged;
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}