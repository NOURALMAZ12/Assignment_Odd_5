using System;
using System.Collections.Generic;

// =====================================================
// Assignment 04 - Interfaces
// =====================================================

// Q4 & Q5 - Interfaces

public interface ITrackable
{
    string GetTrackingStatus();
}

public interface IInsurable
{
    decimal CalculateInsurance();
}


// =====================================================
// Delivery Address
// =====================================================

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


// =====================================================
// Q1, Q2, Q3 - Partial Shipment Class
// =====================================================

// Q9 - Shipment.cs

public abstract partial class Shipment : ITrackable, IInsurable
{
    public string TrackingCode { get; }
    public string Description { get; }
    public decimal Weight { get; }
    public decimal DeliveryFee { get; }

    public DeliveryAddress Destination { get; private set; }

    protected Shipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Tracking code is required");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required");

        if (weight <= 0)
            throw new ArgumentException("Weight must be positive");

        if (fee < 0)
            throw new ArgumentException("Fee cannot be negative");

        TrackingCode = code;
        Description = description;
        Weight = weight;
        DeliveryFee = fee;

        Destination = destination ??
            throw new ArgumentNullException(nameof(destination));

        TotalShipmentsCreated++;
    }

    public abstract decimal EstimatedCost { get; }

    public abstract void PrintShipment();

    public abstract decimal CalculateInsurance();
}


// Q9 - Shipment.Tracking.cs

public abstract partial class Shipment
{
    public string Status { get; set; } = "Ready";

    public string GetTrackingStatus()
    {
        string verb = Status == "Delivered" ? "has been" : "is";

        return $"Shipment {TrackingCode} {verb} {Status}.";
    }

    public void UpdateTrackingStatus(string newStatus)
    {
        Status = newStatus;

        OnTrackingStatusChanged(newStatus);
    }

    // Q10 - Partial Method Declaration

    partial void OnTrackingStatusChanged(string newStatus);
}


// Q10 - Shipment.Events.cs

public abstract partial class Shipment
{
    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine(
            $"Tracking status changed to: {newStatus}");
    }
}


// =====================================================
// Q1, Q2, Q3 - Shipment Types
// =====================================================

// Standard Shipment

public class StandardShipment : Shipment
{
    public StandardShipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress destination)
        : base(code, description, weight, fee, destination)
    {
    }

    public override decimal EstimatedCost =>
        DeliveryFee + Weight * 5;

    public override decimal CalculateInsurance() =>
        EstimatedCost * 0.05m;

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Destination: {Destination.City}, {Destination.Country}");
        Console.WriteLine($"Status: {Status}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
    }
}


// Express Shipment

public class ExpressShipment : Shipment
{
    public decimal ExtraFee { get; }

    public ExpressShipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress destination,
        decimal extraFee)
        : base(code, description, weight, fee, destination)
    {
        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost =>
        DeliveryFee + Weight * 5 + ExtraFee;

    public override decimal CalculateInsurance() =>
        EstimatedCost * 0.08m;

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Destination: {Destination.City}, {Destination.Country}");
        Console.WriteLine($"Status: {Status}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
    }
}


// International Shipment

public class InternationalShipment : Shipment
{
    public decimal CustomsFee { get; }

    public InternationalShipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress destination,
        decimal customsFee)
        : base(code, description, weight, fee, destination)
    {
        CustomsFee = customsFee;
    }

    public override decimal EstimatedCost =>
        DeliveryFee + Weight * 5 + CustomsFee;

    public override decimal CalculateInsurance() =>
        EstimatedCost * 0.12m;

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Destination: {Destination.City}, {Destination.Country}");
        Console.WriteLine($"Status: {Status}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
    }
}


// =====================================================
// Assignment 04 - Delivery Report
// =====================================================

// Q6 - DeliveryReport

public class DeliveryReport
{
    public void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    public void PrintInsurance(IInsurable shipment)
    {
        Console.WriteLine(
            $"Insurance: {shipment.CalculateInsurance()}");
    }
}


// =====================================================
// Assignment 04 - Delivery Center
// =====================================================

// Q7 - DeliveryCenter

public class DeliveryCenter
{
    private List<Shipment> shipments = new List<Shipment>();

    public void AddShipment(Shipment shipment)
    {
        shipments.Add(shipment);
    }

    public void PrintAll()
    {
        foreach (Shipment shipment in shipments)
        {
            shipment.PrintShipment();
            Console.WriteLine("------------------------------");
        }
    }

    public void PrintTrackingStatuses()
    {
        foreach (Shipment shipment in shipments)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }
    }
}


// =====================================================
// Q1, Q2, Q3 - Object Copying
// =====================================================

// Shipment.Copy.cs

public abstract partial class Shipment
{
    // Q2 - Shallow Copy

    public Shipment ShallowCopy()
    {
        return (Shipment)MemberwiseClone();
    }

    // Q3 - Deep Copy

    public Shipment DeepCopy()
    {
        var copy = (Shipment)MemberwiseClone();

        copy.Destination = new DeliveryAddress(
            Destination.City,
            Destination.Country);

        return copy;
    }

    // Q1 - Copy Shipment

    public Shipment CopyShipment()
    {
        return DeepCopy();
    }
}


// =====================================================
// Q4, Q5, Q6 - Static Members
// =====================================================

