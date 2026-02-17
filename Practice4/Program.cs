// // // // // // // // // // // using System;
// // // // // // // // // // // using System.Collections.Generic;

// // // // // // // // // // // class Order
// // // // // // // // // // // {
// // // // // // // // // // //     public int OrderId { get; set; }
// // // // // // // // // // //     public string CustomerName { get; set; }
// // // // // // // // // // //     public string Item { get; set; }

// // // // // // // // // // //     public Stack<Order> AddOrderDetails(int orderId, string customerName, string item)
// // // // // // // // // // //     {
// // // // // // // // // // //         Order order = new Order()
// // // // // // // // // // //         {
// // // // // // // // // // //             OrderId = orderId,
// // // // // // // // // // //             CustomerName = customerName,
// // // // // // // // // // //             Item = item
// // // // // // // // // // //         };
// // // // // // // // // // //         Program.OrderStack.Push(order);
// // // // // // // // // // //         return Program.OrderStack;
// // // // // // // // // // //     }

// // // // // // // // // // //     public string GetOrderDetails()
// // // // // // // // // // //     {
// // // // // // // // // // //         if (Program.OrderStack.Count == 0)
// // // // // // // // // // //             return "No Orders Available";

// // // // // // // // // // //         var data = Program.OrderStack.Peek();
// // // // // // // // // // //         return $"{data.OrderId} {data.CustomerName} {data.Item}";
// // // // // // // // // // //     }

// // // // // // // // // // //     public Stack<Order> RemoveOrderDetails()
// // // // // // // // // // //     {
// // // // // // // // // // //         if (Program.OrderStack.Count > 0)
// // // // // // // // // // //         {
// // // // // // // // // // //             Program.OrderStack.Pop();
// // // // // // // // // // //         }
// // // // // // // // // // //         return Program.OrderStack;
// // // // // // // // // // //     }
// // // // // // // // // // // }

// // // // // // // // // // // class Program
// // // // // // // // // // // {
// // // // // // // // // // //     public static Stack<Order> OrderStack = new Stack<Order>();


// // // // // // // // // // //     public static void Main()
// // // // // // // // // // //     {
// // // // // // // // // // //         Order order = new Order();

// // // // // // // // // // //         Console.WriteLine("Enter the order id");
// // // // // // // // // // //         int orderId = int.Parse(Console.ReadLine());

// // // // // // // // // // //         Console.WriteLine("Enter the customer Name");
// // // // // // // // // // //         string customerName = Console.ReadLine();

// // // // // // // // // // //         Console.WriteLine("Enter the item");
// // // // // // // // // // //         string item = Console.ReadLine();

// // // // // // // // // // //         // Add the new order
// // // // // // // // // // //         order.AddOrderDetails(orderId, customerName, item);

// // // // // // // // // // //         // Display the most recent order details
// // // // // // // // // // //         Console.WriteLine(order.GetOrderDetails());

// // // // // // // // // // //     }
// // // // // // // // // // // }

// // // // // // // // // // using System.Reflection.Metadata;
// // // // // // // // // // using System.Timers;

// // // // // // // // // // class Cab
// // // // // // // // // // {
// // // // // // // // // //   public string BookingID { get; set; }

// // // // // // // // // //   public string CabType { get; set; }

// // // // // // // // // //   public double Distance { get; set; }

// // // // // // // // // //   public int WaitingTime { get; set; }
// // // // // // // // // // }

// // // // // // // // // // class CabDetails : Cab
// // // // // // // // // // {

// // // // // // // // // //   public bool ValidatingID()
// // // // // // // // // //   {
// // // // // // // // // //     string val=BookingID;

// // // // // // // // // //     if (val.Length != 6)
// // // // // // // // // //     {
// // // // // // // // // //       return false;
// // // // // // // // // //     }

// // // // // // // // // //     if(val[0]=='A' && val[1] == 'C' && val[2]=='@' && char.IsLetter(val[3]) && char.IsLetter(val[4]) && char.IsLetter(val[5])  )
// // // // // // // // // //     {
// // // // // // // // // //       return true;
// // // // // // // // // //     }
// // // // // // // // // //     return false;
// // // // // // // // // //   }

