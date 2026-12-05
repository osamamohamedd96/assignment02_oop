using System;
namespace assignment02_oop
{
   
    public struct DeliveryAddress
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
            return BuildingNumber + " " + Street + ", " + City;
        }
    }

    
    public class Shipment
    {
        private string trackingCode = "UNKNOWN";
        private string description = "Unknown";
        private decimal weight = 1;
        private decimal deliveryFee = 50;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

       
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
        }

        public Shipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee,
            DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine("Tracking Code     : " + TrackingCode);
            Console.WriteLine("Description       : " + Description);
            Console.WriteLine("Weight            : " + Weight + " KG");
            Console.WriteLine("Delivery Fee      : " + DeliveryFee + " EGP");
            Console.WriteLine("Estimated Cost    : " + EstimatedCost + " EGP");
        }
    }
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nStandard Shipment\n");
            base.PrintShipment();
        }
    }
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }
        public ExpressShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee,
            DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment\n");
            Console.WriteLine("Tracking Code     : " + TrackingCode);
            Console.WriteLine("Description       : " + Description);
            Console.WriteLine("Weight            : " + Weight + " KG");
            Console.WriteLine("Delivery Fee      : " + DeliveryFee + " EGP");
            Console.WriteLine("Extra Fee         : " + ExtraFee + " EGP");
            Console.WriteLine("Estimated Cost    : " + EstimatedCost + " EGP");
        }
    }
    public class InternationalShipment : Shipment
    {
        private string destinationCountry = "Unknown";
        private decimal customsFee;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public InternationalShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee,
            DeliveryAddress destination, string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment\n");
            Console.WriteLine("Tracking Code       : " + TrackingCode);
            Console.WriteLine("Description         : " + Description);
            Console.WriteLine("Weight              : " + Weight + " KG");
            Console.WriteLine("Delivery Fee        : " + DeliveryFee + " EGP");
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Customs Fee         : " + CustomsFee + " EGP");
            Console.WriteLine("Estimated Cost      : " + EstimatedCost + " EGP");
        }
    }
    public class DeliveryCenter
    {
        public string CenterName { get; set; }

        private Shipment[] Shipments;
        private int count;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            Shipments = new Shipment[20];
            count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return Shipments[index];

                return null;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (Shipments[i].TrackingCode == trackingCode)
                        return Shipments[i];
                }

                return null;
            }
        }

        public void AddShipment(Shipment shipment)
        {
            if (count < 20 && shipment != null)
            {
                Shipments[count] = shipment;
                count++;
                Console.WriteLine("Shipment Added Successfully.");
            }
            else
            {
                Console.WriteLine("Cannot Add Shipment.");
            }
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (Shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        Shipments[j] = Shipments[j + 1];
                    }

                    count--;
                    Shipments[count] = null;

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("Delivery Center : " + CenterName);
            Console.WriteLine("======================================");

            for (int i = 0; i < count; i++)
            {
                Shipments[i].PrintShipment();

                Console.WriteLine("--------------------------------------");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            /*    Answer the following questions:
            a) What is the difference between a Class and a Struct?
                1) Class is a refrence type , Struct value type
                2) Classes support inheritance, Structs do not support class inheritance
                3) Class objects are stored as references, Struct variables contain their own values
            b) Why are classes more suitable than structs for large applications?
                Because classes support inheritance, polymorphism, and reference sharing, making code easier to organize, reuse, and maintain in large application
            */
            #endregion
            #region Q2
            /*   public class Shipment
           {
               public string TrackingCode { get; set; }
           }

           public class ExpressShipment : Shipment
           {
               public decimal ExtraFee { get; set; }
           }
            a) Which class is the parent class?
             ans : Shipment
            b) Which class is the child class?
             ans : ExpressShipment
             c) What members are inherited by ExpressShipment?
             ans : TrackingCode
             d) Why is inheritance better than duplicating the same code in multiple classes?
             ans : Inheritance allows code reuse, reduces duplication, and makes the application easier to maintain
             */
            #endregion
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);
            Console.WriteLine("\nEnter Standard Shipment Data");

            Console.Write("Tracking Code: ");
            string code1 = Console.ReadLine();

            Console.Write("Description: ");
            string desc1 = Console.ReadLine();

            decimal weight1;
            Console.Write("Weight: ");
            while (!decimal.TryParse(Console.ReadLine(), out weight1) || weight1 <= 0)
            {
                Console.Write("Enter a valid weight: ");
            }

            decimal fee1;
            Console.Write("Delivery Fee: ");
            while (!decimal.TryParse(Console.ReadLine(), out fee1) || fee1 <= 0)
            {
                Console.Write("Enter a valid fee: ");
            }

            Console.Write("City: ");
            string city1 = Console.ReadLine();

            Console.Write("Street: ");
            string street1 = Console.ReadLine();

            int building1;
            Console.Write("Building Number: ");
            while (!int.TryParse(Console.ReadLine(), out building1) || building1 <= 0)
            {
                Console.Write("Enter a valid building number: ");
            }

            DeliveryAddress address1 =
                new DeliveryAddress(city1, street1, building1);

            StandardShipment standard =
                new StandardShipment(code1, desc1, weight1, fee1, address1);

            Console.WriteLine("\nEnter Express Shipment Data");

            Console.Write("Tracking Code: ");
            string code2 = Console.ReadLine();

            Console.Write("Description: ");
            string desc2 = Console.ReadLine();

            decimal weight2;
            Console.Write("Weight: ");
            while (!decimal.TryParse(Console.ReadLine(), out weight2) || weight2 <= 0)
            {
                Console.Write("Enter a valid weight: ");
            }

            decimal fee2;
            Console.Write("Delivery Fee: ");
            while (!decimal.TryParse(Console.ReadLine(), out fee2) || fee2 <= 0)
            {
                Console.Write("Enter a valid fee: ");
            }

            Console.Write("City: ");
            string city2 = Console.ReadLine();

            Console.Write("Street: ");
            string street2 = Console.ReadLine();

            int building2;
            Console.Write("Building Number: ");
            while (!int.TryParse(Console.ReadLine(), out building2) || building2 <= 0)
            {
                Console.Write("Enter a valid building number: ");
            }

            decimal extraFee;
            Console.Write("Extra Fee: ");
            while (!decimal.TryParse(Console.ReadLine(), out extraFee) || extraFee < 0)
            {
                Console.Write("Enter a valid extra fee: ");
            }

            DeliveryAddress address2 =
                new DeliveryAddress(city2, street2, building2);

            ExpressShipment express =
                new ExpressShipment(code2, desc2, weight2, fee2, address2, extraFee);


            Console.WriteLine("\nEnter International Shipment Data");

            Console.Write("Tracking Code: ");
            string code3 = Console.ReadLine();

            Console.Write("Description: ");
            string desc3 = Console.ReadLine();

            decimal weight3;
            Console.Write("Weight: ");
            while (!decimal.TryParse(Console.ReadLine(), out weight3) || weight3 <= 0)
            {
                Console.Write("Enter a valid weight: ");
            }

            decimal fee3;
            Console.Write("Delivery Fee: ");
            while (!decimal.TryParse(Console.ReadLine(), out fee3) || fee3 <= 0)
            {
                Console.Write("Enter a valid fee: ");
            }

            Console.Write("City: ");
            string city3 = Console.ReadLine();

            Console.Write("Street: ");
            string street3 = Console.ReadLine();

            int building3;
            Console.Write("Building Number: ");
            while (!int.TryParse(Console.ReadLine(), out building3) || building3 <= 0)
            {
                Console.Write("Enter a valid building number: ");
            }

            Console.Write("Destination Country: ");
            string country = Console.ReadLine();

            decimal customsFee;
            Console.Write("Customs Fee: ");
            while (!decimal.TryParse(Console.ReadLine(), out customsFee) || customsFee < 0)
            {
                Console.Write("Enter a valid customs fee: ");
            }

            DeliveryAddress address3 =
                new DeliveryAddress(city3, street3, building3);

            InternationalShipment international =
                new InternationalShipment(code3, desc3, weight3, fee3,
                    address3, country, customsFee);
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();


            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found Successfully.");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }
         
            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            Console.WriteLine("\nRemaining Shipments");
            center.PrintAllShipments();
        }
    }
}
