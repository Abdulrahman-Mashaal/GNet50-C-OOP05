namespace Session05.Practical
{
    public class DeliveryCenter
    {
        #region Constants
        private const int MaxShipments = 20;
        #endregion

        #region Private Fields
        private string _centerName;

        // Private array: can hold any shipment type (Standard / Express / International)
        private Shipment?[] _shipments = new Shipment?[MaxShipments];
        #endregion

        #region Constructors

        public DeliveryCenter(string centerName)
        {
            _centerName = "Unknown";   // valid default
            CenterName = centerName;
        }

        #endregion

        #region Properties

        // Cannot be null, empty or whitespace -> keep previous valid value
        public string CenterName
        {
            get { return _centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _centerName = value;
            }
        }

        // Aggregation: the center only refers to a driver that was created outside it.
        // null -> no driver assigned yet
        public Driver? Driver { get; set; }

        #endregion

        #region Indexers

        // Integer indexer: get/set a shipment by position
        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return null;            // invalid index -> null
                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= _shipments.Length)
                    return;                 // invalid index -> do nothing
                _shipments[index] = value;
            }
        }

        // String indexer: first shipment with a matching tracking code, or null
        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
                        return _shipments[i];
                }
                return null;
            }
        }

        #endregion

        #region Methods

        // Adds the shipment to the first empty position; false when the center is full
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        // Searches for a shipment by its tracking code.
        // Found -> remove it and return true, otherwise return false
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
                {
                    _shipments[i] = null;   // the free slot can be reused by AddShipment
                    return true;
                }
            }
            return false;
        }

        // Prints all stored shipments, skipping empty positions
        public void PrintAllShipments()
        {
            bool isFirst = true;
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                    continue;

                if (!isFirst)
                    Console.WriteLine("\n----------------------------------------\n");

                _shipments[i]!.PrintShipment();
                isFirst = false;
            }

            if (isFirst)
                Console.WriteLine("No shipments stored.");
        }

        // Prints the tracking status of every stored shipment through the ITrackable interface.
        // The declared type is the interface (fixed at compile time), but GetTrackingStatus()
        // of the object's real type runs at runtime (dynamic binding through the interface).
        // A shipment type that does not implement ITrackable is skipped
        public void PrintTrackingStatuses()
        {
            bool isFirst = true;
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] is not ITrackable trackable)
                    continue;   // empty position or not trackable

                if (!isFirst)
                    Console.WriteLine();

                Console.WriteLine(trackable.GetTrackingStatus());
                isFirst = false;
            }

            if (isFirst)
                Console.WriteLine("No trackable shipments stored.");
        }

        #endregion
    }
}
