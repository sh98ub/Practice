// // using System;
// // using System.Collections;

// // class Program
// // {
// //   public static void Main(String[] args)
// //   {
// //     // Bank bank=new Bank();
// //     // bank.deposit(1000);
// //     // Console.WriteLine(bank.Withdraw(300));

// //   //   Employee emp=new Employee();
// //   //   emp.CalaculateSalary();
// //   //   Employee ma=new Manager();
// //   //  Console.WriteLine( ma.CalaculateSalary());
// //   //   Employee dev=new Developer();
// //   //   Console.WriteLine(dev.CalaculateSalary());
// // // Shape s=new Circle();
// // // Shape s1=new Rectangle();
// // // Console.WriteLine(s.Area());
// // // Console.WriteLine(s1.Area());

// // // Dunamic_product_prize d=new Dunamic_product_prize();

// // // d.Product();
// // // d.Calcuate();
// // // d.Resize();
// // // d.Sort();
// // // d.DispalyFinal();

// // // Console.WriteLine("Enter the no of Branches");
// // // int n=int.Parse(Console.ReadLine());

// // // Console.WriteLine("Enter the no of monthss");
// // // int m=int.Parse(Console.ReadLine());

// // // int[,] arr=new int[n,m];

// // // Console.WriteLine("Enter the Sales Details: ");

// // // for(int i = 0; i < arr.GetLength(0); i++)
// // //     {
// // //       for(int j = 0; j < arr.GetLength(1); j++)
// // //       {
// // //         arr[i,j]=int.Parse(Console.ReadLine());
// // //       }
// // //     }


// // //     int totalmax=0;

// // //     for(int i = 0; i < arr.GetLength(0); i++)
// // //     {
// // //       int sum=0;
// // //       for(int j = 0; j < arr.GetLength(1); j++)
// // //       {
// // //         sum+=arr[i,j];
// // //       }
// // //       Console.WriteLine("total of the branch "+i+" is "+sum);
// // //       totalmax=Math.Max(totalmax,sum);
// // //     }
// // //     Console.WriteLine("Total highest gross sales is "+totalmax);

// // // Console.WriteLine("Enter the no of transactions: ");
// // // int n=int.Parse(Console.ReadLine());

// // // List<int> list=new List<int>();
// // // Console.WriteLine("Nter the id of trnsactions");

// // // for(int i = 0; i < n; i++)
// // //     {list.Add(int.Parse(Console.ReadLine()));

// // //     }
// // //     HashSet<int> set=new HashSet<int>();
// // //     int count=0;

// // //     for(int i = 0; i < n; i++)
// // //     {
// // //       if (set.Contains(list[i]))
// // //       {
// // //         count++;
// // //       }
// // //       set.Add(list[i]);


// // //     }
// // //     List<int> cleanList=new List<int>(set);

// // //     Console.WriteLine("Total numbers of duplicates are "+count);

// // //         Console.WriteLine("List before cleaning");

// // //         for(int i = 0; i < list.Count(); i++)
// // //     {
// // //       Console.WriteLine(list[i]);
// // //     }
// // //         Console.WriteLine("Total numbers of duplicates are "+count);

// // //      Console.WriteLine("List After cleaning");
// // //          for(int i = 0; i < cleanList.Count(); i++)
// // //     {
// // //       Console.WriteLine(cleanList[i]);
// // //     }

// // // Console.WriteLine("Enter the no of transactions: ");
// // // int n=int.Parse(Console.ReadLine());

// // // Dictionary<int,double> dict=new Dictionary<int, double>();

// // // for(int i = 0; i < n; i++)
// // //     {
// // //       dict.Add(int.Parse(Console.ReadLine()),double.Parse(Console.ReadLine()));
// // //     }

// // //     int avg=30;
// // //     SortedList<int,double> list=new SortedList<int, double>();

// // //    foreach(var i in dict)
// // //     {
// // //       if (i.Key > avg)
// // //       {
// // //         list.Add(i.Key,i.Value);
// // //       }
// // //     }

// // //     foreach(var x in list)
// // //     {
// // //       Console.WriteLine(x.Key+" "+x.Value);
// // //     }
// // // Console.WriteLine("Enter the no values");
// // // int n=int.Parse(Console.ReadLine());

// // // Stack<int> st=new Stack<int>();
// // // Queue<int> q=new Queue<int>();

// // // for(int i = 0; i < n; i++)
// // //     {
// // //       int val=int.Parse(Console.ReadLine());

// // //       st.Push(val);
// // //       q.Enqueue(val);
// // //     }

// // //     while (q.Count > 0)
// // //     {
// // //       Console.WriteLine(q.Dequeue());
// // //     }

// // //     for(int i=0;i<2 && st.Count>0; i++)
// // //     {
// // //       Console.WriteLine(st.Pop());
// // //     }

// // Console.WriteLine("Enter the no of users");
// // int n=int.Parse(Console.ReadLine());

// // Hashtable table=new Hashtable();

// // ArrayList list=new ArrayList();

