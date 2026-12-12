#region question 1
//a)  What is the difference between Method Overloading and Method Overriding? 
//Method Overloading: using the same method name with different parameters in the same class
//Method Overriding: Changing the implementation of an inherited method in the child class
//b) What is the difference between Static Binding and Dynamic Binding?
//Static Binding: the method to be called is determined at compile time
//Dynamic Binding: the method to be called is determined at runtime
#endregion
#region question 2
//a) What is the purpose of the sealed keyword when applied to a class?
//The sealed keyword prevents a class from being inherited by other classes
//b) What is the difference between a sealed class and a sealed method?
//Sealed Class: prevents other classes from inheriting from it
//Sealed Method: prevents child classes from overriding that method again
//c) Can a sealed method be overridden? Why?
//No, a sealed method cannot be overridden in a further derived class because the sealed keyword prevents further overriding
#endregion
#region question 3
//1  Update the Shipment Class

//using System;

//struct DeliveryAddress
//{
//    public string City;
//    public string Street;
//    public int BuildingNumber;

//    public DeliveryAddress(string city, string street, int number)
//    {
//        City = city;
//        Street = street;
//        BuildingNumber = number;
//    }

//    public string GetFullAddress()
//    {
//        return BuildingNumber + " " + Street + ", " + City;
//    }
//}

//class Shipment
//{
//    private string trackingCode;
//    private string description;
//    private decimal weight;
//    private decimal deliveryFee;

//    public string TrackingCode
//    {
//        get { return trackingCode; }
//    }

//    public string Description
//    {
//        get { return description; }
//        set
//        {
//            if (!string.IsNullOrWhiteSpace(value))
//            {
//                description = value;
//            }
//        }
//    }

//    public decimal Weight
//    {
//        get { return weight; }
//        set
//        {
//            if (value > 0)
//            {
//                weight = value;
//            }
//        }
//    }

//    public decimal DeliveryFee
//    {
//        get { return deliveryFee; }
//        private set
//        {
//            if (value > 0)
//            {
//                deliveryFee = value;
//            }
//        }
//    }

//    public DeliveryAddress Destination { get; set; }

//    public virtual decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + (Weight * 5);
//        }
//    }

//    public Shipment(string code)
//        : this(code, "Unknown", 1, 50,
//            new DeliveryAddress("Unknown", "Unknown", 0))
//    {
//    }

//    public Shipment(string code, string desc, decimal w,
//        decimal fee, DeliveryAddress address)
//    {
//        if (string.IsNullOrWhiteSpace(code) ||
//            string.IsNullOrWhiteSpace(desc) ||
//            w <= 0 || fee <= 0)
//        {
//            throw new ArgumentException("Invalid data");
//        }

//        trackingCode = code;
//        description = desc;
//        weight = w;
//        deliveryFee = fee;
//        Destination = address;
//    }

//    public void UpdateDeliveryFee(decimal newFee)
//    {
//        if (newFee > 0)
//        {
//            DeliveryFee = newFee;
//        }
//    }

//    // First Method - Update Weight
//    public void UpdateWeight(decimal newWeight)
//    {
//        if (newWeight > 0)
//        {
//            Weight = newWeight;
//        }
//    }

//    // Second Method - Add Packing Weight
//    public void UpdateWeight(decimal newWeight, decimal packingWeight)
//    {
//        if (newWeight > 0 && packingWeight >= 0)
//        {
//            Weight = newWeight + packingWeight;
//        }
//    }

//    public virtual void PrintShipment()
//    {
//        Console.WriteLine("Tracking Code: " + TrackingCode);
//        Console.WriteLine("Description: " + Description);
//        Console.WriteLine("Weight: " + Weight);
//        Console.WriteLine("Delivery Fee: " + DeliveryFee);
//        Console.WriteLine("Destination: " + Destination.GetFullAddress());
//        Console.WriteLine("Estimated Cost: " + EstimatedCost);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        DeliveryAddress address =
//            new DeliveryAddress("Cairo", "Tahrir Street", 10);

//        Shipment shipment =
//            new Shipment("SH101", "Books", 3, 100, address);

//        shipment.UpdateWeight(4);

//        shipment.UpdateWeight(5, 2);

//        shipment.PrintShipment();
//    }
//}

