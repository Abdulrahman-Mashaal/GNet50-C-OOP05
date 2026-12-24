namespace Session05.Practical
{
    // static class: no objects are created from it, the method is called on the class name
    public static class DeliveryHelper
    {
        // Accepts any shipment type through the base class reference.
        // Dynamic binding: the override of the object's real type runs at runtime
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }
}