// // for(int i = 0; i < n; i++)
// //     {
// //       Console.WriteLine("Enter the usersname ");
// //       string name=Console.ReadLine();
// //         Console.WriteLine("Enter the val ");
// //       int val=int.Parse(Console.ReadLine());
// //       table.Add(name,val);
// //       list.Add(name);
// //       list.Add(val);
// //     }

// //     foreach (DictionaryEntry item in table)
// //     {
// //       Console.WriteLine(item.Key+" "+item.Value);

// //     }
// //     foreach (var item in list)
// //     {
// //       Console.WriteLine(item);

// //     }








// //     }










// //   }

// // using System;
// //   class Program
// //   {
// //     public static void Main(string[] args)
// //   {
// //     try
// //     {
// //       CricketMatch match=new CricketMatch();
// //       string values=Console.ReadLine();
// //       string[] arr=values.Split(" ");

// //       for(int i = 0; i < arr.Length; i++)
// //       {
// //         match.AddPlayerScore(int.Parse(arr[i]));
// //       }
// //        int totalScore = match.CalculateScore();
// //             Console.WriteLine("Total score of the cricket team: " + totalScore);

// //     }
// //     catch (ArgumentException ex)
// //         {
// //             Console.WriteLine("Error: " + ex.Message);
// //         }
// //         catch (InvalidOperationException ex)
// //         {
// //             Console.WriteLine("Error: " + ex.Message);
// //         }
// //   }


// //   }

// using System;
// using System.Globalization;
// class Program
// {
//   public static void Main(string[] args)
//   {
//     int res=0;
//     Console.WriteLine("Input the value of 1st array");
//     string str=Console.ReadLine();

//      Console.WriteLine("Input the value of 2nd array");
//     string str1=Console.ReadLine();
//     try{

//     String[] ar=str.Split(" ");

//     string[] ar2=str1.Split(" ");
//     int[] arr=new int[ar.Length];
//     int[] arr2=new int[ar2.Length];

//       if (ar.Length != ar2.Length)
//       {
//         Console.WriteLine(	"Error: Arrays must have the same length for addition.");
//         return;

//       }

//     for(int i = 0; i < ar.Length; i++)
//     {
//       arr[i]=int.Parse(ar[i]);
//       arr2[i]=int.Parse(ar2[i]);
//     }

//     Console.WriteLine("Enter the index ");
//     int j=int.Parse(Console.ReadLine());
//     res=arr[j]+arr2[j];
//     }
//     catch(FormatException e)
//     {
//       Console.WriteLine(e.Message+"Please enter Integer only ");


//     }
//     catch(IndexOutOfRangeException e)
//     {
//       Console.WriteLine(e.Message+" Index out of range for the sum array.");
//     }
//     finally
//     {
//       Console.WriteLine("sum is "+res);
//     }


//   }
// }

// using System;
// using System.Globalization;

// class Program
// {
//   public static void Main()
//   {
//     try{
//     Console.WriteLine("Enter the price ");

//     double price=double.Parse(Console.ReadLine());

//     Console.WriteLine("Enter the Quantity ");

//     int quantity=int.Parse(Console.ReadLine());

//       if (price <= 0)
//       {
//         throw new InvalidPriceException();
//       }

//       if (quantity <= 0)
//       {
//         throw new InvalidQuantityException();
//       }

//       Console.WriteLine("Total cost is "+price*quantity);



    
//     }
//     catch (InvalidPriceException e)
//     {
//       Console.WriteLine(e.Message);
//     }
//     catch(InvalidQuantityException e)
//     {
//       Console.WriteLine(e.Message);
//     }catch(FormatException e)
//     {
//       Console.WriteLine("plese wnter a valid number");
//     }
   
    
//   }
// }

// using System;
// class Program
// {
//   public static void Main()
//   {
//     try
//     {
//       Console.WriteLine("Enter the no of tickets");
//       int ticket=int.Parse(Console.ReadLine());
//       Console.WriteLine("Enter the price of ticket");
//       decimal price=decimal.Parse(Console.ReadLine());

//       if (ticket <= 0)
//       {
//         throw new ArgumentException("Number of tickets must be greater than zero");
//       }
//       if (price <= 0)
//       {
//         throw new ArgumentException("Price per ticket must be greater than zero");
//       }
//               Console.WriteLine("Total cost is "+price*ticket);


//     }catch(ArgumentException e)
//     {
//       Console.WriteLine(e.Message);
//       return;
//     }catch (FormatException e)
//     {
//       Console.WriteLine("Error: Please Enter a valid number ");
//       return;
//     }catch(Exception e)
//     {
//       Console.WriteLine(e.Message);
//       return;
//     }
//   }
// }

using System;
class Program
{
  public static void Main()
  {
    CricketMatch match=new CricketMatch();
    
    
    Console.WriteLine("Enter the Player score");

    string s=Console.ReadLine();

    string[] str=s.Split(" ");

    try
    {
      for(int i = 0; i < str.Length; i++)
      {
        match.AddScore(Convert.ToInt32(str[i]));
        
      }
      Console.WriteLine("Total score of the cricket team: "+match.TotalScore
      ());
    }catch(ArgumentException e)
    {
      Console.WriteLine(e.Message);
    }catch(InvalidOperationException e)
    {
      Console.WriteLine(e.Message);
    }
  }
}