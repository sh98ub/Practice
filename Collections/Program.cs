// // // // using System;
// // // // using System.Collections;

// // // // class Program
// // // // {

// // // //   private static bool IsValidName(string name)
// // // //   {
// // // //     return !string.IsNullOrEmpty(name);
// // // //   }

// // // //   private static bool IsNameInCollection(ArrayList studentNames, string name)
// // // //   {
// // // //     foreach (string item in studentNames)
// // // //         {
// // // //             if (item.Equals(name, StringComparison.OrdinalIgnoreCase))
// // // //             {
// // // //                 return true; 
// // // //             }
// // // //         }
// // // //         return false;
// // // //   }
// // // //   private static void DisplayStudentNames(ArrayList studentNames)
// // // //   {
// // // //     foreach (var item in studentNames)
// // // //     {
// // // //       Console.WriteLine(item);
// // // //     }

// // // //   }
// // // //   public static void Main()
// // // //   {
// // // //     Program p=new Program();
// // // //     ArrayList list=new ArrayList();
// // // //     Console.WriteLine("Enter the student name");

// // // //     while (true)
// // // //     {
// // // //       string str=Console.ReadLine();
// // // //       if (str == "stop")
// // // //       {
// // // //         break;
// // // //       }

// // // //       if (Program.IsValidName(str))
// // // //       {
// // // //         if (!Program.IsNameInCollection(list,str))
// // // //         {
// // // //            list.Add(str);

// // // //            Console.WriteLine(str+" is added to the list");

// // // //         }
// // // //         else
// // // //         {
// // // //           Console.WriteLine(str+" is already exist");
// // // //         }

// // // //       }
// // // //       else{


// // // //     }


// // // //   }
// // // //     Program.DisplayStudentNames(list);

// // // // }
// // // // }

// // // using System;
// // // using System.Collections;
// // // using System.IO.Compression;
// // // using System.Reflection.Metadata;
// // // class Program
// // // {
// // //   public static     ArrayList list=new ArrayList();

// // //   public static void AddNumbers()
// // //   {
// // //      Console.WriteLine("Enter thr number to add");
// // //       int n=Convert.ToInt32(Console.ReadLine());
// // //       list.Add(n);

// // //   }

// // //   public static void RemoveNumbers()
// // //   {
// // //     Console.WriteLine("Enter the number to remove");
// // //       int a=int.Parse(Console.ReadLine());

// // //       if (list.Contains(a))
// // //       {
// // //         list.Remove(a);
// // //       }
// // //       else
// // //       {
// // //         Console.WriteLine("Number does not exist");
// // //       }
// // //   }
// // //   public static void display(ArrayList list)
// // //   {
// // //     foreach (var item in list)
// // //       {
// // //         Console.Write(item+" ");

// // //       }
// // //       Console.ReadLine();

// // //   }
// // //   public static void Main()
// // //   {

// // //     while(true){
// // //     Console.WriteLine("Enter your option •	add/	remove/	display/ exit ");

// // //     string str=Console.ReadLine();

// // //     if (str == "add"){
// // //       Program.AddNumbers();


// // //     }else if(str== "remove")
// // //     {
// // //       Program.RemoveNumbers();

// // //     }else if (str == "display")
// // //     {
// // //       Program.display(list);


// // //     }
// // //     else if (str == "exit")
// // //     {
// // //       break;
// // //     }
// // //     }
// // //   }
// // // }

// // // using System;
// // // using System.Collections;
// // // using System.Threading.Tasks.Dataflow;
// // // class Program
// // // {
// // //   public static void Main()
// // //   {
// // //     //Album album=new Album();
// // //     ArrayList list=new ArrayList();

// // //     while(true){

// // //       Console.WriteLine("Entter the title name");
// // //       string title=Console.ReadLine();

// // //       Console.WriteLine("ENter the artist name");
// // //       string artist=Console.ReadLine();

// // //       if(title=="exit"|| artist == "exit")
// // //       {
// // //         break;
// // //       }




// // //   list.Add(new Album(title,artist));

// // //   }

// // //   Console.WriteLine("Dispaly the album");

// // //   foreach (Album item in list)
// // //   {
// // //     Console.WriteLine(item.Title+" "+item.Artist);

