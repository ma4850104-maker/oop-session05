/*
 Q1: Object Copying
a) What happens when you assign one object variable to another?

Both variables refer to the same object in memory.

b) Does assigning one object to another create a new object? Explain.

No, it copies the reference, not the actual object.

c) What is the difference between copying an object and copying its reference?
- Copying reference: Both variables point to the same object.
- Copying object: Creates a new object with separate identity.

Q2: Shallow Copy vs Deep Copy

a) What is a Shallow Copy?

It creates a new object but copies references of reference-type members.

b) What is a Deep Copy?

It creates a new object and separate copies of its reference-type members.

c) What happens to reference-type members in Shallow Copy?

Both objects share the same reference-type members.

d) What happens to reference-type members in Deep Copy?

Each object has its own separate reference-type members.

e) Give one situation where Deep Copy would be safer.

When copying a shipment, changing the copied delivery address should not affect the original shipment.

Q3: Static Members

a) What is a static field?

A static field belongs to the class and is shared between all objects. An instance field belongs to each object separately.

b) What is a static method? Can it directly access instance members?

A static method belongs to the class. No, it cannot directly access instance members.

c) What is a static constructor?

It initializes static data and runs automatically once before the class is first used.

d) What is a static class? Can you create an object from it?

A static class contains only static members. No, you cannot create an object from it.

Q4: Extension Methods

a) What is an Extension Method?

It adds a new method to an existing class without changing its original code.

b) What keyword must be used in the first parameter?

this

c) Where must an Extension Method be declared?

Inside a static class.

d) Can an Extension Method access private members?

No, it cannot directly access private members.

Q5: Partial Classes and Partial Methods

a) What is a Partial Class?

It allows one class to be divided into multiple files.

b) Why would a developer split one class into multiple files?

To organize code and make it easier to read and maintain.

c) What is a Partial Method?

A method declared in one part of a partial class and implemented in another part.

d) What happens if a declared partial method has no implementation?

A traditional private partial void method without an implementation is removed by the compiler, along with its calls.
*/


using System;
public class DeliveryAddress
{
    public string City { get; set; }
    public string Country { get; set; }

    public DeliveryAddress(string city, string country)
    {
        City = city;
        Country = country;
    }
}

public partial class Shipment
{
    public string TrackingCode { get; set; }
    public string ShipmentType { get; set; }
    public decimal Weight { get; set; }
    public DeliveryAddress Destination { get; set; }

    public static int TotalShipmentsCreated;

    static Shipment()
    {
        TotalShipmentsCreated = 0;
        Console.WriteLine("Shipment System Initialized");
    }

    public Shipment(string code, string type,
        decimal weight, string city, string country)
    {
        TrackingCode = code;
        ShipmentType = type;
        Weight = weight;

        Destination = new DeliveryAddress(city, country);

        TrackingStatus = "In Transit";

        TotalShipmentsCreated++;
    }

    public Shipment CopyShipment()
    {
        Shipment copy = new Shipment(
            TrackingCode,
            ShipmentType,
            Weight,
            Destination.City,
            Destination.Country
        );

        copy.TrackingStatus = TrackingStatus;

        return copy;
    }

    public Shipment ShallowCopy()
    {
        Shipment copy = (Shipment)this.MemberwiseClone();

        TotalShipmentsCreated++;

        return copy;
    }

    public Shipment DeepCopy()
    {
        Shipment copy = new Shipment(
            TrackingCode,
            ShipmentType,
            Weight,
            Destination.City,
            Destination.Country
        );

        copy.TrackingStatus = TrackingStatus;

        return copy;
    }

    public static int GetTotalShipmentsCreated()
    {
        return TotalShipmentsCreated;
    }

    public decimal EstimatedCost()
    {
        return Weight * 10;
    }

    public void PrintShipment()
    {
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Shipment Type: " + ShipmentType);
        Console.WriteLine("Weight: " + Weight);
        Console.WriteLine("City: " + Destination.City);
        Console.WriteLine("Country: " + Destination.Country);
        Console.WriteLine("Status: " + TrackingStatus);
        Console.WriteLine("Cost: " + EstimatedCost());
    }
}



public partial class Shipment
{
    public string TrackingStatus { get; set; }

    partial void OnTrackingStatusChanged(string newStatus);

    public string GetTrackingStatus()
    {
        return TrackingStatus;
    }

    public void UpdateTrackingStatus(string newStatus)
    {
        TrackingStatus = newStatus;

        OnTrackingStatusChanged(newStatus);
    }
}
public partial class Shipment
{
    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine(
            "Tracking status changed to: " + newStatus
        );
    }
}
public static class DeliveryUtilities
{
    public static void PrintSeparator()
    {
          }

