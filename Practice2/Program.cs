// using System;

// class Program
// {
//   public static void Main()
//   {
//     Console.WriteLine("ENter the tier Basic/Premium/Elite");
//     string Tier=Console.ReadLine();

//     Console.WriteLine("Enter the duration");
//     int Duration=Convert.ToInt32(Console.ReadLine());
    
//     Console.WriteLine("Enter tthe price");
//     double Price=Convert.ToDouble(Console.ReadLine());

//     Membership membership=new Membership(Tier,Duration,Price);
//     try
//     {
//       membership.ValidateEnrollment();
//       double val=membership.CalaculateBill();
//     Console.WriteLine("Sucess full enrollment "+val.ToString("F2"));
//     }catch(InvalidTierException e)
//     {
//       Console.WriteLine(e.Message);
//     }catch(Exception e)
//     {
//       Console.WriteLine(e.Message);
//     }
    

    
//   }
// }


// using System;

// class Program
// {
//   public static void Main()
//   {
//     ShipmentDetails ship=new ShipmentDetails();
//     Console.WriteLine("Enter the ShipmentCode");
//     ship.ShipmentCode=Console.ReadLine();
//     if (ship.ValidateShipmentCode())
//     {
//       Console.WriteLine("Enter the TransportMode");
//       ship.TransportMode=Console.ReadLine();

//             Console.WriteLine("Enter the Weight");
//             ship.Weight=Convert.ToDouble(Console.ReadLine());

//                   Console.WriteLine("Enter the StorageDays");
//                   ship.StorageDays=Convert.ToInt32(Console.ReadLine());

//       Console.WriteLine("Total cost is "+ship.CalaculateTotal());



//     }

//   }
  
// }

// using System;
// using System.Security.Claims;
// class Program
// {
//   public static Choclate CalaculateDiscountedPrice(Choclate choclate)
//   {
//     double discount=0;
//     if (choclate.Flavour == "Dark")
//     {
//       discount=.18;
//     }else if (choclate.Flavour == "Milk")
//     {
//       discount=.12;
//     }
//     else
//     {
//       discount=.06;
//     }
//     choclate.TotalPrice=choclate.Quantity*choclate.PricePerUnit;
//     choclate.DiscountedPrice=choclate.TotalPrice-(choclate.TotalPrice*discount);

//     return choclate;
//   }
//   public static void Main()
//   {
//     Choclate choclate=new Choclate();

//     Console.WriteLine("Enter the choclate Flavour-Dark /Milk /White");
//     choclate.Flavour=Console.ReadLine();
//         Console.WriteLine("Enter the choclate Quantity");
//         choclate.Quantity=Convert.ToInt32(Console.ReadLine());
//             Console.WriteLine("Enter the choclate PricePerUnit");

//             choclate.PricePerUnit=Convert.ToInt32(Console.ReadLine());
//     if (choclate.ValidateChoclateFlavour())
//     {
//       Choclate choclate1=Program.CalaculateDiscountedPrice(choclate);
//       Console.WriteLine("Flavour is "+choclate1.Flavour);
//        Console.WriteLine("Quantity is "+choclate1.Quantity);

//       Console.WriteLine("PricePerUnit is "+choclate1.PricePerUnit);
//       Console.WriteLine("Total Price is "+choclate1.TotalPrice);
//       Console.WriteLine("DiscountedPrice is "+choclate1.DiscountedPrice);

//     }
//     else
//     {
//       Console.WriteLine("Invalid Flavour");
//     }
    
//   }
// }