namespace Session05.Practical
{
    // International shipment: adds a destination country and a customs fee
    // Inherits from the abstract Shipment class and implements the ITrackable and IInsurable interfaces.
    // PriorityInternationalShipment inherits these implementations too
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        #region Private Fields
        private string _destinationCountry;
        private decimal _customsFee;
        #endregion

        #region Constructors

        // Constructor chaining: inherited members go to the Shipment constructor,
        // then the new properties are set here
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _destinationCountry = "Unknown";   // valid default
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
            // Starting status, the same as the sentence in GetTrackingStatus()
            TrackingStatus = "Delivered";
        }

        #endregion

        #region Properties

        // Cannot be null, empty or whitespace -> keep previous valid value
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }

        // Must be >= 0, invalid value -> keep previous valid value (default 0)
        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }

        // Implements the abstract property: DeliveryFee + (Weight × 5) + CustomsFee
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public override string ShipmentType
        {
            get { return "International Shipment"; }
        }

        #endregion

        #region Methods

        // Implements the abstract method: Tracking Code + Destination Country + Estimated Cost
        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }

        // Implements ITrackable: the international shipment has reached its destination
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        // Implements IInsurable: 12% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        // virtual -> child classes can override it with their own report
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Description        : {Description}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee        : {CustomsFee} EGP");
        }

        // Implements the abstract method: a new InternationalShipment with the same data
        public override Shipment CopyShipment()
        {
            return new InternationalShipment(TrackingCode, Description, Weight, DeliveryFee, Destination, DestinationCountry, CustomsFee)
            {
                TrackingStatus = TrackingStatus   // the constructor does not receive the status
            };
        }

        #endregion
    }
}