// // // // // // // // // //   public double CalaculateFareAmount()
// // // // // // // // // //   {
// // // // // // // // // //     double priceperkm=0;
// // // // // // // // // //     double val=0;

// // // // // // // // // //     if (CabType == "Hatchback")
// // // // // // // // // //     {
// // // // // // // // // //       priceperkm=10;
// // // // // // // // // //     }else if (CabType == "Sedan")
// // // // // // // // // //     {
// // // // // // // // // //       priceperkm=20;
// // // // // // // // // //     }else if (CabType == "SUV")
// // // // // // // // // //     {
// // // // // // // // // //       priceperkm=30;
// // // // // // // // // //     }
// // // // // // // // // //     else
// // // // // // // // // //     {
// // // // // // // // // //       priceperkm=0;
// // // // // // // // // //     }
// // // // // // // // // //     val=Distance*priceperkm+Math.Sqrt(WaitingTime);
// // // // // // // // // //     return Math.Round(val,2);
// // // // // // // // // //   }
// // // // // // // // // // }
// // // // // // // // // // class Program
// // // // // // // // // // {
// // // // // // // // // //   public static void Main()
// // // // // // // // // //   {
// // // // // // // // // //     CabDetails cabDetails=new CabDetails();

// // // // // // // // // //     Console.WriteLine("Enter the user id");

// // // // // // // // // //     string id=Console.ReadLine();
// // // // // // // // // //     cabDetails.BookingID=id;
// // // // // // // // // //     if (cabDetails.ValidatingID())
// // // // // // // // // //     {
// // // // // // // // // //       Console.WriteLine("Enter the cab type");
// // // // // // // // // //       cabDetails.CabType=Console.ReadLine();

// // // // // // // // // //       Console.WriteLine("Enter the details");
// // // // // // // // // //       cabDetails.Distance=double.Parse(Console.ReadLine());

// // // // // // // // // //       Console.WriteLine("Enter the waiting time");
// // // // // // // // // //       cabDetails.WaitingTime=int.Parse(Console.ReadLine());

// // // // // // // // // //       Console.WriteLine(cabDetails.CalaculateFareAmount());
// // // // // // // // // //     }
// // // // // // // // // //     else
// // // // // // // // // //     {
// // // // // // // // // //       Console.WriteLine("Invalid Bookin id");
// // // // // // // // // //     }
// // // // // // // // // //   }
// // // // // // // // // // }


// // // // // // // // // // using System.Text.RegularExpressions;

// // // // // // // // // // class Program
// // // // // // // // // // {

// // // // // // // // // //   public static void Main()
// // // // // // // // // //   {
// // // // // // // // // //     Console.WriteLine("Enter the number");
// // // // // // // // // //     string str=Console.ReadLine();

// // // // // // // // // //     string pat=@"^([1-9]\d{9}|\+\d{2}\s\d{10})$";

// // // // // // // // // //     Console.WriteLine(Regex.IsMatch(str,pat));


// // // // // // // // // //   }
// // // // // // // // // // }
// // // // // // // // // class ArgumentException : Exception
// // // // // // // // // {
// // // // // // // // //   public ArgumentException(string msg) : base(msg)
// // // // // // // // //   {

// // // // // // // // //   }
// // // // // // // // // }
// // // // // // // // // class InvalidOperationException : Exception
// // // // // // // // // {
// // // // // // // // //   public InvalidOperationException(string msg) : base(msg)
// // // // // // // // //   {

// // // // // // // // //   }
// // // // // // // // // }
// // // // // // // // // class Account
// // // // // // // // // {
// // // // // // // // //   public string AccountNumber { get; set; }

// // // // // // // // //   public decimal Balance { get; set; }

// // // // // // // // //   public decimal Deposit(decimal amount)
// // // // // // // // //   {
// // // // // // // // //     try{

// // // // // // // // //       if (amount <= 0)
// // // // // // // // //       {
// // // // // // // // //         throw new ArgumentException("Deposit Amount must be Positive");
// // // // // // // // //       }

// // // // // // // // //         Balance+=amount;



// // // // // // // // //     }

// // // // // // // // //     catch(ArgumentException e)
// // // // // // // // //     {
// // // // // // // // //       Console.WriteLine(e.Message);

// // // // // // // // //     }
// // // // // // // // //      return Balance;


