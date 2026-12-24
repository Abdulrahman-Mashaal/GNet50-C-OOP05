namespace Session05.Practical
{
    // class (reference type) -> a shipment stores a reference to its address object,
    // so two shipments can point to the same address (Shallow Copy).
    // It was a struct before: a struct is always copied by value and can never be shared
    public class DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
}
