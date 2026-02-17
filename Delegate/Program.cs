// using System;
// class Program
// {
//   public static void Main()
//   {
//     int num;
//     Console.WriteLine("Enter the grade od the students");
//     string val=Console.ReadLine();
//     if(int.TryParse(val,out num))
//     {
//       //we are creating object

//       Student student=new Student();

//       // we are subscribing the event

//       student.Getchanged+=Ongradechange;
//       //after after subscribing event trigers 
//       student.UpdateGrade(num);


//     }
//     else
//     {
//       Console.WriteLine("Invalid Grade");
//     }
    
//   }

//   public static void Ongradechange(int newGrade)
//   {
//     Console.WriteLine("Grade changed to "+newGrade);
//   }
// }

// using System;

// class Program
// {
//     // Methods must be static to access inside Main
//     public static double AddNum(double num1, double num2)
//     {
//         return num1 + num2;
//     }

//     public static double SubNum(double num1, double num2)
//     {
//         return num1 - num2;
//     }

//     public static double MulNum(double num1, double num2)
//     {
//         return num1 * num2;
//     }

//     public static double DivNum(double num1, double num2)
//     {
//         try
//         {
//             return num1 / num2;
//         }
//         catch
//         {
//             return 0;
//         }
//     }

//     // Delegate returning double
//     public delegate double ArithmeticOperation(double num1, double num2);

//     public static void Main()
//     {
//         Console.Write("Enter number 1: ");
//         bool valid1 = double.TryParse(Console.ReadLine(), out double num1);

//         Console.Write("Enter number 2: ");
//         bool valid2 = double.TryParse(Console.ReadLine(), out double num2);

//         if (!valid1 || !valid2)
//         {
//             Console.WriteLine("Invalid number input.");
//             return;
//         }

//         Console.Write("Enter operation (add, sub, mul, div): ");
//         string op = Console.ReadLine().ToLower();

//         // Creating delegate objects
//         ArithmeticOperation delAdd = AddNum;
//         ArithmeticOperation delSub = SubNum;
//         ArithmeticOperation delMul = MulNum;
//         ArithmeticOperation delDiv = DivNum;

//         double result = 0;

//         if (op == "add")
//             result = delAdd(num1, num2);

//         else if (op == "sub")
//             result = delSub(num1, num2);

//         else if (op == "mul")
//             result = delMul(num1, num2);

//         else if (op == "div")
//             result = delDiv(num1, num2);

//         else
//         {
//             Console.WriteLine("Invalid operation.");
//             return;
//         }

//         Console.WriteLine("Result: " + result);
//     }
// }

using System;

class Program
{


  public static void Main()
  {

      Action<string> printReversedString=(str)=>Reversetring(str);

  Func<string, bool> isPalindrome = (str) =>
  {
    int low=0;
    int high=str.Length-1;

    while (low < high)
    {
      if (str[low] != str[high])
      {
        return false;
      }
      low++;
      high--;
    }
    return true;
  };
    Console.WriteLine("Enter an operation (reverse or palindrome)");

    string op=Console.ReadLine();
   
   Console.WriteLine("Enter the string");
   string str=Console.ReadLine();

    if (op == "reverse")
    {
      printReversedString(str);
    }else if (op == "palindrome")
    {
      bool result=isPalindrome(str);
      Console.WriteLine("Is palindrom"+result);
    }
    else
    {
      Console.WriteLine("Invalid Input");
    }



    

    
  }

  public static void Reversetring(string str)
  {
for(int i = str.Length - 1; i >= 0; i--)
    {
      Console.Write(str[i]);
    }
    Console.WriteLine();
  }
  }