    public static void PrintSystemTitle()
    {
        PrintSeparator();
        Console.WriteLine("Delivery Center");
        PrintSeparator();
    }
}

public static class ShipmentExtensions
{
    public static string GetSummary(this Shipment shipment)
    {
        return shipment.TrackingCode + " | " +
               shipment.ShipmentType + " | " +
               shipment.Weight + " KG | " +
               shipment.TrackingStatus;
    }

    public static bool IsDelivered(this Shipment shipment)
    {
        return shipment.TrackingStatus == "Delivered";
    }
}

class Program
{
    static void Main(string[] args)
    {
        DeliveryUtilities.PrintSystemTitle();


        Console.WriteLine("Creating Shipments...");

        Shipment shipment1 = new Shipment(
            "SH001", "Standard", 3, "Cairo", "Egypt");

        Shipment shipment2 = new Shipment(
            "SH002", "Express", 2, "Cairo", "Egypt");

        Shipment shipment3 = new Shipment(
            "SH003", "International", 8, "Cairo", "Egypt");

        Console.WriteLine();

        Console.WriteLine("Total Shipments Created: " +
            Shipment.GetTotalShipmentsCreated());



        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Object Copying");
        DeliveryUtilities.PrintSeparator();

        Shipment shipment4 = shipment1;

        Console.WriteLine("Original Shipment: " +
            shipment1.TrackingCode);

        Console.WriteLine("Assigned Shipment: " +
            shipment4.TrackingCode);

        Console.WriteLine("Same Object: " +
            Object.ReferenceEquals(shipment1, shipment4));

        Shipment copiedShipment = shipment1.CopyShipment();

        Console.WriteLine("Same Object After Copy: " +
            Object.ReferenceEquals(shipment1, copiedShipment));

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Shallow Copy");
        DeliveryUtilities.PrintSeparator();

        shipment1.Destination.City = "Cairo";

        Shipment shallow = shipment1.ShallowCopy();

        Console.WriteLine("Original Address: " +
            shipment1.Destination.City);

        Console.WriteLine("Copied Address: " +
            shallow.Destination.City);

        Console.WriteLine("Changing copied address...");

        shallow.Destination.City = "Giza";

        Console.WriteLine("Original Address: " +
            shipment1.Destination.City);

        Console.WriteLine("Copied Address: " +
            shallow.Destination.City);

        Console.WriteLine("Same Address Object: " +
            Object.ReferenceEquals(
                shipment1.Destination,
                shallow.Destination));

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Deep Copy");
        DeliveryUtilities.PrintSeparator();

        shipment1.Destination.City = "Cairo";

        Shipment deep = shipment1.DeepCopy();

        Console.WriteLine("Original Address: " +
            shipment1.Destination.City);

        Console.WriteLine("Copied Address: " +
            deep.Destination.City);

        Console.WriteLine("Changing copied address...");

        deep.Destination.City = "Giza";

        Console.WriteLine("Original Address: " +
            shipment1.Destination.City);

        Console.WriteLine("Copied Address: " +
            deep.Destination.City);

        Console.WriteLine("Same Address Object: " +
            Object.ReferenceEquals(
                shipment1.Destination,
                deep.Destination));

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Extension Methods");
        DeliveryUtilities.PrintSeparator();

        shipment2.UpdateTrackingStatus("Out For Delivery");
        shipment3.UpdateTrackingStatus("Delivered");

        Console.WriteLine(shipment1.GetSummary());
        Console.WriteLine(shipment2.GetSummary());
        Console.WriteLine(shipment3.GetSummary());

        Console.WriteLine();

        Console.WriteLine("SH001 Is Delivered: " +
            shipment1.IsDelivered());

        Console.WriteLine("SH003 Is Delivered: " +
            shipment3.IsDelivered());



        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Tracking Status");
        DeliveryUtilities.PrintSeparator();

        shipment2.UpdateTrackingStatus("Out For Delivery");

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Static Utilities");
        DeliveryUtilities.PrintSeparator();

        DeliveryUtilities.PrintSystemTitle();

        Console.WriteLine("Total Shipments Created: " +
            Shipment.GetTotalShipmentsCreated());


        // Partial Method

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Partial Method");
        DeliveryUtilities.PrintSeparator();

        shipment3.UpdateTrackingStatus("Delivered");



        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Assignment Completed");
        DeliveryUtilities.PrintSeparator();
    }
}
