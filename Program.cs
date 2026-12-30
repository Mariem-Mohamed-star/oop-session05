namespace OOP_Session05;
class Program
{
    static void Main()
    {
        #region Theoretical Questions
        //Q1-a) their refrences share the same object
        //b) No, the second object copy the refrence of the first object that is already created 
        //c) copying an object is set the data in it in another object, copy its reference means both references has access to the same object

        //Q2-a)value type members copy the data from the original object and reference types members copy the addresses from refrence type members in the original object
        //b)a new object stores both of value types and reference types values in the original object to assign it as individual object
        //c)copy the addresses from refrence type members in the original object
        //d)take a copy of values in the refrence types in the original object
        //e)if two objects has the same data we can modify sensetive data from one if we modify the other

        //Q3-a)data in the static field is shared between all the instances of a type, instance field is differ from instance to anthor
        //b)method can be accessed by the class without creating an object, No, it require instance from the type
        //c)constructor that is called only once per type used to initialize static members, exected before first using of the type
        //d)class that contain some static members in it and can contain non static too,No ,you can not

        //Q4-a)used to add new methods to the original type without modifying it or make a drivied class from it
        //b)in the old syntax : this
        //c)in static class
        //d)No, it can only access members that any other class can access from the type

        //Q5-a)class is writen in many files but compiler run it as one class
        //b)to be more readable, to allow diffrent team members to extend the class without modifying the other files , to increase maintability and organize large files
        //c)method that it's signature decleared in a class file  and may implement in other class file
        //d)if there is no access modifer there is no errors and the compiler removes it in the run time
        #endregion

        #region Practical
        // assigning one object variable to another: their refrences share the same object, actual copy: copying an object is set the data in it in another object
        Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
        string trackingCode, description, trackingstatus;
        decimal weight = default, deliveryFee = default;
        string City, Street;
        int BuildingNumber = default;
        Console.Write("Tracking Code: ");
        trackingCode = Console.ReadLine();
        Console.Write("Tracking status: ");
        trackingstatus = Console.ReadLine();
        Console.Write("Description: ");
        description = Console.ReadLine();
        Console.Write("Weight: ");
        bool valid = decimal.TryParse(Console.ReadLine(), out decimal w);
        if (valid) weight = w;
        Console.Write("Delivery Fee: ");
        valid = decimal.TryParse(Console.ReadLine(), out decimal d);
        if (valid) deliveryFee = d;
        Console.Write("City: ");
        City = Console.ReadLine();
        Console.Write("Street: ");
        Street = Console.ReadLine();
        Console.Write("BuildingNumber: ");
        valid = int.TryParse(Console.ReadLine(), out int s);
        if (valid) BuildingNumber = s;
        DeliveryAddress destination = new(City, Street, BuildingNumber);
        DeliveryUtilities.PrintSeparator();
        Shipment shipment1 = new StandardShipment(trackingCode,description,weight,deliveryFee,trackingstatus,destination);
        Shipment shipment2 = shipment1.ShallowCopy();
        DeliveryAddress destination2 = new("Giza", Street, BuildingNumber);
        Console.WriteLine("Original Shipment Address Before Shallow copy: " + shipment1.Destination.City);
        Console.WriteLine("Copied Shipment Address Before Shallow copy: " + shipment2.Destination.City);
        shipment2.Destination = destination2 ;
        Console.WriteLine("Original Shipment Address After Shallow copy: " + shipment1.Destination.City);
        Console.WriteLine("Copied Shipment AddressAfter Shallow copy: " + shipment2.Destination.City);
        //address is not affected because it is value type, but if were refrence type in DliveryAddress it will be efffected cause shallowcopy copy refrences not assign the value
        //inside it.
        DeliveryUtilities.PrintSeparator();
        shipment1.Destination = destination;
        shipment2 = shipment1.DeepCopy();
        Console.WriteLine("Original Shipment Address Before Deep copy: " + shipment1.Destination.City);
        Console.WriteLine("Copied Shipment Address Before Deep copy: " + shipment2.Destination.City);
        shipment2.Destination = destination2;
        Console.WriteLine("Original Shipment Address After Deep copy: " + shipment1.Destination.City);
        Console.WriteLine("Copied Shipment Address  After Deep copy: " + shipment2.Destination.City);
        //in run time compiler run the partial classes of the same type as one class so the partial methods belongs to all partial classes of the same type
        Console.WriteLine($"Same DeliveryAddress object: {shipment1.Equals(shipment2)}");
        DeliveryUtilities.PrintSeparator();
        #region CheckList
        // reference assignment between two shipment variables
        shipment1.Destination = destination;
        shipment2 = shipment1;
        //shipment1 share reference with shipment2 , shipment2 do not make new object
        // Shallow Copy using MemberwiseClone()
        shipment2 = shipment1.ShallowCopy();
        //value type members copy the data from the original object and reference types members copy the addresses from refrence type members in the original object without making 
        //new object from DeliveryAddress
        shipment2= shipment2.DeepCopy();
        //a new object stores both of value types and reference types values in the original object to assign it as individual object
        //shipment counter is static so it is shared between all shipments
        //static constructor used to initialize static members , runs automaticlly ,runs before using the first object of the type, runs once per type
        Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine($"Shipment1 summary: {shipment1.GetSummary()}");
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine($"Shipment1 is delivered?  {shipment1.IsDelivered()}");
        //GetSummary(): give full informations about the shipment
        //IsDelivered(): give tracking status to the user
        //partial methods belongs to all partial classes of the same type
        DeliveryUtilities.PrintSeparator();
        shipment1.UpdateTrackingStatus("Delivered");
        #endregion
        #endregion
    }
}