// // // // // // // // //   }
// // // // // // // // //   public decimal Withdraw(decimal amount)
// // // // // // // // //   {

// // // // // // // // //     try
// // // // // // // // //     {
// // // // // // // // //       if (amount <= 0)
// // // // // // // // //       {
// // // // // // // // //         throw new ArgumentException("Withdraw amount must be positive");
// // // // // // // // //       }
// // // // // // // // //       if (amount > Balance)
// // // // // // // // //       {
// // // // // // // // //         throw new InvalidOperationException("Insufficient funds");
// // // // // // // // //       }

// // // // // // // // //        Balance-=amount;



// // // // // // // // //     }
// // // // // // // // //     catch(ArgumentException e)
// // // // // // // // //     {
// // // // // // // // //       Console.WriteLine(e.Message);
// // // // // // // // //     }
// // // // // // // // //     catch(InvalidOperationException e)
// // // // // // // // //     {
// // // // // // // // //       Console.WriteLine(e.Message);
// // // // // // // // //     }
// // // // // // // // //      return Balance;


// // // // // // // // //   }
// // // // // // // // // }

// // // // // // // // // class Program
// // // // // // // // // {
// // // // // // // // //   public static void Main()
// // // // // // // // //   {
// // // // // // // // //     Account account=new Account();

// // // // // // // // //     Console.WriteLine(@"1.Depsoit
// // // // // // // // //     2.Withdraw
// // // // // // // // //     Enter the choice");

// // // // // // // // //     int choice=int.Parse(Console.ReadLine());

// // // // // // // // //     Console.WriteLine("Enter the account number");
// // // // // // // // //     account.AccountNumber=Console.ReadLine();

// // // // // // // // //     Console.WriteLine("Enter the balance");
// // // // // // // // //     account.Balance=decimal.Parse(Console.ReadLine());

// // // // // // // // //     if (choice == 1)
// // // // // // // // //     {
// // // // // // // // //       Console.WriteLine("ENter the amount to be Deposit");
// // // // // // // // //       decimal amount=decimal.Parse(Console.ReadLine());

// // // // // // // // //       Console.WriteLine(account.Deposit(amount));
// // // // // // // // //     }else if (choice == 2)
// // // // // // // // //     {
// // // // // // // // //            Console.WriteLine("ENter the amount to be Witdraw");
// // // // // // // // //            decimal amount=decimal.Parse(Console.ReadLine());
// // // // // // // // //            Console.WriteLine(account.Withdraw(amount));

// // // // // // // // //     }




// // // // // // // // //   }
// // // // // // // // // }
// // // // // // // // class InvalidFlavourException : Exception
// // // // // // // // {
// // // // // // // //   public InvalidFlavourException(string msg) : base(msg)
// // // // // // // //   {

// // // // // // // //   }
// // // // // // // // }
// // // // // // // // class InvalidQuantity : Exception
// // // // // // // // {
// // // // // // // //   public InvalidQuantity(string msg) : base(msg)
// // // // // // // //   {

// // // // // // // //   }
// // // // // // // // }

// // // // // // // // class Cake
// // // // // // // // {
// // // // // // // //   public string Flavour { get; set; }

// // // // // // // //   public int QuantityInKg { get; set; }

// // // // // // // //   public double PricePerKg { get; set; }

// // // // // // // //   public bool CakeOrder()
// // // // // // // //   {
// // // // // // // //     if(Flavour!="Choclate" && Flavour!="Red Velvet" && Flavour != "Vanilla")
// // // // // // // //     {
// // // // // // // //       throw new InvalidFlavourException("Flavour not available. Please select the available flavour");
// // // // // // // //     }

// // // // // // // //     if (QuantityInKg <= 0)
// // // // // // // //     {
// // // // // // // //       throw new InvalidQuantity("Quantity must be greater than zero");
// // // // // // // //     }

// // // // // // // //    return true;
// // // // // // // //   }

// // // // // // // //   public double CalculatePrice()
// // // // // // // //   {
// // // // // // // //     double discount=0;
// // // // // // // //     double Balance=QuantityInKg*PricePerKg;

// // // // // // // //     if (Flavour == "Vanilla")
// // // // // // // //     {
// // // // // // // //       discount= (Balance*3/100.0);
// // // // // // // //     }else if (Flavour == "Choclate")
// // // // // // // //     {
// // // // // // // //             discount= (Balance*5/100.0);


