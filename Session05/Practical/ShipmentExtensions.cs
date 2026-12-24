namespace Session05.Practical
{
    // Extension methods must be static methods inside a static class.
    // "this" before the first parameter tells the compiler which type is extended,
    // so they are called as if they were written inside Shipment: shipment.GetSummary().
    // They can use the public members of Shipment only, not its private fields
    public static class ShipmentExtensions
    {
        // Tracking Code | Shipment Type | Weight | Tracking Status
        public static string GetSummary(this Shipment shipment)
        {
            // "Standard Shipment" -> "Standard"
            string type = shipment.ShipmentType.Replace(" Shipment", "");
            return $"{shipment.TrackingCode} | {type} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        // true only when the tracking status is Delivered
        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.TrackingStatus == "Delivered";
        }
    }
}
