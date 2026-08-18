namespace C48_G01_OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ==========================================
            // Create Driver
            // ==========================================

            Driver driver = new Driver(
                1,
                "Ahmed Mohamed",
                "01012345678");


            // ==========================================
            // Create Delivery Center
            // ==========================================

            DeliveryCenter center = new DeliveryCenter();

            center.CenterName = "Delivery Center";

            // Aggregation
            center.Driver = driver;


            // ==========================================
            // Create Delivery Addresses
            // ==========================================

            DeliveryAddress address1 = new DeliveryAddress(
                "Cairo",
                "Nasr City",
                10);

            DeliveryAddress address2 = new DeliveryAddress(
                "Giza",
                "Dokki",
                20);

            DeliveryAddress address3 = new DeliveryAddress(
                "Germany",
                "Berlin",
                30);


            // ==========================================
            // Create Standard Shipment
            // ==========================================

            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                address1);


            // ==========================================
            // Create Express Shipment
            // ==========================================

            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                address2,
                30);


            // ==========================================
            // Create International Shipment
            // ==========================================

            InternationalShipment international =
                new InternationalShipment(
                    "SH003",
                    "Television",
                    8,
                    120,
                    address3,
                    "Germany",
                    100);


            // ==========================================
            // Add Shipments
            // ==========================================

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            // ==========================================
            // Print All Shipments
            // Dynamic Binding
            // ==========================================

            center.PrintAllShipments();


            // ==========================================
            // Delivery Helper
            // ==========================================

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");

            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("Standard Shipment Printed Successfully.");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("Express Shipment Printed Successfully.");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("International Shipment Printed Successfully.");


            // ==========================================
            // Update Weight - Method Overloading
            // ==========================================

            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine();

            double originalWeight = standard.Weight;

            // Overload 1
            standard.UpdateWeight(5);

            Console.WriteLine(
                $"Original Weight : {originalWeight} KG");

            Console.WriteLine(
                $"Updated Weight : {standard.Weight} KG");

            // Overload 2
            standard.UpdateWeight(5, 0.5);

            Console.WriteLine(
                $"Updated Weight After Packing : {standard.Weight} KG");


            // ==========================================
            // Shipment[] - Mixed Types
            // Dynamic Binding
            // ==========================================

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine();

            Shipment[] shipments =
            {
        standard,
        express,
        international
    };

            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }


            // ==========================================
            // Sealed Class Demonstration
            // ==========================================

            Console.WriteLine("==========================================");
            Console.WriteLine("Sealed Class Demonstration");
            Console.WriteLine();

            CompletedShipment completed =
                new CompletedShipment(
                    "SH004",
                    "Tablet",
                    2,
                    70,
                    address1);

            completed.PrintShipment();

            // CompletedShipment is sealed,
            // so no class can inherit from it.


            // ==========================================
            // Sealed Method Demonstration
            // ==========================================

            Console.WriteLine("==========================================");
            Console.WriteLine("Sealed Method Demonstration");
            Console.WriteLine();

            PriorityInternationalShipment priority =
                new PriorityInternationalShipment(
                    "SH005",
                    "Camera",
                    4,
                    90,
                    address2,
                    "UK",
                    40);

            priority.GenerateCustomsReport();

            // GenerateCustomsReport() is sealed,
            // so it cannot be overridden again.


            // ==========================================
            // End
            // ==========================================

            Console.WriteLine("==========================================");

            Console.ReadKey();
        }
    }
}
