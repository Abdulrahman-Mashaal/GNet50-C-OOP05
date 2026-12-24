namespace Session05.Practical
{
    // Interface = a contract: it only says WHAT a trackable object can do, not HOW.
    // Every class that implements it must provide its own GetTrackingStatus(),
    // so any trackable object can be handled through an ITrackable reference
    public interface ITrackable
    {
        string GetTrackingStatus();
    }
}