// // // // // // // //     }else if(Flavour=="Read Velvet")
// // // // // // // //     {
// // // // // // // //             discount= (Balance*10/100.0);


// // // // // // // //     }
// // // // // // // //     return Balance-discount;

// // // // // // // //   }
// // // // // // // // }

// // // // // // // // class Program
// // // // // // // // {
// // // // // // // //   public static void Main()
// // // // // // // //   {
// // // // // // // //     Cake cake=new Cake();
// // // // // // // //     Console.WriteLine("Enter the Flavour");
// // // // // // // //     cake.Flavour=Console.ReadLine();
// // // // // // // //     Console.WriteLine("Enter the Quantity in kg");
// // // // // // // //     cake.QuantityInKg=int.Parse(Console.ReadLine());
// // // // // // // //     Console.WriteLine("Enter the price per kg");
// // // // // // // //     cake.PricePerKg=double.Parse(Console.ReadLine());

// // // // // // // //     try
// // // // // // // //     {
// // // // // // // //       if (cake.CakeOrder())
// // // // // // // //       {
// // // // // // // //         Console.WriteLine(cake.CalculatePrice());

// // // // // // // //       }
// // // // // // // //     }catch(InvalidFlavourException e)
// // // // // // // //     {
// // // // // // // //       Console.WriteLine(e.Message);
// // // // // // // //     }
// // // // // // // //     catch(InvalidQuantity e)
// // // // // // // //     {
// // // // // // // //       Console.WriteLine(e.Message);
// // // // // // // //     }

// // // // // // // //   }
// // // // // // // // }
// // // // // // // class InvalidAgeException : Exception
// // // // // // // {
// // // // // // //   public InvalidAgeException(string msg) : base(msg)
// // // // // // //   {

// // // // // // //   }
// // // // // // // }
// // // // // // // class Program
// // // // // // // {
// // // // // // //   public string CheckVotersAge(int age)
// // // // // // //   {
// // // // // // //     if (age >= 18)
// // // // // // //     {
// // // // // // //       return "Voting is eligible";
// // // // // // //     }
// // // // // // //     else
// // // // // // //     {
// // // // // // //       throw new InvalidAgeException("Voting is not eligible");
// // // // // // //     }

// // // // // // //   }

// // // // // // //   public static void Main()
// // // // // // //   {
// // // // // // //     Console.WriteLine("Enter the age");
// // // // // // //     int age=int.Parse(Console.ReadLine());
// // // // // // //     Program p=new Program();

// // // // // // //     try
// // // // // // //     {
// // // // // // //      Console.WriteLine( p.CheckVotersAge(age));
// // // // // // //     }catch(InvalidAgeException e)
// // // // // // //     {
// // // // // // //       Console.WriteLine(e.Message);
// // // // // // //     }
// // // // // // //   }
// // // // // // // }

// // // // // // using System.Collections;
// // // // // // using System.ComponentModel.DataAnnotations;

// // // // // // class Program
// // // // // // {
// // // // // //   public static ArrayList Attendance =new ArrayList()
// // // // // //   {
// // // // // //     "John","Peter","Jacob","Archie","Sophie","Veronica","Elizabeth","Charles"
// // // // // //   };

// // // // // //   public bool RemoveStudent(string name)
// // // // // //   {

// // // // // //     if (Program.Attendance.Contains(name))
// // // // // //     {
// // // // // //       Program.Attendance.Remove(name);
// // // // // //       return true;
// // // // // //     }
// // // // // //       return false;

// // // // // //   }

// // // // // //   public void SortTheAttendance()
// // // // // //   {
// // // // // //     Program.Attendance.Sort();
// // // // // //   }

// // // // // //   public static void Main()
// // // // // //   {


// // // // // //     Console.WriteLine(@"1.Remove Student
// // // // // //                         2.Sort aattendance
// // // // // //                         Enter your Choice" );

// // // // // //                       int choic=int.Parse(Console.ReadLine());
// // // // // //                        Program  p=new Program();

// // // // // //                       if(choic==1){

// // // // // //     Console.WriteLine("Enter the student name to remove");
// // // // // //     string name=Console.ReadLine();