// // //   }
// // //   }
// // // }

// // using System;
// // using System.Data.Common;
// // using System.Runtime.InteropServices;
// // class Program
// // {
// //   public static void Main()
// //   {

// //     List<Student> students=new List<Student>();
// //     students.Add(new Student{ name="Shubham", id=4, course="hindi"});

// //   foreach (Student s in students)
// //         {
// //             Console.WriteLine($"{s.id} - {s.name} - {s.course}");
// //         }
// //   }


// // }

// // using System;
// // class Program
// // {
// //   public static void Main()
// //   {

// //     List<Appointment> ap=new List<Appointment>();

// //     ap.Add(new Appointment{PatientName="Shubham",DoctorName="Ramesh",Time=new DateTime(2024,12,1,9,00,00)});


// //     foreach(var a in ap)
// //     {
// //       Console.WriteLine(a.PatientName+" "+a.DoctorName,a.Time);

// //     }

// //   }
// // }

// // using System;

// // class Program
// // {
// //   public static void Main()
// //   {
// //     StudentManager studentManager=new StudentManager();
// //     Console.WriteLine("Enter the number of students");

// //     int n=Convert.ToInt32(Console.ReadLine());
// //     while (n > 0)
// //     {
// //       n--;
// //           Console.WriteLine("Enter the students id");

// //           int id=Convert.ToInt32(Console.ReadLine());
// //               Console.WriteLine("Enter the name of students");
// //               string name=Console.ReadLine();
// //                   Console.WriteLine("Enter the grade of students");
// //                   string grade=Console.ReadLine();

// //                   Student student=new Student{ Id = id, Name = name, Grade = grade };

// //                   studentManager.AddStudent(student);

// //     }
// //     studentManager.DisplayStudent();
// //   }
// // }

// // using System;
// // using System.Data;
// // using System.Diagnostics;
// // using System.Net.NetworkInformation;
// // using System.Reflection.Emit;
// // using System.Text;

// // class Program
// // {
// //  public static LinkedList<string> list=new LinkedList<string>();
// //   public static void AddStudent()
// //   {
// //     Console.WriteLine("Enter the name of Student ");
// //     string Name=Console.ReadLine();
// //     list.AddLast(Name);
// //     Console.WriteLine("Name is Added sucessfully");

// //   }

// //   public static void DisplayStudent()
// //   {
// //     foreach (var item in list)
// //     {
// //       Console.WriteLine(item);

// //     }
// //   }
// //   public static void UpdateStudent()
// //   {
// //     Console.WriteLine("Enter the name of student ");
// //     string str=Console.ReadLine();
// //     LinkedListNode<string> node=list.Find(str);

// //     if (node!=null)
// //     {
// //       Console.WriteLine("ENter the new Name");
// //       string newName=Console.ReadLine();
// //       Console.WriteLine("Name updated successfully!");


// //     node.Value=newName;
// //     }
// //     else
// //     {
// //       Console.WriteLine("Name was not  found");
// //     }
// //   }
// //   public static void DeleteStudent()
// //   {
// //     Console.WriteLine("Enter the name of student to delete");
// //     string delName=Console.ReadLine();
// //     if (list.Contains(delName))
// //     {
// //       list.Remove(delName);
// //       Console.WriteLine("Student is deleted");
// //     }
// //     else
// //     {
// //       Console.WriteLine("name was not found");
// //     }
// //   }
// //   public static void ClearList()
// //   {
// //     list.Clear();
// //     Console.WriteLine("List is clear");
// //   }
// //   public static void Main()
// //   {
// //     while (true)
// //     {
// //       Console.WriteLine("Linked list operations /1. A Students /2. Display Students /3. Update Students /4. Delete Student by Name/5. Clear List/6. Exit");

// //     int n=Convert.ToInt32(Console.ReadLine());

// //     switch (n)
// //     {
// //       case 1:
// //       Program.AddStudent();
// //       break;
// //       case 2:
// //       Program.DisplayStudent();
// //       break;
// //       case 3:
// //       Program.UpdateStudent();
// //       break;
// //       case 4:
// //       Program.DeleteStudent();
// //       break;
// //       case 5:
// //       Program.ClearList();
// //       break;
// //       case 6:
// //       return;
// //        default:
// //          Console.WriteLine("Invalid choice!");

