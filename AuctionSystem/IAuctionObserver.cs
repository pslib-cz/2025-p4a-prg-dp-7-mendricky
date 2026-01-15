namespace AuctionSystem;

public interface IAuctionObserver
{
    string Name { get; }
    void Update(string itemName, decimal newPrice);
}