// // // // // //     if (p.RemoveStudent(name))
// // // // // //     {
// // // // // //       Console.WriteLine("Remove Sucesfully");
// // // // // //     }
// // // // // //     else
// // // // // //   {
// // // // // //     Console.WriteLine("Remove Failed");
// // // // // //   }

// // // // // //     }
// // // // // //     else
// // // // // //     {
// // // // // //       p.SortTheAttendance();
// // // // // //     }

// // // // // //      foreach (var item in Program.Attendance)
// // // // // //     {
// // // // // //       Console.WriteLine(item);

// // // // // //     }

// // // // // //   }
// // // // // // }

// // // // // class Case
// // // // // {
// // // // //   public int CaseNo{ get; set; }
// // // // //   public string CaseCode { get; set; }

// // // // //   public string CaseContent { get; set; }

// // // // //   public DateTime Date { get; set; }
// // // // // }

// // // // // class Program
// // // // // {
// // // // //   public static List<Case> CaseFile=new List<Case>()
// // // // //   {
// // // // //     new Case
// // // // //     {
// // // // //         CaseNo = 201,
// // // // //         CaseCode = "CASE201",
// // // // //         CaseContent = "Property dispute case",
// // // // //         Date = new DateTime(01/03/20025)
// // // // //   },
// // // // //   new Case
// // // // //     {
// // // // //         CaseNo = 202,
// // // // //         CaseCode = "CASE202",
// // // // //         CaseContent = "Online scam investigation",
// // // // //         Date = new DateTime(05/03/2025)
// // // // //     }


// // // // //   };

// // // // //   public bool AddToList(Case caseObj)
// // // // //   {
// // // // //     Program.CaseFile.Add(caseObj);
// // // // //     return true;


// // // // //   }

// // // // //   public bool DeleteFromList(int caseNo)
// // // // //   {
// // // // //     foreach (var item in Program.CaseFile)
// // // // //     {

// // // // //       if (item.CaseNo == caseNo)
// // // // //       {

// // // // //         Program.CaseFile.Remove(item);
// // // // //         return true;


// // // // //       }


// // // // //     }
// // // // //     return false;
// // // // //   }

// // // // //   public static void Main()
// // // // //   {
// // // // //     Console.WriteLine(@"1.Add to the list
// // // // //     2.Delete from the list
// // // // //     Enter your choice");
// // // // //     Program p=new Program();

// // // // //     int choic=int.Parse(Console.ReadLine());

// // // // //     if (choic == 1)
// // // // //     {
// // // // //       Console.WriteLine("Enter the case no");
// // // // //       int caseNo=int.Parse(Console.ReadLine());

// // // // //       Console.WriteLine("Enter the case code");
// // // // //       string caseCode=Console.ReadLine();

// // // // //       Console.WriteLine("Enter the case content");
// // // // //       string caseContent=Console.ReadLine();
// // // // //       Console.WriteLine("Enter the date");
// // // // //       DateTime dateTime=DateTime.Parse(Console.ReadLine());
// // // // //       Case case1=new Case()
// // // // //       {
// // // // //         CaseNo=caseNo,
// // // // //         CaseCode=caseCode,
// // // // //         CaseContent=caseContent,
// // // // //         Date=dateTime


// // // // //       };
// // // // //       if (p.AddToList(case1))
// // // // //       {
// // // // //         Console.WriteLine("Added sucessfully");
// // // // //       }
// // // // //       else
// // // // //       {
// // // // //         Console.WriteLine("not added");
// // // // //       }

// // // // //     }
// // // // //     else
// // // // //     {
// // // // //       Console.WriteLine("Enter the case no to delete");
// // // // //       int caseno=int.Parse(Console.ReadLine());
// // // // //       if (p.DeleteFromList(caseno))
// // // // //       {
// // // // //         Console.WriteLine("Deleted sucessfully");
// // // // //       }
// // // // //       else
// // // // //       {
// // // // //         Console.WriteLine("Not deleted");
// // // // //       }
// // // // //     }

// // // // //     foreach (var item in Program.CaseFile)
// // // // //     {
// // // // //       Console.WriteLine($"{item.CaseCode} - {item.CaseCode}- {item.CaseContent}-{item.Date}");

// // // // //     }


