namespace Session05.Practical
{
    // abstract class -> the general idea of a shipment, not a real shipment type.
    // It cannot be instantiated directly:
    // Shipment s = new Shipment("SH001");   // compile error CS0144
    // Only child classes (Standard / Express / International ...) create objects,
    // and they all inherit the shared data and validation rules below.
    // A Shipment reference can still point to any child object (DeliveryCenter, DeliveryHelper)
    public abstract class Shipment
    {
        #region Static Fields

        // static -> belongs to the Shipment class, not to one object:
        // there is only one copy, shared between all shipments of every type.
        // Accessed by the class name: Shipment.TotalShipmentsCreated
        // Its starting value is set in the static constructor
        public static int TotalShipmentsCreated;

        #endregion

        #region Private Fields
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination;
        private string _trackingStatus;
        #endregion

        #region Constructors

        // Static constructor: no access modifier and no parameters, and it cannot be called manually.
        // The runtime calls it once, automatically, before the first shipment object is created
        // or the first static member of Shipment is used
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        // protected -> an abstract class is never created with "new",
        // so its constructors are only called by child classes through base(...)

        // Constructor 1: tracking code only, everything else gets default values
        protected Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        // Constructor 2: all data
        protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            // Start from valid defaults, so if an argument is invalid
            // the setter keeps this default and the object stays valid
            _trackingCode = "N/A";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            _destination = new DeliveryAddress("Unknown", "Unknown", 0);
            _trackingStatus = "Ready";

            // Assign through the properties so the validation rules apply
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

            // Every shipment type reaches this constructor through base(...), and Constructor 1
            // reaches it through this(...), so each new shipment is counted exactly once.
            // MemberwiseClone() does not run constructors, so ShallowCopy() and DeepCopy() are not counted
            TotalShipmentsCreated++;
        }

        #endregion

        #region Properties

        // Read-only from outside: public getter, private setter with validation
        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
                // invalid -> keep previous valid value
            }
        }

        // Read/write with validation
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        // Read/write with validation
        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        // Public getter, private setter
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        // Every shipment has a DeliveryAddress.
        // DeliveryAddress is a class, so the shipment stores a reference to the address object.
        // Cannot be null -> keep previous valid value
        public DeliveryAddress Destination
        {
            get { return _destination; }
            set
            {
                if (value != null)
                    _destination = value;
            }
        }

        // Current status: "Ready", "In Transit", "Out For Delivery" or "Delivered".
        // protected setter -> child classes can set their starting status,
        // other code changes it through UpdateTrackingStatus()
        public string TrackingStatus
        {
            get { return _trackingStatus; }
            protected set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingStatus = value;
            }
        }

        // Abstract property: no body here, every shipment type calculates its own cost.
        // A child class that does not override it will not compile (CS0534)
        public abstract decimal EstimatedCost { get; }

        // Title printed above the shipment details; each child class overrides it.
        // public (read-only) -> DeliveryReport can show which type an insurance value belongs to
        public virtual string ShipmentType
        {
            get { return "Shipment"; }
        }

        #endregion

        #region Static Methods

        // static -> called by the class name, no Shipment object is needed:
        // Shipment.GetTotalShipmentsCreated()
        // It can use static members only. Weight, for example, belongs to one object:
        // return Weight;   // compile error CS0120
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        #endregion

        #region Methods

        // Updates the fee only when newFee > 0
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Changes the tracking status; an empty status is ignored
        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
        }

        // Method overloading: same name, different parameter lists.
        // The compiler picks the version from the arguments (static binding)

        // Version 1: updates the weight only when newWeight > 0
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        // Version 2: updates the weight to newWeight plus the extra packing weight.
        // Both values must be valid, otherwise the previous weight is kept
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                UpdateWeight(newWeight + extraPackingWeight);
        }

        // Abstract method: no body here, every shipment type prints its own information.
        // A child class that does not override it will not compile (CS0534)
        public abstract void PrintShipment();

        // Object copying: creates a NEW shipment object with the same data as this one.
        // Abstract because Shipment itself cannot be created with "new":
        // each shipment type creates a new object of its own type.
        // Compare with: Shipment shipment2 = shipment1;   // copies the reference only, no new object
        public abstract Shipment CopyShipment();

        // Shallow copy: MemberwiseClone() creates a new object of the same real type
        // and copies every field as it is:
        // value types (Weight, DeliveryFee) -> the value is copied
        // reference types (Destination)     -> only the reference is copied,
        // so both shipments share the same DeliveryAddress object
        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        // Deep copy: a new shipment that also gets its own new DeliveryAddress.
        // The other fields are value types or strings (a string never changes after it is created),
        // so DeliveryAddress is the only nested object that needs its own copy
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }

        #endregion
    }
}
