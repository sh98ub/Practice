// using System;
// class Temperatur
// {
//   public static void Main(string[] args)
//   {
  

//     try
//     {
//        Console.WriteLine("Enter the temperature");
//       double temp=double.Parse(Console.ReadLine());
//       Console.WriteLine("Enter to COnvert F/C");

//       string convert=Console.ReadLine();

//       if (convert == "F")
//       {
//         double val=(temp-32)*5.0/9;
//         Console.WriteLine("Temperature in Celcius  : "+val);

//       }else if (convert == "C")
//       {
//         double val=(temp*9/5)+32;

//         Console.WriteLine("Temperature in Farhenihit: "+val);
//       }
//       else
//       {
//         Console.WriteLine("Invalid conversion type. Please enter 'F' or 'C' ");
//       }
     

      


//     }
//     catch(FormatException e)
//     {
//       Console.WriteLine("Error invalid input provided");
//       Console.WriteLine("Exception Meassge: "+e.Message);
      
//     }
    

   
//   }
// }