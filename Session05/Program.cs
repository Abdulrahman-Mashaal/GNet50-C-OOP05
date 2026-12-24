using Session05.Practical;

namespace Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");
            Console.WriteLine();

            // 5) Static Constructor: it is never called here. Calling the static method is the first use
            //    of the Shipment class, so the runtime runs the static constructor just before it
            // 6) Static Method: called by the class name, no Shipment object exists yet
            int totalBeforeCreation = Shipment.GetTotalShipmentsCreated();
            Console.WriteLine();

            // 4) Static Field: the counter belongs to the class, so it can be read
            //    by the class name even before any shipment object exists
            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {totalBeforeCreation}");
            Console.WriteLine();

            // a) Create one StandardShipment
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80,
                new DeliveryAddress("Cairo", "Tahrir Street", 10));
            Console.WriteLine("Standard Shipment Created");

            // b) Create one ExpressShipment
            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60,
                new DeliveryAddress("Giza", "Haram Street", 25), 30);
            Console.WriteLine("Express Shipment Created");

            // c) Create one InternationalShipment
            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120,
                new DeliveryAddress("Berlin", "Main Street", 7), "Germany", 100);
            Console.WriteLine("International Shipment Created");

            // Three objects of different types increased the same shared counter
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            // d) Add all shipments to the DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Cairo Delivery Center");
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // e) Print all shipment details
            //    Each object runs its own implementation of the abstract PrintShipment()
            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine();

            center.PrintAllShipments();

            // f) + h) Print the tracking status of every shipment,
            //         stored in an ITrackable[] array (interface polymorphism)
            ITrackable[] trackables = { standard, express, international };
            DeliveryReport report = new DeliveryReport();

            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine("Tracking Status");

            foreach (ITrackable trackable in trackables)
            {
                Console.WriteLine();
                report.PrintShipment(trackable);
            }

            // g) + i) Print the insurance cost of every shipment,
            //         stored in an IInsurable[] array (same call, a different formula per object)
            IInsurable[] insurables = { standard, express, international };

            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine("Insurance");

            foreach (IInsurable insurable in insurables)
            {
                Console.WriteLine();
                report.PrintInsurance(insurable);
            }

            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            // ===== Assignment 05 =====

            // 1) Object Copying: reference assignment vs. an actual copy
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Console.WriteLine();

            // Assignment copies the reference only: both variables point to the same object
            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;

            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");
            Console.WriteLine();

            // One object -> a change through shipment2 is visible through shipment1
            Console.WriteLine("Changing assigned shipment description...");
            shipment2.Description = "Gaming Laptop";
            Console.WriteLine($"Original Description : {shipment1.Description}");
            Console.WriteLine($"Assigned Description : {shipment2.Description}");
            Console.WriteLine();

            // CopyShipment() creates a second object with the same data
            Shipment copiedShipment = shipment1.CopyShipment();

            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Copied Shipment    : {copiedShipment.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, copiedShipment)}");
            Console.WriteLine();

            // Two objects -> a change through the copy does not affect the original
            Console.WriteLine("Changing copied shipment description...");
            copiedShipment.Description = "Tablet";
            Console.WriteLine($"Original Description : {shipment1.Description}");
            Console.WriteLine($"Copied Description   : {copiedShipment.Description}");

            // 2) Shallow Copy: a new Shipment object that shares the same DeliveryAddress
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Shallow Copy", '-');
            Console.WriteLine();

            Shipment shallowCopy = shipment1.ShallowCopy();

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine();

            // The address object is shared -> the original shipment is affected too
            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine();

            // Two different shipments, one address
            Console.WriteLine($"Same Shipment Object        : {ReferenceEquals(shipment1, shallowCopy)}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shallowCopy.Destination)}");

            // 3) Deep Copy: a new Shipment object with its own new DeliveryAddress
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Deep Copy", '-');
            Console.WriteLine();

            // The shallow copy demo changed the original city to Giza, so set it back first
            shipment1.Destination.City = "Cairo";

            Shipment deepCopy = shipment1.DeepCopy();

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine();

            // Each shipment has its own address object -> the original is not affected
            Console.WriteLine("Changing copied shipment address...");
            deepCopy.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine();

            // Two different shipments, two different addresses
            Console.WriteLine($"Same Shipment Object        : {ReferenceEquals(shipment1, deepCopy)}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, deepCopy.Destination)}");

            // 8) Extension Methods: called like normal Shipment methods,
            //    but they are written in the ShipmentExtensions class
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine();

            // SH001 starts as Ready; SH002 is already Out For Delivery and SH003 is Delivered
            standard.UpdateTrackingStatus("In Transit");
            Console.WriteLine();

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}");

            // 9) Partial Class: UpdateTrackingStatus() and GetTrackingStatus() are in Shipment.Tracking.cs,
            //    TrackingCode is in Shipment.cs, but they are used as one class
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            Console.WriteLine();
            standard.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine(standard.GetTrackingStatus());

            // 7) Static Class: DeliveryUtilities is used on the class name, no object is created
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Delivery Center", '-');
            Console.WriteLine();

            // 4 = the three shipments + the one created by CopyShipment()
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            // 10) Partial Method: UpdateTrackingStatus() (Shipment.Tracking.cs) calls
            //     OnTrackingStatusChanged(), whose body is in Shipment.cs
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Partial Method");
            Console.WriteLine();
            standard.UpdateTrackingStatus("Delivered");
            Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");

            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }
    }
}
