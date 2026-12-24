namespace Session05.Practical
{
    // Second part of the partial class Shipment: everything about tracking.
    // The compiler merges it with Shipment.cs into one class, so both parts
    // can use each other's members, even private ones such as _trackingStatus
    public abstract partial class Shipment
    {
        #region Tracking Fields
        private string _trackingStatus;   // starting value is set in the constructor (Shipment.cs)
        #endregion

        #region Tracking Properties

        // Current status: "Ready", "In Transit", "Out For Delivery" or "Delivered".
        // protected setter -> child classes can set their starting status,
        // other code changes it through UpdateTrackingStatus()
        public string TrackingStatus
        {
            get { return _trackingStatus; }
            protected set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingStatus = value;
            }
        }

        #endregion

        #region Tracking Methods

        // Builds the sentence from the current status, so it is always up to date.
        // Child classes that implement ITrackable inherit this method,
        // and it fulfills the interface for them
        public string GetTrackingStatus()
        {
            switch (TrackingStatus)
            {
                case "Delivered":
                    return $"Shipment {TrackingCode} has been Delivered.";
                case "Out For Delivery":
                    return $"Shipment {TrackingCode} is Out for Delivery.";
                default:
                    return $"Shipment {TrackingCode} is {TrackingStatus}.";
            }
        }

        // Changes the tracking status; an empty status is ignored
        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
        }

        #endregion
    }
}