#endregion
#region question 4
//Constructor Chaining 

//using System;

//struct DeliveryAddress
//{
//    public string City;
//}

//class Shipment
//{
//    public string TrackingCode;
//    public string Description;
//    public decimal Weight;
//    public decimal DeliveryFee;
//    public DeliveryAddress Destination;

//    public Shipment(string code, string description,
//        decimal weight, decimal fee, DeliveryAddress address)
//    {
//        TrackingCode = code;
//        Description = description;
//        Weight = weight;
//        DeliveryFee = fee;
//        Destination = address;
//    }
//}

//// StandardShipment
//class StandardShipment : Shipment
//{
//    public StandardShipment(string code, string description,
//        decimal weight, decimal fee, DeliveryAddress address)
//        : base(code, description, weight, fee, address)
//    {
//    }
//}

//// ExpressShipment
//class ExpressShipment : Shipment
//{
//    public decimal ExtraFee;

//    public ExpressShipment(string code, string description,
//        decimal weight, decimal fee, DeliveryAddress address,
//        decimal extraFee)
//        : base(code, description, weight, fee, address)
//    {
//        ExtraFee = extraFee;
//    }
//}

//// InternationalShipment
//class InternationalShipment : Shipment
//{
//    public string DestinationCountry;
//    public decimal CustomsFee;

//    public InternationalShipment(string code, string description,
//        decimal weight, decimal fee, DeliveryAddress address,
//        string country, decimal customsFee)
//        : base(code, description, weight, fee, address)
//    {
//        DestinationCountry = country;
//        CustomsFee = customsFee;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        DeliveryAddress address = new DeliveryAddress();
//        address.City = "Cairo";

//        StandardShipment s1 = new StandardShipment(
//            "S1", "Books", 2, 50, address);

//        ExpressShipment s2 = new ExpressShipment(
//            "S2", "Laptop", 3, 100, address, 20);

//        InternationalShipment s3 = new InternationalShipment(
//            "S3", "Phone", 4, 150, address, "USA", 40);

//        Console.WriteLine(s1.TrackingCode);
//        Console.WriteLine(s2.TrackingCode);
//        Console.WriteLine(s3.TrackingCode);
//    }
//}

#endregion
#region question 5
//Override EstimatedCost 

//using System;

//class Shipment
//{
//    public decimal DeliveryFee { get; set; }
//    public decimal Weight { get; set; }

//    public virtual decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + (Weight * 5);
//        }
//    }
//}


//class StandardShipment : Shipment
//{
//}

//class ExpressShipment : Shipment
//{
//    public decimal ExtraFee { get; set; }

//    public override decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + (Weight * 5) + ExtraFee;
//        }
//    }
//}


//class InternationalShipment : Shipment
//{
//    public decimal CustomsFee { get; set; }

//    public override decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + (Weight * 5) + CustomsFee;
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        StandardShipment s1 = new StandardShipment();
//        s1.DeliveryFee = 50;
//        s1.Weight = 2;

//        ExpressShipment s2 = new ExpressShipment();
//        s2.DeliveryFee = 50;
//        s2.Weight = 2;
//        s2.ExtraFee = 20;

//        InternationalShipment s3 = new InternationalShipment();
//        s3.DeliveryFee = 50;
//        s3.Weight = 2;
//        s3.CustomsFee = 30;

//        Console.WriteLine(s1.EstimatedCost);
//        Console.WriteLine(s2.EstimatedCost);
//        Console.WriteLine(s3.EstimatedCost);
//    }
//}


#endregion
#region question 6
// Override PrintShipment() 

//using System;

//class Shipment
//{
//    public string TrackingCode;
//    public string Description;
//    public decimal Weight;
//    public decimal DeliveryFee;

//    public virtual decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + (Weight * 5);
//        }
//    }

//    public virtual void PrintShipment()
//    {
//        Console.WriteLine("Tracking Code: " + TrackingCode);
//        Console.WriteLine("Description: " + Description);
//        Console.WriteLine("Weight: " + Weight);
//        Console.WriteLine("Delivery Fee: " + DeliveryFee);
//        Console.WriteLine("Estimated Cost: " + EstimatedCost);
//    }
//}