// //           break;

// //     }
// //     }

// //   }
// // }

// // using System;
// // using System.Security.AccessControl;
// // using System.Security.Cryptography.X509Certificates;
// // class Program
// // {
// //   public static HashSet<string> set=new HashSet<string>();

// //   public static void Create()
// //   {
// //     Console.WriteLine("Enter the string");
// //     string str=Console.ReadLine();
// //     if (set.Contains(str))
// //     {
// //       Console.WriteLine(str+" already exists in the set");
// //     }
// //     else
// //     {
// //       set.Add(str);
// //       Console.WriteLine(str+" has been added");
// //     }


// //   }
// //   public static void Read()
// //   {
// //     foreach (var item in set)
// //     {
// //       Console.Write(item);

// //     }
// //     Console.WriteLine();
// //   }

// //   public static void Update()
// //   {
// //     Console.WriteLine("Enter the string to update");
// //     string newStr=Console.ReadLine();

// //     if (set.Contains(newStr))
// //     {
// //         Console.WriteLine("Enter the new  string to update");

// //         string str2=Console.ReadLine();

// //       if (set.Contains(str2))
// //       {
// //           Console.WriteLine($"Update failed {str2} already exist");
// //       }
// //       else
// //       {
// //         set.Remove(newStr);
// //         set.Add(str2);
// //           Console.WriteLine($"{newStr} has been updated to {str2}");
// //       }

// //     }
// //     else
// //     {
// //         Console.WriteLine($"{newStr} does not exist in the set");
// //     }
// //   }
// //   public static void Delete()
// //   {
// //       Console.WriteLine("Enter the string to delete");
// //       string str=Console.ReadLine();
// //     if (set.Contains(str))
// //     {
// //       set.Remove(str);
// //         Console.WriteLine($"{str} has been removed");
// //     }
// //     else
// //     {
// //         Console.WriteLine($"{str } does not exist in the past");
// //     }
// //   }
// //   public static void Main()
// //   {
// //        Console.WriteLine("Choose an operation:");
// //         Console.WriteLine("1: Create (Add a new string)");
// //           Console.WriteLine("2: Read (Display all strings)");
// //          Console.WriteLine("3: Update (Update an existing string)");
// //            Console.WriteLine("4: Delete (Remove a string)");
// //           Console.WriteLine("5: Exit");

// //     while (true)
// //     {

// //            Console.WriteLine("Prompt the user to enter a choice between 1–5.");

// //            int n=Convert.ToInt32(Console.ReadLine());

// //       switch (n)
// //       {
// //         case 1:
// //         Program.Create();
// //         break;
// //         case 2:
// //         Program.Read();
// //         break;
// //         case 3:
// //         Program.Update();
// //         break;
// //         case 4:
// //         Program.Delete();
// //         break;
// //         case 5:
// //         return;
// //         default:
// //         Console.WriteLine("Enter a valid chice");
// //         break;
// //       }

// //     }

// //   }
// // }

// // using System;
// // class Program
// // {

// //   public static List<int> ParseInteger(string input)
// //   {
// //     string[] arr=input.Split(" ");
// //     List<int> list=new List<int>();

// //     for(int i = 0; i < arr.Length; i++)
// //     {
// //       int num;
// // if(int.TryParse(arr[i],out num))
// //       {
// //         list.Add(num);
// //       }

// //     }
// //     return list;
// //   }

// //   public static List<int> GetOddNumber(List<int> numbers)
// //   {
// //     List<int> result=new List<int>();

// //     foreach (var item in numbers)
// //     {


// //       if (item % 2 != 0)
// //       {
// //         result.Add(item);
// //       }



// //     }
// //     result.Sort();
// //     return result;

// //   }
// //   public static void Main()
// //   {
// //    Console.WriteLine("Enter the number");

// //    string str=Console.ReadLine();

// //    List<int> list=Program.ParseInteger(str);

// //    List<int> odd=Program.GetOddNumber(list);

// //    foreach (var item in odd)
// //    {
// //     Console.Write(item+" ");

// //    }
// //    Console.WriteLine();


// //   }
// // }

// // using System;
// // class Program
// // {
// //   public static void Main()
// //   {
// //     Console.WriteLine("Enter the string");
// //     string str=Console.ReadLine();
// //     string[] arr=str.Split(" ");

