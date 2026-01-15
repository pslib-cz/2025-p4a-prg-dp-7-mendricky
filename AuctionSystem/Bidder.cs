namespace AuctionSystem;

public class Bidder : IAuctionObserver
{
    public string Name { get; }

    public Bidder(string name)
    {
        Name = name;
    }

    public void Update(string itemName, decimal newPrice)
    {
        Console.WriteLine($"[Notification for {Name}] Item '{itemName}' is now at {newPrice:C}");
    }
}
