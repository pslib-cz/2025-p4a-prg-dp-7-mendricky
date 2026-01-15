using System.Text;
using AuctionSystem;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Auction System (Observer Pattern) Demo ===\n");

var item = new AuctionItem("Vintage kytara", 1500m);
var bidder1 = new Bidder("Alice");
var bidder2 = new Bidder("Bob");

// 2. Attach observers
item.Attach(bidder1);
item.Attach(bidder2);

Console.WriteLine("\n--- Měním cenu na 1600 ---");
item.CurrentPrice = 1600m;

// 4. Detach one observer
Console.WriteLine("\n--- Bob odchází z aukce ---");
item.Detach(bidder2);

Console.WriteLine("\n--- Měním cenu na 1750 ---");
item.CurrentPrice = 1750m;

Console.WriteLine("\nDemo finished.");