// // // // //   }
// // // // // }

// // // // using System.Security.Cryptography.X509Certificates;

// // // // class Course
// // // // {
// // // //   public void AddCourseDetails(string name,int fee)
// // // //   {
// // // //     Program.CourseDetails.Add(name,fee);
// // // //   }

// // // //   public void RemoveCourseDetails(string name)
// // // //   {
// // // //    if(Program.CourseDetails.ContainsKey(name))
// // // //     {
// // // //       Program.CourseDetails.Remove(name);
// // // //     }
// // // //   }

// // // //   public Dictionary<string,int> SortCourseByFee()
// // // //   {
// // // //    Dictionary<string,int> res=Program.CourseDetails.OrderBy(x=>x.Value).ToDictionary(x=>x.Key,x=>x.Value);

// // // //    return res;


// // // //   }
// // // // }
// // // // class Program
// // // // {
// // // //   public static Dictionary<string,int> CourseDetails =new Dictionary<string, int>();

// // // //   public static void Main()
// // // //   {
// // // //     Course course=new Course();



// // // //     while(true)
// // // // {
// // // //       Console.WriteLine(@"1. Add Course Details
// // // // 2. Remove Course Details
// // // // 3. Sort Course By Fee
// // // // 4. Exit
// // // // Enter your choice
// // // // ");
// // // // int choice=int.Parse(Console.ReadLine());

// // // //   if(choice==1){

// // // //     Console.WriteLine("ENter the name");
// // // //     string course1=Console.ReadLine();
// // // //     Console.WriteLine("Enter the fee");

// // // //     int fee=int.Parse(Console.ReadLine());

// // // //     Program.CourseDetails.Add("Bob",1000);
// // // //         Program.CourseDetails.Add("Boobs",2000);


// // // //     course.AddCourseDetails(course1,fee);

// // // //      foreach (var item in Program.CourseDetails)
// // // //     {
// // // //       Console.WriteLine($"{item.Key}---{item.Value}");

// // // //     }
// // // //   }
// // // //  else if(choice==2){
// // // //     Console.WriteLine("Enter the couse you want to delete");
// // // //     string c1=Console.ReadLine();

// // // //    course.RemoveCourseDetails(c1);
// // // //     foreach (var item in Program.CourseDetails)
// // // //     {
// // // //       Console.WriteLine($"{item.Key}---{item.Value}");

// // // //     }

// // // //   }else if (choice == 3)
// // // //       {
// // // //        var res= course.SortCourseByFee();

// // // //        foreach (var item in res)
// // // //        {

// // // //         Console.WriteLine($"{item.Key}---{item.Value}");
// // // //        }


// // // //       }
// // // //       else
// // // //       {
// // // //         break;
// // // //       }


// // // // }
// // // //   }
// // // // }

// // // using System.Runtime.CompilerServices;
// // // using System.Runtime.Serialization;

// // // class Jewllery
// // // {
// // //   public string Id { get; set; }

// // //   public string Type { get; set; }

// // //   public string Material { get; set; }

// // //   public int Price { get; set; }
// // // }

// // // class JwellerUtility
// // // {
// // //   public Dictionary<string, string> GetJwelleryDetails(string id)
// // //   {
// // //     Dictionary<string,string> result=new Dictionary<string, string>();

// // //     foreach (var item in Program.jwelleryDetails)
// // //     {
// // //       if (item.Value.Id == id)
// // //       {
// // //         result.Add(id,$"{item.Value.Type}_{item.Value.Material}");
// // //       }

// // //     }

// // //     return result;
// // //   }

// // //   public Dictionary<string, Jewllery> UpdateJwelleryPrice(string id, int price)
// // //   {

// // //     Dictionary<string, Jewllery> result=new Dictionary<string, Jewllery>();
// // //     foreach (var item in Program.jwelleryDetails)
// // //     {
// // //       if (item.Value.Id == id)
// // //       {
// // //         item.Value.Price=price;
// // //         result.Add(id,item.Value);
// // //       }

// // //     }
// // //     return result;

