namespace Session05.Practical
{
    // Express shipment: adds an extra fee to the estimated cost
    // Inherits from the abstract Shipment class and implements the ITrackable and IInsurable interfaces
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        #region Private Fields
        private decimal _extraFee;
        #endregion

        #region Constructors

        // Constructor chaining: inherited members go to the Shipment constructor,
        // then ExtraFee is set here
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
            // Starting status, the same as the sentence in GetTrackingStatus()
            TrackingStatus = "Out For Delivery";
        }

        #endregion

        #region Properties

        // Must be >= 0, invalid value -> keep previous valid value (default 0)
        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        // Implements the abstract property: DeliveryFee + (Weight × 5) + ExtraFee
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public override string ShipmentType
        {
            get { return "Express Shipment"; }
        }

        #endregion

        #region Methods

        // Implements the abstract method: Tracking Code + Extra Fee + Estimated Cost
        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        // Implements ITrackable: an express shipment is already on its way
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        // Implements IInsurable: 8% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        // Implements the abstract method: a new ExpressShipment with the same data
        public override Shipment CopyShipment()
        {
            return new ExpressShipment(TrackingCode, Description, Weight, DeliveryFee, Destination, ExtraFee)
            {
                TrackingStatus = TrackingStatus   // the constructor does not receive the status
            };
        }

        #endregion
    }
}
