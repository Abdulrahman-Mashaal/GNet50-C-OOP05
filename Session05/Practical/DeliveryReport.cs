namespace Session05.Practical
{
    // Works with interfaces, not with concrete classes:
    // any object that implements ITrackable / IInsurable can be passed in,
    // including shipment types that will be added in the future.
    // Dynamic binding: the implementation of the object's real type runs at runtime
    public class DeliveryReport
    {
        #region Methods

        // Prints the tracking status of any trackable shipment
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        // Prints the insurance cost of any insurable shipment, with 2 decimal places.
        // The interface only knows CalculateInsurance(), so the title comes from
        // ShipmentType when the object is a Shipment, otherwise from its class name
        public void PrintInsurance(IInsurable shipment)
        {
            string shipmentType = shipment is Shipment s ? s.ShipmentType : shipment.GetType().Name;
            Console.WriteLine($"{shipmentType} Insurance : {shipment.CalculateInsurance():F2} EGP");
        }

        #endregion
    }
}