//// StandardShipment
//class StandardShipment : Shipment
//{
//    public override void PrintShipment()
//    {
//        base.PrintShipment();
//    }
//}

//// ExpressShipment
//class ExpressShipment : Shipment
//{
//    public decimal ExtraFee;

//    public override decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + (Weight * 5) + ExtraFee;
//        }
//    }

//    public override void PrintShipment()
//    {
//        base.PrintShipment();
//        Console.WriteLine("Extra Fee: " + ExtraFee);
//    }
//}

//// InternationalShipment
//class InternationalShipment : Shipment
//{
//    public string DestinationCountry = "";
//    public decimal CustomsFee;

//    public override decimal EstimatedCost
//    {
//        get
//        {
//            return DeliveryFee + (Weight * 5) + CustomsFee;
//        }
//    }

//    public override void PrintShipment()
//    {
//        base.PrintShipment();
//        Console.WriteLine("Destination Country: " + DestinationCountry);
//        Console.WriteLine("Customs Fee: " + CustomsFee);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        StandardShipment s1 = new StandardShipment();
//        s1.TrackingCode = "S1";
//        s1.Description = "Books";
//        s1.Weight = 2;
//        s1.DeliveryFee = 50;

//        ExpressShipment s2 = new ExpressShipment();
//        s2.TrackingCode = "S2";
//        s2.Description = "Laptop";
//        s2.Weight = 2;
//        s2.DeliveryFee = 50;
//        s2.ExtraFee = 20;

//        InternationalShipment s3 = new InternationalShipment();
//        s3.TrackingCode = "S3";
//        s3.Description = "Phone";
//        s3.Weight = 2;
//        s3.DeliveryFee = 50;
//        s3.DestinationCountry = "USA";
//        s3.CustomsFee = 30;

//        Console.WriteLine("--- Standard Shipment ---");
//        s1.PrintShipment();

//        Console.WriteLine("--- Express Shipment ---");
//        s2.PrintShipment();

//        Console.WriteLine("--- International Shipment ---");
//        s3.PrintShipment();
//    }
//}

#endregion
#region question 7
//5  Class Relationships and   Update DeliveryCenter 

//using System;

//class Shipment
//{
//    public string TrackingCode;
//    public string Description;

//    public Shipment(string code, string desc)
//    {
//        TrackingCode = code;
//        Description = desc;
//    }

//    public virtual void PrintShipment()
//    {
//        Console.WriteLine("Tracking Code: " + TrackingCode);
//        Console.WriteLine("Description: " + Description);
//    }
//}

//class StandardShipment : Shipment
//{
//    public StandardShipment(string code, string desc)
//        : base(code, desc)
//    {
//    }

//    public override void PrintShipment()
//    {
//        base.PrintShipment();
//        Console.WriteLine("Type: Standard");
//    }
//}

//class ExpressShipment : Shipment
//{
//    public decimal ExtraFee;

//    public ExpressShipment(string code, string desc, decimal fee)
//        : base(code, desc)
//    {
//        ExtraFee = fee;
//    }

//    public override void PrintShipment()
//    {
//        base.PrintShipment();
//        Console.WriteLine("Type: Express");
//        Console.WriteLine("Extra Fee: " + ExtraFee);
//    }
//}

//class InternationalShipment : Shipment
//{
//    public string DestinationCountry;

//    public InternationalShipment(string code, string desc, string country)
//        : base(code, desc)
//    {
//        DestinationCountry = country;
//    }

//    public override void PrintShipment()
//    {
//        base.PrintShipment();
//        Console.WriteLine("Type: International");
//        Console.WriteLine("Country: " + DestinationCountry);
//    }
//}

//class DeliveryCenter
//{
//    public string CenterName = "";

//    private Shipment?[] shipments = new Shipment?[20];
//    private int count = 0;

//    public Shipment? this[int index]
//    {
//        get
//        {
//            if (index >= 0 && index < count)
//                return shipments[index];

//            return null;
//        }
//    }

//    public Shipment? this[string code]
//    {
//        get
//        {
//            for (int i = 0; i < count; i++)
//            {
//                if (shipments[i]?.TrackingCode == code)
//                    return shipments[i];
//            }

//            return null;
//        }
//    }

//    public bool AddShipment(Shipment shipment)
//    {
//        if (count < 20)
//        {
//            shipments[count] = shipment;
//            count++;
//            return true;
//        }

