namespace Session05.Practical
{
    // A driver is an independent object: it is created outside the DeliveryCenter
    // and keeps existing even if the center is removed or gets another driver
    public class Driver
    {
        #region Private Fields
        private int _driverId;
        private string _fullName;
        private string _phoneNumber;
        #endregion

        #region Constructors

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            // Valid defaults, kept when an argument is invalid
            _driverId = 1;
            _fullName = "Unknown";
            _phoneNumber = "Unknown";

            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

        #endregion

        #region Properties

        // Must be > 0, invalid value -> keep previous valid value
        public int DriverId
        {
            get { return _driverId; }
            set
            {
                if (value > 0)
                    _driverId = value;
            }
        }

        // Cannot be null, empty or whitespace -> keep previous valid value
        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _fullName = value;
            }
        }

        // Cannot be null, empty or whitespace -> keep previous valid value
        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _phoneNumber = value;
            }
        }

        #endregion
    }
}