// // //   }
// // // }
// // // class Program
// // // {
// // // public static Dictionary<int, Jewllery> jwelleryDetails =
// // //     new Dictionary<int, Jewllery>()
// // // {
// // //     { 1, new Jewllery { Id = "J101", Type = "Gold Ring",Material="Gold",  Price = 25000 } },
// // //     { 2, new Jewllery { Id = "J102", Type = "Diamond Chain",Material="Diamond", Price = 75000 } },
// // //     { 3, new Jewllery { Id = "J103", Type = "Silver Bracelet",Material="Silver", Price = 12000 } }
// // // };


// // //   public static void Main()
// // //   {
// // //     JwellerUtility jweller=new JwellerUtility();

// // //     while (true)
// // //     {
// // //       Console.WriteLine(@"1. Get Jewellery Details
// // // 2. Update Price
// // // 3. Exit
// // // Enter your choice
// // // ");
// // // int choice=int.Parse(Console.ReadLine());

// // //       if (choice == 1)
// // //       {
// // //         Console.WriteLine("ENter the jwellery id");
// // //         string id=Console.ReadLine();

// // //         var res=jweller.GetJwelleryDetails(id);

// // //         foreach (var item in res)
// // //         {
// // //           Console.WriteLine($"{item.Key}---{item.Value}");

// // //         }

// // //       }
// // //      else if (choice == 2)
// // //       {
// // //         Console.WriteLine("Enter  the jwellery id");
// // //         string  id=Console.ReadLine();
// // //         Console.WriteLine("Enter the price to update");
// // //         int price=int.Parse(Console.ReadLine());
// // //         var res=jweller.UpdateJwelleryPrice(id,price);

// // //         foreach (var item in res)
// // //         {
// // //           Console.WriteLine($"{item.Key},  {item.Value.Type}, Material {item.Value.Material} Price: {item.Value.Price}");

// // //         }
// // //       }else if (choice == 3)
// // //       {
// // //         break;
// // //       }

// // //     }
// // //   }
// // // }

// // using System.Runtime.CompilerServices;
// // public class Mobile
// // {
// //   public string Model { get; set; }

// //   public string Brand { get; set; }

// //   public int Price { get; set; }
// // }

// // public class MobileUtility : Mobile
// // {
// //   public void AddMobileDetails(string model,string brand,int price)
// //   {
// //     Mobile mobile=new Mobile()
// //     {
// //       Model=model,
// //       Brand=brand,
// //       Price=price

// //     };

// //     Program.mobileDetails.Add(Program.mobileDetails.Count+1,mobile);
// //   }

// //   public SortedDictionary<string,List<Mobile>> GroupMobilesByBrand()
// //   {
// //     SortedDictionary<string,List<Mobile>> result=new SortedDictionary<string, List<Mobile>>();

// //     //List<Mobile> list=new List<Mobile>();

// //     foreach (var item in Program.mobileDetails)
// //     {
// //       string brand=item.Value.Brand;

// //       if (!result.ContainsKey(brand))
// //       {
// //         result[brand]=new List<Mobile>();
// //       }

// //       result[brand].Add(item.Value);





// //     }

// //   return result;
// //   }


// // }
// // class Program
// // {
// //   public static SortedDictionary<int,Mobile> mobileDetails=new SortedDictionary<int, Mobile>();

// //   public static void Main()
// //   {

// //     MobileUtility mobile=new MobileUtility();

// //     while(true){
// //     Console.WriteLine(@"1. Add Mobile Details
// // 2. Group Mobiles By Brand
// // 3. Exit
// // Enter your choice
// // ");

// // int choice=int.Parse(Console.ReadLine());

// //       if (choice == 1)
// //       {
// //         Console.WriteLine("Enter the brand");
// //         string brand=Console.ReadLine();

// //         Console.WriteLine("Enter the mobile");
// //         string model=Console.ReadLine();

// //         Console.WriteLine("ENter the price");
// //         int price=int.Parse(Console.ReadLine());

// //         mobile.AddMobileDetails(brand,model,price);

// //         foreach (var item in Program.mobileDetails)
// //         {
// //           Console.WriteLine($"{item.Key}-- {item.Value.Brand}--{item.Value.Model}--{item.Value.Price}");

// //         }

// //       }else if(choice==2)
// //       {
// //         var res=mobile.GroupMobilesByBrand();

// //         foreach (var item in res)
// //         {
// //           Console.WriteLine($"{item.Key}");

