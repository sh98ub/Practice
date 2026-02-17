// // using System;
// // class Program
// // {
// //   public delegate double CalculateDiscount(double amount);
// //   public static void Main()
// //   {

// //     Console.WriteLine("ENter the cusromer type Regualr/VIP /Premium");
// //     string customer=Console.ReadLine();

// //     Console.WriteLine("Enter the ammount");

// //     double amount=Convert.ToDouble(Console.ReadLine());

// //     if (customer == "Regular")
// //     {
// //       CalculateDiscount cal=RegeularDiscount;
// //       Console.WriteLine(cal(amount));
// //     } else if (customer == "VIP")
// //     {
// //       CalculateDiscount cal=VIPDiscount;
// //       Console.WriteLine(cal(amount));
// //     }else if (customer == "Premium")
// //     {
// //       CalculateDiscount cal=PremiumDiscount;
// //       Console.WriteLine(cal(amount));
// //     }
// //     else
// //     {
// //       Console.WriteLine("Invalid choice");
// //     }

    
// //   }
// //   public  static double RegeularDiscount(double amount)
// //   {
// //     return 0.05*amount;
    
// //   }
// //    public static double VIPDiscount(double amount)
// //   {
// //     return 0.1*amount;
    
// //   }
// //    public static double PremiumDiscount(double amount)
// //   {
// //     return 0.2*amount;
    
// //   }
// // }

// using System;
// using System.Data.Common;
// public delegate bool Validate(string input);
// class Program
// {
//   public static void Main()
//   {
//     Validate validator=ValidateLength;
//     validator+=ValidateCharacter;

//     Console.WriteLine("Enter name");
//     string name="Shu12bham";

//     foreach (Validate v in validator.GetInvocationList())
//     { Console.WriteLine(v(name));

      
//     }


    
//   }

//   public static bool ValidateLength(string input)
//   {
//     if (input.Length < 5)
//     {
//       return false;
//     }
//     return true;
//   }

//   public static bool ValidateCharacter(string input)
//   {
//     foreach(char c in input)
//     {
//       if (char.IsDigit(c))
//       {
//         return false;
//       }
    
//     }
//     return true;
//   }
// }

using System;
using System.Security.Cryptography.X509Certificates;

class Program
{
    public static void Main()
  {


    double val=Convert.ToDouble(Console.ReadLine());
    Func<double, double,double> discount=(x,y)=>x-(x*y/100);

    Console.WriteLine(discount(1000,18));
  }
}