// // // // // // using System;
// // // // // // using System.Security.Cryptography.X509Certificates;
// // // // // // using System.Transactions;
// // // // // // class Program
// // // // // // {
// // // // // //      public static SortedDictionary<string, long> itemDetails=new SortedDictionary<string, long>()
// // // // // //     {
// // // // // //       {"Pen",129},
// // // // // //       {"Pencil",100},
// // // // // //       {"Eraser",60},
// // // // // //       {"Marker",80}

// // // // // //     };
// // // // // //   public static void Main()
// // // // // //   {
// // // // // //     Console.WriteLine("ENter the sold count");
// // // // // //     // int soldcount=Convert.ToInt32(Console.ReadLine());

// // // // // //     // var foundItems=FindItemDetails(soldcount);

// // // // // //     // foreach (var item in foundItems)
// // // // // //     // {
// // // // // //     //   Console.WriteLine(item.Key+" "+item.Value);
// // // // // //     // }
// // // // // //     // var minmax=FindMinandMaxSoldItems();

// // // // // //     // Console.WriteLine("Min and max");

// // // // // //     // foreach (var item in minmax)
// // // // // //     // {Console.WriteLine(item);

// // // // // //     // }

// // // // // //     var sorted=SortByCount();

// // // // // //     foreach (var item in sorted)
// // // // // //     {
// // // // // //       Console.WriteLine(item.Key+" "+item.Value);

// // // // // //     }




// // // // // //   }

// // // // // //   public  static SortedDictionary<string,long> FindItemDetails(long soldCount){
// // // // // //   SortedDictionary<string,long> result=new SortedDictionary<string, long>();

// // // // // //   foreach (var item in itemDetails)
// // // // // //   {
// // // // // //       if (item.Value == soldCount)
// // // // // //       {
// // // // // //         result.Add(item.Key,item.Value);
// // // // // //       }


// // // // // //   }
// // // // // //  return result;

// // // // // //   }

// // // // // //   public static List<string> FindMinandMaxSoldItems()
// // // // // //   {
// // // // // //     List<string> result=new List<string>();

// // // // // //     long max=long.MinValue;
// // // // // //     long min=long.MaxValue;
// // // // // //     string maxval = string.Empty;
// // // // // //     string minval = string.Empty;

// // // // // //     foreach (var item in itemDetails)
// // // // // //     {
// // // // // //       if (item.Value > max)
// // // // // //       {
// // // // // //         max=item.Value;
// // // // // //         maxval=item.Key;
// // // // // //       }

// // // // // //        if (item.Value <min)
// // // // // //       {
// // // // // //         min=item.Value;
// // // // // //         minval=item.Key;
// // // // // //       }

// // // // // //     }
// // // // // //     result.Add(minval);
// // // // // //     result.Add(maxval);

// // // // // //     return result;



// // // // // //   }

// // // // // //   public static Dictionary<string, long> SortByCount()
// // // // // //   {
// // // // // //     Dictionary<string,long> result=itemDetails.OrderBy(x=>x.Value).ToDictionary();

// // // // // //     return result;

// // // // // //   }
// // // // // // }
// // // // // //}
// // // // // using System;
// // // // // class Program
// // // // // {
// // // // //   public static List<int> NumberList= new List<int>()
// // // // //     {
// // // // //       10,20,30,45,70,80,90

// // // // //     };
// // // // //   public static void Main()
// // // // //   {
// // // // //     Program P=new Program();

// // // // //     P.AddNumbers(10);

// // // // //     // foreach (var item in NumberList)
// // // // //     // {
// // // // //     //   Console.WriteLine(item);

// // // // //    // }

// // // // //   // Console.WriteLine(P.GetGPAScored());

// // // // //   Console.WriteLine(P.GetGradeScored(70));


// // // // //   }

// // // // //   public void AddNumbers(int Numbers)
// // // // //   {
// // // // //     NumberList.Add(Numbers);
// // // // //   }

// // // // //   public double GetGPAScored()
// // // // //   {
// // // // //     if (NumberList.Count < 0)
// // // // //     {
// // // // //       return -1;
// // // // //     }
// // // // //     double sum=0;

// // // // //     foreach (var item in NumberList)
// // // // //     {
// // // // //       sum+=item*3;