// //           foreach (var mobile1 in item.Value)
// //           {
// //             Console.WriteLine($"{mobile1.Model}");


// //           }

// //         }

// //       }
// //       else
// //       {
// //         break;
// //       }
// //     }

// //   }
// // }
// using System.Collections.Concurrent;

// class Book
// {
//   public int Id { get; set; }

//   public string Name { get; set; }

//   public string Author { get; set; }

//   public Stack<Book> AddBookDetails(int id, string name,string author)
//   {
//     Book book=new Book()
//     {
//       Id=id,
//       Name=name,
//       Author=author
//     };

//     Program.BookStack.Push(book);

//     return Program.BookStack;
//   }

//   public string GetBookDetails()
//   {
//     var res=Program.BookStack.Peek();
//     string ans="";


//       ans=res.Id+""+res.Name+""+res.Author;



//     return ans;
//   }

//   public Stack<Book> RemoveBookDetails()
//   {
//     Program.BookStack.Pop();

//     return Program.BookStack;
//   }
// }

// class Program
// {
//   public static Stack<Book> BookStack { get; set; }=new Stack<Book>();

//   public static void Main()
//   {
//     Book book=new Book();

//     while(true){
//     Console.WriteLine(@"Choose the option 
// 1. Add the collected book details 
// 2. Display the most recently collected book 
// 3. Remove the most recently collected book 
// 4. Exit 
// ");
// int choice=int.Parse(Console.ReadLine());

//       if (choice == 1)
//       {
//         Console.WriteLine("Enter the Book id");

//         int id=int.Parse(Console.ReadLine());

//         Console.WriteLine("Enter the Book name");
//         string name=Console.ReadLine();

//         Console.WriteLine("Enter the book author");
//         string author=Console.ReadLine();

//         var res=book.AddBookDetails(id,name,author);

//         foreach (var item in res)
//         {
//           Console.WriteLine($"{item.Id}--{item.Name}--{item.Author}");

//         }
//       }else if (choice == 2)
//       {
//         Console.WriteLine(book.GetBookDetails());


//       }else if (choice == 3)
//       {
//         var res=book.RemoveBookDetails();

//         foreach (var item in res)
//         {
//           Console.WriteLine($"{item.Id}--{item.Name}--{item.Author}");

//         }
//       }
//       else
//       {
//         break;
//       }
//     }

//   }
// }

class Patient
{
  public int Id { get; set; }

  public string Name { get; set; }

  public string Address { get; set; }

  public Queue<Patient> AddPatientDetails(int id,string name, string address)
  {
    Patient patient=new Patient()
    {
      Id=id,
      Name=name,
      Address=address
    };

    Program.PateintQueue.Enqueue(patient);

    return Program.PateintQueue;
  }

  public string GetPatientDetails()
  {
    string ans="";
    var res=Program.PateintQueue.Peek();

     ans=res.Id+" "+res.Name+" "+res.Address;

    return ans;
  }

  public Queue<Patient> RemovePatientDetails()
  {
    Program.PateintQueue.Dequeue();

    return Program.PateintQueue;
  }
}

class Program
{
  public static Queue<Patient> PateintQueue{ get; set; }=new Queue<Patient>();

  public static void Main()
  {
    Patient patient=new Patient();

    while (true)
    {
      Console.WriteLine(@"1. Patient admission 
2. Display the first admitted patient details 
3. Remove the first admitted patient details 
4. Exit 
");
int choice=int.Parse(Console.ReadLine());

      if (choice == 1)
      {
        Console.WriteLine("Enter the parent id");
        int id=int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the patient name");
        string name=Console.ReadLine();

        Console.WriteLine("ENter the Adresss");
        string address=Console.ReadLine();

      var res=  patient.AddPatientDetails(id,name,address);

      foreach (var item in res)
      {
        Console.WriteLine($"{item.Id}--{item.Name}--{item.Address}");
        
      }
      }
    else  if (choice == 2)
      {
        Console.WriteLine(patient.GetPatientDetails());
      }else if (choice == 3)
      {
        var res=patient.RemovePatientDetails();

        foreach (var item in res)
        {
          Console.WriteLine($"{item.Id}--{item.Name}--{item.Address}");
          
        }
      }
      else
      {
        break;
      }

    }
  }
}