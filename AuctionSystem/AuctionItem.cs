using System.Collections.Generic;

namespace AuctionSystem;

public class AuctionItem
{
    private readonly List<IAuctionObserver> _observers = new();
    private decimal _currentPrice;

    public string Name { get; }

    public AuctionItem(string name, decimal startingPrice)
    {
        Name = name;
        _currentPrice = startingPrice;
    }

    public decimal CurrentPrice
    {
        get => _currentPrice;
        set
        {
            if (_currentPrice != value)
            {
                _currentPrice = value;
                NotifyObservers();
            }
        }
    }

    public void Attach(IAuctionObserver observer)
    {
        Console.WriteLine($"[System] Adding bidder: {observer.Name}");
        _observers.Add(observer);
    }

    public void Detach(IAuctionObserver observer)
    {
        Console.WriteLine($"[System] Removing bidder: {observer.Name}");
        _observers.Remove(observer);
    }

    private void NotifyObservers()
    {
        foreach (var observer in _observers)
        {
            observer.Update(Name, _currentPrice);
        }
    }
}