// // // // //     }
// // // // //     double GPA=sum/(NumberList.Count*3);

// // // // //     return GPA;

// // // // //   }
// // // // //   public char GetGradeScored(double gpa)
// // // // //   {

// // // // //     if (gpa == 10)
// // // // //     {
// // // // //       return 'S';
// // // // //     }else if (gpa>=9 && gpa<10)
// // // // //     {
// // // // //       return 'A';
// // // // //     }else if (gpa>=8 && gpa<9)
// // // // //     {
// // // // //       return 'B';
// // // // //     }else if (gpa>=7 && gpa<8)
// // // // //     {
// // // // //       return 'C';
// // // // //     }
// // // // //     else
// // // // //     {
// // // // //       return 'D';
// // // // //     }
// // // // //   }
// // // // // }

// // // // using System;
// // // // using System.Collections;
// // // // using System.Runtime.Intrinsics.X86;

// // // // class Program
// // // // {
// // // //   public static ArrayList memberList= new ArrayList()
// // // //   {
// // // //    new MeditationCentre { MemberID = 101, Age = 22, Weight = 60, Height = 1.65, Goal = "Gain", BMI = 22.0 },
// // // //     new MeditationCentre { MemberID = 102, Age = 28, Weight = 72, Height = 1.70, Goal = "Loss", BMI = 24.9 },
// // // //     new MeditationCentre { MemberID = 103, Age = 35, Weight = 85, Height = 1.75, Goal = "Loss", BMI = 27.8 },
// // // //     new MeditationCentre { MemberID = 104, Age = 30, Weight = 68, Height = 1.68, Goal = "Gain", BMI = 24.1 },
// // // //     new MeditationCentre { MemberID = 105, Age = 26, Weight = 55, Height = 1.60, Goal = "Gain", BMI = 21.5 },
// // // //     new MeditationCentre { MemberID = 106, Age = 40, Weight = 90, Height = 1.72, Goal = "Loss", BMI = 30.4 },
// // // //     new MeditationCentre { MemberID = 107, Age = 33, Weight = 78, Height = 1.74, Goal = "Gain", BMI = 25.8 }


// // // //   };

// // // //   public static void Main()
// // // //   {

// // // //     Program p=new Program();
// // // //     p.AddYogaMemeber(108,22,80,1.70,"Loss");

// // // //     foreach (MeditationCentre item in memberList)
// // // //     {
// // // //       Console.WriteLine($"{item.MemberID} age {item.Age} weight {item.Weight} height is{item.Height} BMi {item.BMI}");

// // // //     }
// // // //     Console.WriteLine(p.CalculateBMI(105));
// // // //     Console.WriteLine(p.CalaculateYogaFee(105));


// // // //   }

// // // //   public void AddYogaMemeber(int id,int age,double weight,double height, string goal)
// // // //   {
// // // //     double bmi=weight/(height*height);
// // // //   memberList.Add(new MeditationCentre{MemberID=id,
// // // //   Age=age,Weight=weight,Height=height,Goal=goal,
// // // //   BMI=bmi});

// // // //   }

// // // //   public double CalculateBMI(int memberID)
// // // //   {
// // // //     double bmi=0;
// // // //     foreach (MeditationCentre member in memberList)
// // // //     {
// // // //       if(member.MemberID==memberID){
// // // //           bmi=member.Weight/(member.Height*member.Height);
// // // //       }



// // // //       }


// // // //     return bmi;
// // // //   }

// // // //   public int CalaculateYogaFee(int memberID)
// // // //   {
// // // //     double bmi=0;
// // // //     foreach (MeditationCentre     member in memberList)
// // // //     {
// // // //       {

// // // //           if (member.MemberID == memberID  && member.Goal=="Loss" )
// // // //           {
// // // //             bmi=member.Weight/(member.Height*member.Height);

// // // //           }
// // // //           else
// // // //           {
// // // //             return 2500;
// // // //           }


// // // //       }

// // // //     }

// // // //     if(bmi>=25 && bmi < 30)
// // // //     {
// // // //       return 2000;
// // // //     }else if(bmi>=30 && bmi < 35)
// // // //     {
// // // //       return 2500;
// // // //     }
// // // //     else
// // // //     {
// // // //     return  3500;
// // // //     }
// // // //   }
// // // // }
// // // using System;
// // // public class InsufficentWalletBalanceException : Exception
// // // {
// // // public  InsufficentWalletBalanceException(string msg):base(msg){

