namespace Session05.Practical
{
    // Completed shipment: the delivery is finished, so this type is final.
    // sealed class -> it can inherit from Shipment, but no class can inherit from it:
    // class ArchivedShipment : CompletedShipment { }   // compile error CS0509
    public sealed class CompletedShipment : Shipment, ITrackable
    {
        #region Constructors

        // Constructor chaining: passes all inherited members to the Shipment constructor
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            // Starting status, GetTrackingStatus() builds its sentence from it
            TrackingStatus = "Delivered";
        }

        #endregion

        #region Properties

        // Implements the abstract property: DeliveryFee + (Weight × 5)
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override string ShipmentType
        {
            get { return "Completed Shipment"; }
        }

        #endregion

        #region Methods

        // Implements the abstract method: Tracking Code + Description + Estimated Cost
        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        // Implements the abstract method: a new CompletedShipment with the same data
        public override Shipment CopyShipment()
        {
            return new CompletedShipment(TrackingCode, Description, Weight, DeliveryFee, Destination)
            {
                TrackingStatus = TrackingStatus   // the constructor does not receive the status
            };
        }

        #endregion
    }
}
