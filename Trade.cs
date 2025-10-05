namespace App;

public class Trade
{
    public User Sender;
    public User Receiver;
    public Item Item;
    public TradeStatus Status { get; set; } = TradeStatus.Pending;

    public enum TradeStatus
    {
        Pending,
        Accepted,
        Denied
    }

    public Trade(User sender, User receiver, Item item)
    {
        Sender = sender;
        Receiver = receiver;
        Item = item;
        Status = TradeStatus.Pending;
    }

    public override string ToString()
    {
        return "Trade från " + Sender.Email + " till " + Receiver.Email + " | Item: " + Item.Name + " | Status: " + Status;
    }
    
}
