namespace Session05.Practical
{
    // Priority international shipment: an international shipment with its own customs report.
    // The class is not sealed, so other classes can still inherit from it
    public class PriorityInternationalShipment : InternationalShipment
    {
        #region Constructors

        // Constructor chaining: passes all inherited members to the InternationalShipment constructor
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        #endregion

        #region Properties

        public override string ShipmentType
        {
            get { return "Priority International Shipment"; }
        }

        #endregion

        #region Methods

        // sealed override -> this is the last version of the method.
        // A class that inherits from PriorityInternationalShipment can call it but not override it:
        // public override void GenerateCustomsReport() { }   // compile error CS0239
        public sealed override void GenerateCustomsReport()
        {
            base.GenerateCustomsReport();
            Console.WriteLine("Clearance: Priority");
        }

        // Overrides the inherited version, so the copy keeps its real type: a new PriorityInternationalShipment with the same data
        public override Shipment CopyShipment()
        {
            return new PriorityInternationalShipment(TrackingCode, Description, Weight, DeliveryFee, Destination, DestinationCountry, CustomsFee)
            {
                TrackingStatus = TrackingStatus   // the constructor does not receive the status
            };
        }

        #endregion
    }
}
