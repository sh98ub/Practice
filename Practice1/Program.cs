// using System;
// using System.Security.Principal;
// class Program
// {
//   public static void Main()
//   {
//    List<Account> accounts=new List<Account>();

//    Console.WriteLine("Enter the account number");
//    string accountNumber=Console.ReadLine();

//    Console.WriteLine("Enter the initial amount");
//    decimal balance=Convert.ToDecimal(Console.ReadLine());

//    Account account=new Account(accountNumber,balance);

//    accounts.Add(account);

//    Console.WriteLine("Enter choice");
//    Console.WriteLine("1. Deposit");
//    Console.WriteLine("2. Withdraw");
//    decimal final=0;

//    int choice=Convert.ToInt32(Console.ReadLine());
//      Console.Write("Enter amount: ");
//         decimal amount = Convert.ToDecimal(Console.ReadLine());

//     if (choice == 1)
//     {
//       final=account.Deposit(amount);
//     }else if (choice == 2)
//     {
//       final=account.Withdraw(amount);
//     }
//     else
//     {
//       Console.WriteLine("Invalid Choice");
//     }

//     Console.WriteLine("all accounts in system");
//     foreach (var acc in accounts)
//     {
//       Console.WriteLine($"{acc.AccountNumber} and the balance is {acc.Balance}");
      
//     }


  
   
    
//   }
// }

using System;
using System.Text;

class Program
{
  public static void Main(){
   
    //   string name="Shubhaam";
    //   // char[] arr=name.ToCharArray();
    //   // Array.Reverse(arr);
      
    //   // string rev=new string(arr);
    //   int count=0;

    //   for(int i = 0; i < name.Length; i++)
    // {
    //   char ch=name[i];
    //   if ("aeiouAEIOU".Contains(ch))
    //   {
    //     count++;
    //   }

    // }

    // string str="oornfrubuobg";
    // string result=" ";
    // foreach (char item in str)
    // {
    //   if (!result.Contains(item))
    //   {
    //     result+=item;
    //   }
      
    // }
    
      
    //   Console.Write(result);

    StringBuilder sb=new StringBuilder();
    sb.Append("shuba");
    sb.Append("Gupta");
        Console.WriteLine(sb);

   // sb.Remove(3,4);
   sb.Insert(5,'m');

    Console.WriteLine(sb);
  }
}