// Shipment.Static.cs

public abstract partial class Shipment
{
    private static int TotalShipmentsCreated;

    // Q5 - Static Constructor

    static Shipment()
    {
        TotalShipmentsCreated = 0;

        Console.WriteLine("Shipment System Initialized");
    }

    // Q6 - Static Method

    public static int GetTotalShipmentsCreated()
    {
        return TotalShipmentsCreated;
    }
}


// =====================================================
// Q7 - Static Class DeliveryUtilities
// =====================================================

public static class DeliveryUtilities
{
    public static void PrintSeparator(char c = '=')
    {
        Console.WriteLine(new string(c, 42));
    }

    public static void PrintSystemTitle(string title)
    {
        PrintSeparator();

        Console.WriteLine(title);

        PrintSeparator();
    }
}


// =====================================================
// Q8 - Extension Methods
// =====================================================

public static class ShipmentExtensions
{
    public static string GetSummary(this Shipment shipment)
    {
        return
            $"{shipment.TrackingCode} | " +
            $"{shipment.GetType().Name.Replace("Shipment", "")} | " +
            $"{shipment.Weight} KG | {shipment.Status}";
    }

    public static bool IsDelivered(this Shipment shipment)
    {
        return shipment.Status == "Delivered";
    }
}


// =====================================================
// Q11 - Main Method
// =====================================================

class Program
{
    static void Main()
    {
        // Static Class

        DeliveryUtilities.PrintSystemTitle(
            "Smart Delivery Management System");

        // First use of Shipment - Static Constructor runs

        Console.WriteLine(
            $"Total before creating: {Shipment.GetTotalShipmentsCreated()}");


        // Create Shipments

        var s1 = new StandardShipment(
            "SH001",
            "Laptop",
            3,
            80,
            new DeliveryAddress("Cairo", "Egypt"));

        var s2 = new ExpressShipment(
            "SH002",
            "Phone",
            2,
            60,
            new DeliveryAddress("Giza", "Egypt"),
            30);

        var s3 = new InternationalShipment(
            "SH003",
            "Parts",
            8,
            150,
            new DeliveryAddress("Berlin", "Germany"),
            70);


        Console.WriteLine(
            $"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");


        // =============================================
        // Q1 - Object Copying / Reference Assignment
        // =============================================

        Shipment assigned = s1;

        DeliveryUtilities.PrintSystemTitle("Object Copying");

        Console.WriteLine(
            $"Same Object: {ReferenceEquals(s1, assigned)}");

        Console.WriteLine(
            $"CopyShipment same object: {ReferenceEquals(s1, s1.CopyShipment())}");


        // =============================================
        // Q2 - Shallow Copy
        // =============================================

        DeliveryUtilities.PrintSystemTitle("Shallow Copy");

        Demo(s1, s1.ShallowCopy());

        // Restore original address

        s1.Destination.City = "Cairo";


        // =============================================
        // Q3 - Deep Copy
        // =============================================

        DeliveryUtilities.PrintSystemTitle("Deep Copy");

        Demo(s1, s1.DeepCopy());


        // =============================================
        // Assignment 04 Functionality
        // =============================================

        s2.Status = "Out For Delivery";

        s3.Status = "Delivered";

        var center = new DeliveryCenter();

        var report = new DeliveryReport();

        DeliveryUtilities.PrintSystemTitle("Delivery Center");

        foreach (var s in new Shipment[] { s1, s2, s3 })
        {
            center.AddShipment(s);
        }

        center.PrintAll();

        center.PrintTrackingStatuses();


        // ITrackable Array

        ITrackable[] trackables = { s1, s2, s3 };

        foreach (var t in trackables)
        {
            report.PrintShipment(t);
        }


        // IInsurable Array

        IInsurable[] insurables = { s1, s2, s3 };

        foreach (var i in insurables)
        {
            report.PrintInsurance(i);
        }


        // =============================================
        // Q10 - Partial Method
        // =============================================

        DeliveryUtilities.PrintSystemTitle("Partial Method");

        s1.UpdateTrackingStatus("In Transit");


        // =============================================
        // Q8 - Extension Methods
        // =============================================

        DeliveryUtilities.PrintSystemTitle("Extension Methods");

        foreach (var s in new Shipment[] { s1, s2, s3 })
        {
            Console.WriteLine(s.GetSummary());
        }

        Console.WriteLine(
            $"SH001 Is Delivered: {s1.IsDelivered()}");

        Console.WriteLine(
            $"SH003 Is Delivered: {s3.IsDelivered()}");


        // Total Shipments

        Console.WriteLine(
            $"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");


        DeliveryUtilities.PrintSystemTitle("Assignment Completed");
    }


    // =============================================
    // Demo Method - Shallow & Deep Copy
    // =============================================

    static void Demo(Shipment original, Shipment copy)
    {
        Print();

        Console.WriteLine("Changing copied shipment address...");

        copy.Destination.City = "Giza";

        Print();

        Console.WriteLine(
            $"Same DeliveryAddress Object: " +
            $"{ReferenceEquals(original.Destination, copy.Destination)}");


        void Print()
        {
            Console.WriteLine(
                $"Original Shipment Address: {original.Destination.City}\n" +
                $"Copied Shipment Address:   {copy.Destination.City}");
        }
    }
}