//        return false;
//    }

//    public bool RemoveShipment(string code)
//    {
//        for (int i = 0; i < count; i++)
//        {
//            if (shipments[i]?.TrackingCode == code)
//            {
//                for (int j = i; j < count - 1; j++)
//                {
//                    shipments[j] = shipments[j + 1];
//                }

//                shipments[count - 1] = null;
//                count--;

//                return true;
//            }
//        }

//        return false;
//    }

//    public void PrintAllShipments()
//    {
//        for (int i = 0; i < count; i++)
//        {
//            Shipment? shipment = shipments[i];

//            if (shipment != null)
//            {
//                shipment.PrintShipment();
//                Console.WriteLine();
//            }
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        DeliveryCenter center = new DeliveryCenter();
//        center.CenterName = "Cairo Center";

//        StandardShipment s1 =
//            new StandardShipment("S1", "Books");

//        ExpressShipment s2 =
//            new ExpressShipment("S2", "Laptop", 20);

//        InternationalShipment s3 =
//            new InternationalShipment("S3", "Phone", "USA");

//        center.AddShipment(s1);
//        center.AddShipment(s2);
//        center.AddShipment(s3);

//        Console.WriteLine("--- All Shipments ---");
//        center.PrintAllShipments();

//        Console.WriteLine("--- Search ---");

//        Shipment? found = center["S2"];

//        if (found != null)
//        {
//            found.PrintShipment();
//        }

//        Console.WriteLine("--- Remove ---");
//        Console.WriteLine(center.RemoveShipment("S1"));

//        Console.WriteLine("--- Remaining Shipments ---");
//        center.PrintAllShipments();
//    }
//}


#endregion
#region question 8
// Create DeliveryHelper  ,Sealed Class and Sealed Method

//using System;

//class Shipment
//{
//}

//class InternationalShipment : Shipment
//{
//    public virtual void GenerateCustomsReport()
//    {
//        Console.WriteLine("International Customs Report");
//    }
//}

//class PriorityInternationalShipment : InternationalShipment
//{
//    public sealed override void GenerateCustomsReport()
//    {
//        Console.WriteLine("Priority Customs Report");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        PriorityInternationalShipment shipment =
//            new PriorityInternationalShipment();

//        shipment.GenerateCustomsReport();
//    }
//}


#endregion
#region question 9
//  Main() Checklist :

#nullable enable
using System;

struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int number)
    {
        City = city;
        Street = street;
        BuildingNumber = number;
    }
}

class Driver
{
    public int DriverId;
    public string FullName;
    public string PhoneNumber;

    public Driver(int id, string name, string phone)
    {
        DriverId = id;
        FullName = name;
        PhoneNumber = phone;
    }
}

class Shipment
{
    public string TrackingCode;
    public string Description;
    public decimal Weight;
    public decimal DeliveryFee;
    public DeliveryAddress Destination;

    public Shipment(string code, string desc, decimal weight,
        decimal fee, DeliveryAddress address)
    {
        TrackingCode = code;
        Description = desc;
        Weight = weight;
        DeliveryFee = fee;
        Destination = address;
    }

    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5; }
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine("Tracking Code: " + TrackingCode);
        Console.WriteLine("Description: " + Description);
        Console.WriteLine("Weight: " + Weight);
        Console.WriteLine("Delivery Fee: " + DeliveryFee);
        Console.WriteLine("Estimated Cost: " + EstimatedCost);
    }

    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal packingWeight)
    {
        if (newWeight > 0 && packingWeight >= 0)
            Weight = newWeight + packingWeight;
    }
}

class StandardShipment : Shipment
{
    public StandardShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address)
        : base(code, desc, weight, fee, address)
    {
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine("Type: Standard");
    }
}

class ExpressShipment : Shipment
{
    public decimal ExtraFee;

    public ExpressShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address,
        decimal extraFee)
        : base(code, desc, weight, fee, address)
    {
        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + ExtraFee; }
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine("Extra Fee: " + ExtraFee);
    }
}

class InternationalShipment : Shipment
{
    public string DestinationCountry;
    public decimal CustomsFee;

