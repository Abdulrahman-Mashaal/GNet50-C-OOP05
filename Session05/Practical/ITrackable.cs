namespace Session05.Practical
{
    // Interface = a contract: it only says WHAT a trackable object can do, not HOW.
    // Every class that implements it must have a GetTrackingStatus() method, its own or inherited
    // (the shipment types inherit it from Shipment, see Shipment.Tracking.cs),
    // so any trackable object can be handled through an ITrackable reference
    public interface ITrackable
    {
        string GetTrackingStatus();
    }
}