// //     for(int i = 0; i < arr.Length; i++)
// //     {
// //       for(int j = i + 1; j < arr.Length; j++)
// //       {
// //         if (arr[i].Length < arr[j].Length)
// //         {
// //           string temp=arr[i];
// //           arr[i]=arr[j];
// //           arr[j]=temp;
// //         }
// //       }
// //     }

// //     foreach (var item in arr)
// //     {
// //       Console.Write(item +" ");

// //     }
// //     Console.WriteLine();
// //   }
// // }

// // using System;
// // class Program
// // {
// //   public static void Main()
// //   {
// //     Console.WriteLine("Enter the values");
// //     string str=Console.ReadLine();
// //     string[] arr=str.Split(" ");

// //     List<int> list=new List<int>();

// //     for(int i = 0; i < arr.Length; i++)
// //     {
// //       int num;
// //       if(int.TryParse(arr[i],out num))
// //       {
// //         list.Add(num*num);
// //       }
// //       else
// //       {
// //         Console.WriteLine("Invalid Input");
// //       return;
// //       }
// //     }
// //     list.Sort();

// //     foreach (var item in list)
// //     {
// //       Console.Write(item+" ");

// //     }
// //     Console.WriteLine();


// //   }
// // }

// using System;


// class Program
// {
//     public delegate void Mydelegate(string msg);




//   public  static void Main()
//   {
//     Mydelegate del=GreetUser;
//     del("Shubham");

//   }
//    public static void GreetUser(string msg)
//   {
//     Console.WriteLine("Good Morning "+ msg);
//   }
// }

// using System.Data;

// class CakeOrder
// {
//   private Dictionary<string,double> orderMap=new Dictionary<string, double>();

//   public void AddOrderDetails(string orderid, double cakeCost)
//   {
//     orderMap.Add(orderid,cakeCost);
//   }

//   public Dictionary<string,double> FindOrderAbove(double cakeCost)
//   {
//     Dictionary<string,double> result=new Dictionary<string, double>();
//     foreach (var item in orderMap)
//     {
//       if (item.Value == cakeCost)
//       {
//         result.Add(item.Key,item.Value);
//       }

//     }
//     return result;
//   }
// }
// class Program
// {
//   public static void Main()
//   {
//     Console.WriteLine("Accept number of cake orders");
//     int val=int.Parse(Console.ReadLine());
//     CakeOrder cakeOrder=new CakeOrder();
//     while (val > 0)
//     {
//       Console.WriteLine("Enter the id");
//       string id=Console.ReadLine();

//       Console.WriteLine("Enter the cake cost");
//       int cost=int.Parse(Console.ReadLine());
//       cakeOrder.AddOrderDetails(id,cost);
//       val--;

//     }

//     Console.WriteLine("Enter the cost to search");

//     int cost1=int.Parse(Console.ReadLine());

//     var res=cakeOrder.FindOrderAbove(cost1);

//     foreach (var item in res)
//     {
//       Console.WriteLine($"{item.Key}---{item.Value}");

//     }
//   }
// }

class Apartment
{
  private Dictionary<string,Double> apartmentDetails=new Dictionary<string, double>();


  public void AddApartmentDetails(string apartNumber, double rent)
  {
    apartmentDetails.Add(apartNumber,rent);
  }

  public double FindTotalRentOfApartment(double minRange, double maxRange)
  {
    double sum=0;

    foreach (var item in apartmentDetails)
    {
      if(item.Value >=minRange && item.Value <= maxRange)
      {
        sum+=item.Value;
      }
      
    }
    return sum;
  }
}
class Program
{
  public static void Main()
  {
    Apartment apartment=new Apartment();
    Console.WriteLine("Enter no  the apartment details");
    int n=int.Parse(Console.ReadLine());

    while (n > 0)
    {
      Console.WriteLine("Enter apart number");
      string apartNumber=Console.ReadLine();

      Console.WriteLine("Enter the rent");
      double rent=double.Parse(Console.ReadLine());
      apartment.AddApartmentDetails(apartNumber,rent);
      n--;
    }

Console.WriteLine(apartment.FindTotalRentOfApartment(100,200));

  }
}