    public InternationalShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address,
        string country, decimal customsFee)
        : base(code, desc, weight, fee, address)
    {
        DestinationCountry = country;
        CustomsFee = customsFee;
    }

    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + CustomsFee; }
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine("Country: " + DestinationCountry);
        Console.WriteLine("Customs Fee: " + CustomsFee);
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine("Customs Report");
    }
}

sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address)
        : base(code, desc, weight, fee, address)
    {
    }
}

class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string code, string desc,
        decimal weight, decimal fee, DeliveryAddress address,
        string country, decimal customsFee)
        : base(code, desc, weight, fee, address, country, customsFee)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine("Priority Customs Report");
    }
}

static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
    }
}

class DeliveryCenter
{
    public string CenterName = "";
    public Driver? Driver { get; set; }

    private Shipment?[] shipments = new Shipment?[20];
    private int count = 0;

    public bool AddShipment(Shipment shipment)
    {
        if (count < 20)
        {
            shipments[count] = shipment;
            count++;
            return true;
        }

        return false;
    }

    public bool RemoveShipment(string code)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i]?.TrackingCode == code)
            {
                for (int j = i; j < count - 1; j++)
                {
                    shipments[j] = shipments[j + 1];
                }

                shipments[count - 1] = null;
                count--;
                return true;
            }
        }

        return false;
    }

    public Shipment? this[int index]
    {
        get
        {
            if (index >= 0 && index < count)
                return shipments[index];

            return null;
        }
    }

    public Shipment? this[string code]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i]?.TrackingCode == code)
                    return shipments[i];
            }

            return null;
        }
    }

    public void PrintAllShipments()
    {
        for (int i = 0; i < count; i++)
        {
            Shipment? shipment = shipments[i];

            if (shipment != null)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }
        }
    }
}

class Program
{
    static void Main()
    {
        // a) Create a Driver
        Driver driver = new Driver(1, "Ahmed", "01012345678");

        // b) Create a DeliveryCenter
        DeliveryCenter center = new DeliveryCenter();
        center.CenterName = "Cairo Center";

        // c) Assign Driver to DeliveryCenter
        center.Driver = driver;

        DeliveryAddress address =
            new DeliveryAddress("Cairo", "Tahrir Street", 15);

        // d) Create StandardShipment
        StandardShipment s1 =
            new StandardShipment("S1", "Books", 2, 50, address);

        // e) Create ExpressShipment
        ExpressShipment s2 =
            new ExpressShipment("S2", "Laptop", 3, 100, address, 20);

        // f) Create InternationalShipment
        InternationalShipment s3 =
            new InternationalShipment("S3", "Phone", 4, 150,
                address, "USA", 40);

        // g) Add all shipments to DeliveryCenter
        center.AddShipment(s1);
        center.AddShipment(s2);
        center.AddShipment(s3);

        // h) Print all shipments
        Console.WriteLine("--- All Shipments ---");
        center.PrintAllShipments();

        // i) Call DeliveryHelper for each shipment
        Console.WriteLine("--- Delivery Helper ---");

        DeliveryHelper.PrintShipmentDetails(s1);
        DeliveryHelper.PrintShipmentDetails(s2);
        DeliveryHelper.PrintShipmentDetails(s3);

        // j) Demonstrate both UpdateWeight methods
        Console.WriteLine("--- Update Weight ---");

        s1.UpdateWeight(4);
        Console.WriteLine(s1.Weight);

        s1.UpdateWeight(5, 2);
        Console.WriteLine(s1.Weight);

        // k) Create mixed Shipment array and print in loop
        Console.WriteLine("--- Mixed Shipments ---");

        Shipment[] allShipments = { s1, s2, s3 };

        foreach (Shipment shipment in allShipments)
        {
            shipment.PrintShipment();
            Console.WriteLine();
        }

        // l) Demonstrate sealed class and sealed method
        Console.WriteLine("--- Sealed Class ---");

        CompletedShipment completed =
            new CompletedShipment("S4", "Delivered Books", 1, 20, address);

        completed.PrintShipment();

        Console.WriteLine("--- Sealed Method ---");

        PriorityInternationalShipment priority =
            new PriorityInternationalShipment(
                "S5", "Documents", 2, 100, address, "USA", 30);

        priority.GenerateCustomsReport();

        
    }
}

#endregion