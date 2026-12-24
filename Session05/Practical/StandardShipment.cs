namespace Session05.Practical
{
    // Standard shipment: no additional properties, implements its own cost and output
    // Inherits from the abstract Shipment class (only one base class is allowed)
    // and implements the ITrackable and IInsurable interfaces (a class can implement many interfaces)
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        #region Constructors

        // Constructor chaining: passes all inherited members to the Shipment constructor
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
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
            get { return "Standard Shipment"; }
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

        // Implements ITrackable: a standard shipment is ready and waiting to be picked up
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        // Implements IInsurable: 5% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        // Implements the abstract method: a new StandardShipment with the same data
        public override Shipment CopyShipment()
        {
            return new StandardShipment(TrackingCode, Description, Weight, DeliveryFee, Destination)
            {
                TrackingStatus = TrackingStatus   // the constructor does not receive the status
            };
        }

        #endregion
    }
}