// // // }

// // // }


// // // public class EcommereceShop
// // // {
// // //   public string UserName { get; set; }

// // //   public double WalletBalance { get; set; }

// // //   public double TotalPurchaseAmount { get; set; }
// // // }


// // // class Program
// // // {
// // //   public static void Main()
// // //   {
// // //     Program p=new Program();

// // //     try{
// // //     EcommereceShop pay=p.MakePayment("Shubham",2000,10000);
// // //     Console.WriteLine("Payment Sucessfull");
// // //     }
// // //     catch (InsufficentWalletBalanceException e)
// // //     {
// // //       Console.WriteLine(e.Message);

// // //     }




// // //   }

// // //   public EcommereceShop MakePayment(string name,double balance,double amount)
// // //   {

// // //       if (balance < amount)
// // //       {
// // //         throw new InsufficentWalletBalanceException("Insufficient balance in your digital wallet");
// // //       }
// // //      EcommereceShop  ecommerceShop=new EcommereceShop()
// // //       {
// // //         UserName=name,
// // //         WalletBalance=balance-amount,
// // //         TotalPurchaseAmount=amount



// // //       };
// // //       return ecommerceShop;







// // //   }
// // // }

// // public class ConstructionEstimateException : Exception
// // {
// //   public ConstructionEstimateException(string msg) : base(msg)
// //   {

// //   }

// // }
// // class EstimateDetails
// // {
// //   public float ConstructionArea { get; set; }
// //   public float SiteArea { get; set; }
// // }

// // class Program
// // {
// //   public static void Main()
// //   {
// //     Program p=new Program();
// //     try
// //     {
// //       p.ValidateConstructionEstimate(204f,314f);
// //       Console.WriteLine("approved");

// //     }
// //     catch (ConstructionEstimateException e)
// //     {
// //       Console.WriteLine(e.Message);

// //     }

// //   }
// //   public EstimateDetails ValidateConstructionEstimate(float constructionArea,float siteArea)
// //   {

// //     if (constructionArea <= siteArea)
// //     {
// //       EstimateDetails estimateDetails=new EstimateDetails()
// //       {
// //         ConstructionArea=siteArea,
// //         SiteArea=siteArea

// //       };
// //       return estimateDetails;

// //     }
// //     else
// //     {
// //       throw new ConstructionEstimateException("Sorry your Construction Estimate is not Approved");
// //     }


// //   }
// // }

// class InvalidPhoneNumberException : Exception
// {
//   public InvalidPhoneNumberException(string msg) : base(msg)
//   {
    
//   }
// }


// class User
// {
//   public string Name { get; set; }

//   public string PhoneNumber { get; set; }
// }

// class Program
// {
//   public static void Main()
//   {
//     Program p=new Program();
//     try{
//     p.ValidatePhoneNumber("Shubham","983985775");
//     Console.WriteLine("Sucessfull");
//     }
//     catch (InvalidPhoneNumberException e)
//     {
//       Console.WriteLine(e.Message);
      
//     }
    
//   }
//   public User ValidatePhoneNumber(string name,string phoneNumber)
//   {

//     if (phoneNumber.Length==10)
//     {
//        User user=new User()
//     {
//       Name=name,
//       PhoneNumber=phoneNumber
      
//     };
//     return  user;

//     }
//     else
//     {
//             throw new InvalidPhoneNumberException("Invalid Phone Number");
//     }
   
//   }
// }

using System;

class Program
{
  public static void Main()
  {
    string str="Hello my name is Shubham Shubham Gupta Gupta is my";

    Dictionary<string ,int> dict=new Dictionary<string, int>();

    string[] str1=str.Split(" ");

    for(int i = 0; i < str1.Length; i++)
    {
      string ch=str1[i];

      if (dict.ContainsKey(ch))
      {
        dict[ch]++;
      }
      else
      {
        dict[ch]=1;
      }
    }

    foreach (var item in dict)
    {
      Console.WriteLine($"key is {item.Key} and frequency is {item.Value}");
      
    }
  }
}