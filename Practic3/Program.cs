// // // // // // // // // // // // class Loan
// // // // // // // // // // // // {
// // // // // // // // // // // //   private string loanNumber;
// // // // // // // // // // // //   private string loanProviderName;

// // // // // // // // // // // //   private double loanAmount;

// // // // // // // // // // // //   public string LoanNumber { get; set; }

// // // // // // // // // // // //   public string LoanProviderName { get; set; }

// // // // // // // // // // // //   public double LoanAmount { get; set; }
// // // // // // // // // // // // }
// // // // // // // // // // // // class PersonalLoan : Loan
// // // // // // // // // // // // {
// // // // // // // // // // // //   private int numberOfYears;
// // // // // // // // // // // //   private float interestRate;

// // // // // // // // // // // //   public int NumberOfYears { get; set; }

// // // // // // // // // // // //   public float InterestRate { get; set; }

// // // // // // // // // // // //   public double CalaculateEMI()
// // // // // // // // // // // //   {
// // // // // // // // // // // //     return (LoanAmount+(LoanAmount*NumberOfYears*InterestRate*0.01))/(NumberOfYears*12);
// // // // // // // // // // // //   }
// // // // // // // // // // // // }

// // // // // // // // // // // // class HomeLoan : Loan
// // // // // // // // // // // // {
// // // // // // // // // // // //   private int houseAge;

// // // // // // // // // // // //   private float interestRate;

// // // // // // // // // // // //   public int HouseAge { get; set; }

// // // // // // // // // // // //   public float InterestRate { get; set; }

// // // // // // // // // // // //   public double CalaculateEMI()
// // // // // // // // // // // //   {
// // // // // // // // // // // //     return (LoanAmount +(LoanAmount*InterestRate*0.01))/(HouseAge*12);
// // // // // // // // // // // //   }
// // // // // // // // // // // // }

// // // // // // // // // // // // class Program
// // // // // // // // // // // // {
// // // // // // // // // // // //   public static void Main()
// // // // // // // // // // // //   {
// // // // // // // // // // // //    Console.WriteLine("Enter the loan number");
// // // // // // // // // // // //    string loanNumber=(Console.ReadLine()); 

// // // // // // // // // // // //    Console.WriteLine("Enter the loan Provider Name");
// // // // // // // // // // // //    string loanProviderName=Console.ReadLine();

// // // // // // // // // // // //    Console.WriteLine("Enter the loan Amount");
// // // // // // // // // // // //     double loanAmount=double.Parse(Console.ReadLine());

// // // // // // // // // // // //     Console.WriteLine("Choose the option 1 Personal 2. Home loan");   

// // // // // // // // // // // //     int choice=int.Parse(Console.ReadLine());

// // // // // // // // // // // //     if (choice == 1)
// // // // // // // // // // // //     {
// // // // // // // // // // // //       PersonalLoan personalLoan=new PersonalLoan();
// // // // // // // // // // // //       personalLoan.LoanProviderName=loanProviderName;
// // // // // // // // // // // //       personalLoan.LoanNumber=loanNumber;
// // // // // // // // // // // //       personalLoan.LoanAmount=loanAmount;

// // // // // // // // // // // //       Console.WriteLine("Enter number of yars");
// // // // // // // // // // // //       int numberOfYears=int.Parse(Console.ReadLine());
// // // // // // // // // // // //       Console.WriteLine("Enter the interest rate"); 

// // // // // // // // // // // //       float interestRate=float.Parse(Console.ReadLine()); 

// // // // // // // // // // // //       personalLoan.InterestRate=interestRate;
// // // // // // // // // // // //       personalLoan.NumberOfYears=numberOfYears;

// // // // // // // // // // // //       Console.WriteLine(personalLoan.CalaculateEMI());
// // // // // // // // // // // //     }else if (choice == 2)
// // // // // // // // // // // //     {
// // // // // // // // // // // //      HomeLoan homeLoan=new HomeLoan();
// // // // // // // // // // // //       homeLoan.LoanProviderName=loanProviderName;
// // // // // // // // // // // //       homeLoan.LoanNumber=loanNumber;
// // // // // // // // // // // //       homeLoan.LoanAmount=loanAmount;

// // // // // // // // // // // //       Console.WriteLine("Enter the house age");
// // // // // // // // // // // //       int houseAge=int.Parse(Console.ReadLine());
// // // // // // // // // // // //       Console.WriteLine("Enter the interest rate"); 

// // // // // // // // // // // //       float interestRate=float.Parse(Console.ReadLine()); 

// // // // // // // // // // // //       homeLoan.HouseAge=houseAge;
// // // // // // // // // // // //       homeLoan.InterestRate=interestRate;

// // // // // // // // // // // //       Console.WriteLine(homeLoan.CalaculateEMI());

// // // // // // // // // // // //     }
// // // // // // // // // // // //   }
// // // // // // // // // // // // }

// // // // // // // // // // // using System.Reflection.Metadata.Ecma335;
// // // // // // // // // // // using System.Transactions;

// // // // // // // // // // // class Insurance
// // // // // // // // // // // {
// // // // // // // // // // //   private string insuranceNO;

// // // // // // // // // // //   private string insuranceName;

// // // // // // // // // // //   private double amountCovered;

// // // // // // // // // // //   public string InsuranceNO { get; set; }

// // // // // // // // // // //   public string InsuranceName { get; set; }

// // // // // // // // // // //   public double AmountCovered { get; set; }
// // // // // // // // // // // }

// // // // // // // // // // // class MotorInsurance : Insurance
// // // // // // // // // // // {
// // // // // // // // // // //   private double idv;
// // // // // // // // // // //   private float depPercent;

// // // // // // // // // // //   public double Idv { get; set; }

// // // // // // // // // // //   public float DepPercent { get; set; }

// // // // // // // // // // //   public double CalaculatePremium()
// // // // // // // // // // //   {
// // // // // // // // // // //     Idv=AmountCovered-((AmountCovered*DepPercent)/100.0);

// // // // // // // // // // //     return Idv*0.03;
// // // // // // // // // // //   }

// // // // // // // // // // // }
// // // // // // // // // // // class LifeInsurance : Insurance
// // // // // // // // // // // {
// // // // // // // // // // //   private int policyTerm;

// // // // // // // // // // //   private float benefitPercent;

// // // // // // // // // // //   public int PolicyTerm { get; set; }

// // // // // // // // // // //   public float BenefitPercent { get; set; }


// // // // // // // // // // //   public double CalaculatePremium()
// // // // // // // // // // //   {


// // // // // // // // // // //      return (AmountCovered-((AmountCovered*BenefitPercent)/100.0))/PolicyTerm;



// // // // // // // // // // //   }
// // // // // // // // // // // }

// // // // // // // // // // // class Program
// // // // // // // // // // // {
// // // // // // // // // // //   public static void Main()
// // // // // // // // // // //   {
// // // // // // // // // // //     Program p=new Program();
// // // // // // // // // // //     Console.WriteLine("Enter the insurance n0");
// // // // // // // // // // //     string insuranceNO=Console.ReadLine();

// // // // // // // // // // //         Console.WriteLine("Enter the insurance name");
// // // // // // // // // // //         string insuranceName=Console.ReadLine();

// // // // // // // // // // //     Console.WriteLine("Enter the amount covered");

// // // // // // // // // // //     double amountCovered=double.Parse(Console.ReadLine());

// // // // // // // // // // //         Console.WriteLine("Enter the option 1.Life Insurance / 2. MotorInsurance");

// // // // // // // // // // //         int choice=int.Parse(Console.ReadLine());

// // // // // // // // // // //     if (choice == 1)
// // // // // // // // // // //     {
// // // // // // // // // // //       LifeInsurance lifeInsurance=new LifeInsurance();
// // // // // // // // // // //       lifeInsurance.InsuranceNO=insuranceNO;
// // // // // // // // // // //       lifeInsurance.InsuranceName=insuranceName;
// // // // // // // // // // //       lifeInsurance.AmountCovered=amountCovered;
// // // // // // // // // // //       Console.WriteLine("Enter the policy term");

// // // // // // // // // // //       int policyTerm=int.Parse(Console.ReadLine());
// // // // // // // // // // //       lifeInsurance.PolicyTerm=policyTerm;

// // // // // // // // // // //       Console.WriteLine("ENter benefit percent");
// // // // // // // // // // //       float benefitPercent=float.Parse(Console.ReadLine());

// // // // // // // // // // //       lifeInsurance.BenefitPercent=benefitPercent;


// // // // // // // // // // //     Console.WriteLine(  p.AddPolicy(lifeInsurance,choice));

// // // // // // // // // // //     }else if (choice == 2)
// // // // // // // // // // //     {
// // // // // // // // // // //       MotorInsurance motorInsurance=new MotorInsurance();

// // // // // // // // // // //       motorInsurance.InsuranceNO=insuranceNO;
// // // // // // // // // // //       motorInsurance.InsuranceName=insuranceName;
// // // // // // // // // // //       motorInsurance.AmountCovered=amountCovered;




// // // // // // // // // // //       Console.WriteLine("Enter the deptPercent");
// // // // // // // // // // //       float depPercent=float.Parse(Console.ReadLine());

// // // // // // // // // // //       motorInsurance.DepPercent=depPercent;


// // // // // // // // // // //      Console.WriteLine(p.AddPolicy(motorInsurance,choice));
// // // // // // // // // // //     }





// // // // // // // // // // //   }

// // // // // // // // // // //   public double AddPolicy(Insurance ins, int opt)
// // // // // // // // // // //   {

// // // // // // // // // // //     if (opt == 1)
// // // // // // // // // // //     {
// // // // // // // // // // //       LifeInsurance lifeInsurance=(LifeInsurance)ins;

// // // // // // // // // // //       return lifeInsurance.CalaculatePremium();


// // // // // // // // // // //     }else if (opt == 2)
// // // // // // // // // // //     {
// // // // // // // // // // //       MotorInsurance motorInsurance=(MotorInsurance)ins;
// // // // // // // // // // //       return motorInsurance.CalaculatePremium();
// // // // // // // // // // //     }

// // // // // // // // // // //     return 0;

// // // // // // // // // // //   }
// // // // // // // // // // // }

// // // // // // // // // // abstract class Employee
// // // // // // // // // // {
// // // // // // // // // //   public string Id { get; set; }

// // // // // // // // // //   public string Name { get; set; }

// // // // // // // // // //   public double Salary { get; set; }

// // // // // // // // // //   public bool ValidateEmployeeId()
// // // // // // // // // //   {
// // // // // // // // // //     if (Id.Length != 5)
// // // // // // // // // //     {
// // // // // // // // // //       return false;
// // // // // // // // // //     }

// // // // // // // // // //     if(Id[0]=='E' && Id[1]=='M' && char.IsDigit(Id[2]) && char.IsDigit(Id[3]) && char.IsDigit(Id[4]))
// // // // // // // // // //     {
// // // // // // // // // //       return true;
// // // // // // // // // //     }

// // // // // // // // // //     return false;

// // // // // // // // // //   }


// // // // // // // // // //   public abstract Employee SalaryCalculation();

// // // // // // // // // // }
// // // // // // // // // // class Permanent : Employee
// // // // // // // // // // {
// // // // // // // // // //   public double BasicPay { get; set; }

// // // // // // // // // //   public override Employee SalaryCalculation()
// // // // // // // // // //   { 
// // // // // // // // // //     Employee employee =new Permanent();

// // // // // // // // // //   double da=BasicPay*0.5;
// // // // // // // // // //   double hra=BasicPay*0.3;

// // // // // // // // // //   this.Salary=BasicPay+da+hra;

// // // // // // // // // //   return this;


// // // // // // // // // //   }
// // // // // // // // // // }
// // // // // // // // // // class Temperoary : Employee
// // // // // // // // // // {
// // // // // // // // // //   public int HrsWorked { get; set; }

// // // // // // // // // //   public int HrlyWages { get; set; }

// // // // // // // // // //   public override Employee SalaryCalculation()
// // // // // // // // // //   {

// // // // // // // // // //     this.Salary=HrlyWages*HrsWorked;

// // // // // // // // // //    return this;
// // // // // // // // // //   }
// // // // // // // // // // }

// // // // // // // // // // class Program
// // // // // // // // // // {
// // // // // // // // // //   public static void Main()
// // // // // // // // // //   {
// // // // // // // // // //     Console.WriteLine("1.Permanent");
// // // // // // // // // //     Console.WriteLine("2.Temperoary");
// // // // // // // // // //     Console.WriteLine("Choose thr option");

// // // // // // // // // //     int choice=int.Parse(Console.ReadLine());

// // // // // // // // // //     if (choice == 1)
// // // // // // // // // //     {
// // // // // // // // // //       Permanent permanent=new Permanent();
// // // // // // // // // //       Console.WriteLine("Enter the Employee id");

// // // // // // // // // //       string id=Console.ReadLine();

// // // // // // // // // //       permanent.Id=id;

// // // // // // // // // //       Console.WriteLine("Enter the employee Name");

// // // // // // // // // //       string name=Console.ReadLine();

// // // // // // // // // //       permanent.Name=name;

// // // // // // // // // //       Console.WriteLine("Enter the Basic pay");

// // // // // // // // // //       double basicPay=double.Parse(Console.ReadLine());

// // // // // // // // // //       permanent.BasicPay=basicPay;

// // // // // // // // // //       if(permanent.ValidateEmployeeId()){

// // // // // // // // // //       var emp=permanent.SalaryCalculation();

// // // // // // // // // //       Console.WriteLine($"Id id {emp.Id} name is {emp.Name} Salary:  {emp.Salary}");
// // // // // // // // // //       }
// // // // // // // // // //       else
// // // // // // // // // //       {
// // // // // // // // // //         Console.WriteLine("Invalid id");
// // // // // // // // // //       }

// // // // // // // // // //     }else if (choice == 2)
// // // // // // // // // //     {
// // // // // // // // // //       Temperoary temperoary=new Temperoary();
// // // // // // // // // //       Console.WriteLine("Enter the Employee id");

// // // // // // // // // //       string id=Console.ReadLine();

// // // // // // // // // //       temperoary.Id=id;

// // // // // // // // // //       Console.WriteLine("Enter the employee Name");

// // // // // // // // // //       string name=Console.ReadLine();

// // // // // // // // // //       temperoary.Name=name;

// // // // // // // // // //       Console.WriteLine("Enter the Hourly  worked");

// // // // // // // // // //       int hourlyWorked=int.Parse(Console.ReadLine());

// // // // // // // // // //       temperoary.HrsWorked=hourlyWorked;

// // // // // // // // // //        Console.WriteLine("Enter the Hourly  wages");

// // // // // // // // // //        int hourlyWages=int.Parse(Console.ReadLine());
// // // // // // // // // //        temperoary.HrlyWages=hourlyWages;

// // // // // // // // // //       if (temperoary.ValidateEmployeeId())
// // // // // // // // // //       {



// // // // // // // // // //       var emp=temperoary.SalaryCalculation();

// // // // // // // // // //       Console.WriteLine($"Id {temperoary.Id} name is {temperoary.Name} Salary:  {emp.Salary}");
// // // // // // // // // //       }
// // // // // // // // // //       else
// // // // // // // // // //       {
// // // // // // // // // //         Console.WriteLine("Invalid id");
// // // // // // // // // //       }


// // // // // // // // // //     }

// // // // // // // // // // 
// // // // // // // // // interface IAccount
// // // // // // // // // {
// // // // // // // // //   public string AccountNumber { get; set; }

// // // // // // // // //   public double Balance{ get; set; }

// // // // // // // // //   public double InterestRate { get; set; }

// // // // // // // // //   public double CalculateInterest();

// // // // // // // // // }
// // // // // // // // // class SavingsAccount : IAccount
// // // // // // // // // {
// // // // // // // // //    public string AccountNumber { get; set; }

// // // // // // // // //     public double Balance { get; set; }

// // // // // // // // //     public double InterestRate { get; set; }

// // // // // // // // //   public double CalculateInterest()
// // // // // // // // //   {
// // // // // // // // //     double interest=Balance*InterestRate/100.0;


// // // // // // // // //     if (Balance < 1000)
// // // // // // // // //     {
// // // // // // // // //       double penalty= Balance*0.1/100.0;

// // // // // // // // //       interest-=penalty;
// // // // // // // // //     }
// // // // // // // // //     return interest;
// // // // // // // // //   }

// // // // // // // // // }

// // // // // // // // // class CheckingAccount : IAccount
// // // // // // // // // {
// // // // // // // // //   public string AccountNumber { get; set; }

// // // // // // // // //     public double Balance { get; set; }

// // // // // // // // //     public double InterestRate { get; set; }

// // // // // // // // //     public double CalculateInterest()
// // // // // // // // //   {
// // // // // // // // //     double interest=Balance*InterestRate/100.0;
// // // // // // // // //     if (Balance < 5000)
// // // // // // // // //     {
// // // // // // // // //       double penalty=Balance*0.5/100.0;

// // // // // // // // //       interest-=penalty;
// // // // // // // // //     }
// // // // // // // // //     return  interest;
// // // // // // // // //   }

// // // // // // // // // }

// // // // // // // // // class Program
// // // // // // // // // {
// // // // // // // // //   public static void Main()
// // // // // // // // //   {
// // // // // // // // //     Console.WriteLine("1.Savings Account");
// // // // // // // // //     Console.WriteLine("2.Checking Account");
// // // // // // // // //     Console.WriteLine("Choose the option");

// // // // // // // // //     int choice=int.Parse(Console.ReadLine());

// // // // // // // // //     Console.WriteLine("Enter the account number");
// // // // // // // // //     string accountNumber=Console.ReadLine();

// // // // // // // // //     Console.WriteLine("Enter the Balance anount");

// // // // // // // // //     double balance=double.Parse(Console.ReadLine());

// // // // // // // // //     Console.WriteLine("Enter the interest rate");
// // // // // // // // // double interestRate=double.Parse(Console.ReadLine());

// // // // // // // // //     if (choice == 1)
// // // // // // // // //     {
// // // // // // // // //       SavingsAccount savingsAccount=new SavingsAccount();
// // // // // // // // //       savingsAccount.AccountNumber=accountNumber;
// // // // // // // // //       savingsAccount.Balance=balance;
// // // // // // // // //       savingsAccount.InterestRate=interestRate;

// // // // // // // // //       Console.WriteLine(savingsAccount.CalculateInterest());
// // // // // // // // //     }
// // // // // // // // //     else
// // // // // // // // //     { CheckingAccount checkingAccount=new CheckingAccount();
// // // // // // // // //       checkingAccount.AccountNumber=accountNumber;
// // // // // // // // //       checkingAccount.Balance=balance;
// // // // // // // // //       checkingAccount.InterestRate=interestRate;

// // // // // // // // //       Console.WriteLine(checkingAccount.CalculateInterest());

// // // // // // // // //     }

// // // // // // // // //   }
// // // // // // // // // }
// // // // // // // // using System.ComponentModel;
// // // // // // // // using System.Data.Common;
// // // // // // // // using System.Security.Claims;
// // // // // // // // using Microsoft.VisualBasic;


// // // // // // // // class Employee<Y> where Y : class
// // // // // // // // {

// // // // // // // //   public int Id { get; set; }

// // // // // // // //   public string Name { get; set; }

// // // // // // // //   public string DOB { get; set; }

// // // // // // // //   public static  List<Employee<string>>  empoyeeList=new List<Employee<string>>()
// // // // // // // // {
// // // // // // // //  new Employee<string> {Id=180315,Name="Rosy",DOB="10/07/1999"},
// // // // // // // //  new Employee<string>{Id = 180316, Name = "David", DOB = "05/03/1998"},
// // // // // // // //  new Employee<string>{Id = 180317, Name = "Peter", DOB = "12/12/2000"}

// // // // // // // // };

// // // // // // // //   public bool UserNamePasswordChecking<T>(T empId,Y empDOB)
// // // // // // // //   {
// // // // // // // //     foreach (var item in empoyeeList)
// // // // // // // //     {
// // // // // // // //       if(item.Id.Equals(empId) && item.DOB.Equals(empDOB))
// // // // // // // //       {
// // // // // // // //         return true;
// // // // // // // //       }

// // // // // // // //     }
// // // // // // // //     return false;

// // // // // // // //   }

// // // // // // // //   public double SalaryCalculation(double basicPay)
// // // // // // // //   {
// // // // // // // //     double da=basicPay*0.4;
// // // // // // // //     double hr=basicPay*0.2;

// // // // // // // //     return basicPay+da+hr;
// // // // // // // //   }
// // // // // // // // }

// // // // // // // // class Program
// // // // // // // // {
// // // // // // // //   public static void Main()
// // // // // // // //   {
// // // // // // // //    Employee<string> employee=new Employee<string>();

// // // // // // // //    Console.WriteLine("ENter the userid");
// // // // // // // //    int id=int.Parse(Console.ReadLine());

// // // // // // // //    Console.WriteLine("ENter the dob");
// // // // // // // //    string dob=Console.ReadLine();


// // // // // // // //     if (employee.UserNamePasswordChecking<int>(id, dob))
// // // // // // // //     {
// // // // // // // //        Console.WriteLine("ENter the basic pay");
// // // // // // // //    double basicPay=double.Parse(Console.ReadLine());
// // // // // // // //       Console.WriteLine(employee.SalaryCalculation(basicPay));
// // // // // // // //     }
// // // // // // // //     else
// // // // // // // //     {
// // // // // // // //       Console.WriteLine("Invalid user");
// // // // // // // //     }


// // // // // // // //   }
// // // // // // // // }

// // // // // // // namespace ServiceCharge
// // // // // // // {
// // // // // // //   class Service
// // // // // // //   {
// // // // // // //     public string Category { get; set; }

// // // // // // //     public int TokenNumber{ get; set; }

// // // // // // //     public double Cost { get; set; }
// // // // // // //   }
// // // // // // // }
// // // // // // // namespace UserInterface{

// // // // // // //   using ServiceCharge;

// // // // // // //  class Program
// // // // // // //   { 
// // // // // // //      public double ServiceChargeCalculation(Service service)
// // // // // // //   {
// // // // // // //     if(service.Category!="Mobile" && service.Category != "Laptop")
// // // // // // //     {
// // // // // // //       return 0;
// // // // // // //     }

// // // // // // //     int token=service.TokenNumber;

// // // // // // //     if(token>=1 && token <= 10)
// // // // // // //     {
// // // // // // //       return service.Cost-(service.Cost*.5);
// // // // // // //     }else if(token>=11 && token <= 20)
// // // // // // //     {
// // // // // // //             return service.Cost-(service.Cost*.25);


// // // // // // //     }else if(token>=21 && token <= 30)
// // // // // // //     {
// // // // // // //             return service.Cost-(service.Cost*.10);


// // // // // // //     }
// // // // // // //     else
// // // // // // //     {
// // // // // // //       return service.Cost;
// // // // // // //     }
// // // // // // //   }


// // // // // // //     public static void Main()
// // // // // // //     {

// // // // // // //       Program p=new Program();
// // // // // // //       Service service =new Service();

// // // // // // //       Console.WriteLine("Enter the category");
// // // // // // //       service.Category=Console.ReadLine();

// // // // // // //       Console.WriteLine("Enter the token number");
// // // // // // //       service.TokenNumber=int.Parse(Console.ReadLine());

// // // // // // //       Console.WriteLine("Enter the cost");

// // // // // // //       service.Cost=double.Parse(Console.ReadLine());


// // // // // // //       double result=p.ServiceChargeCalculation(service);

// // // // // // //       // Console.WriteLine(result);
// // // // // // //     }
// // // // // // //   }

// // // // // // // }


// // // // // // class UserInput
// // // // // // {
// // // // // //   private int[] arr=new int[5];

// // // // // //   public int this[int index]
// // // // // //   {
// // // // // //     get
// // // // // //     {
// // // // // //       return arr[index];
// // // // // //     }
// // // // // //     set
// // // // // //     {
// // // // // //       arr[index]=value;
// // // // // //     }
// // // // // //   }

// // // // // //   public int Sum()
// // // // // //   {
// // // // // //     int sum=0;

// // // // // //     foreach (var item in arr)
// // // // // //     {
// // // // // //       sum+=item;



// // // // // //     }

// // // // // //     return sum;
// // // // // //   }


// // // // // // }

// // // // // // class Program
// // // // // // {
// // // // // //   public static void Main()
// // // // // //   {
// // // // // //     UserInput userInput=new UserInput();
// // // // // //     Console.WriteLine("Enter the values");

// // // // // //     for(int i = 0; i < 5; i++)
// // // // // //     {
// // // // // //       userInput[i]=int.Parse(Console.ReadLine());

// // // // // //     }

// // // // // //     int result= userInput.Sum();

// // // // // //     Console.WriteLine("sum is "+result);
// // // // // //   }
// // // // // // }

// // // // // public static class Movie
// // // // // {
// // // // //   public static string MovieName { get; set; }

// // // // //   public static string ScreenNumber { get; set; }

// // // // //   public static double TicketPrice { get; set; }

// // // // //   public static int NoOfTickets { get; set; }
// // // // // }

// // // // // class MovieUtility
// // // // // {

// // // // //   public double CalaculateTicketFare(string seatingType)
// // // // //   {
// // // // //     double subcharge=0;
// // // // //     double price=Movie.TicketPrice;

// // // // //     if (seatingType == "VIP")
// // // // //     {
// // // // //       subcharge=price*0.5;
// // // // //     }else if (seatingType == "Premium")
// // // // //     {
// // // // //       subcharge=price*0.3;
// // // // //     }
// // // // //     else
// // // // //     {
// // // // //       subcharge=0;
// // // // //     }

// // // // //     return price*Movie.NoOfTickets+(Movie.NoOfTickets*2)+subcharge*Movie.NoOfTickets;

// // // // //   }
// // // // // }
// // // // // class Program
// // // // // {
// // // // //   public static void Main()
// // // // //   {
// // // // //     Console.WriteLine("Enter the movie nam");
// // // // //     Movie.MovieName=Console.ReadLine();

// // // // //     Console.WriteLine("ENter the screen number");

// // // // //     Movie.ScreenNumber=Console.ReadLine();

// // // // //     Console.WriteLine("Enter the no of tickets");
// // // // //     Movie.NoOfTickets=int.Parse(Console.ReadLine());

// // // // //     Console.WriteLine("Enter the ticket Price");
// // // // //     Movie.TicketPrice=double.Parse(Console.ReadLine());

// // // // //     Console.WriteLine("ENter the seating type VIP/Premium/Standard");

// // // // //     string seatingType=Console.ReadLine();
// // // // //     MovieUtility movieUtility=new MovieUtility();

// // // // //     Console.WriteLine(movieUtility.CalaculateTicketFare(seatingType));
// // // // //   }
// // // // // }

// // // // using System;

// // // // class Student
// // // // {
// // // //   public string Id { get; set; }

// // // //   public string Name { get; set; }

// // // //   public string Course { get; set; }

// // // //   public int Marks { get; set; }
// // // // }

// // // // class StudentUtility
// // // // {
// // // //   public Dictionary<string,string> GetStudentDetails(string id)
// // // //   {
// // // //     Dictionary<string,string> result=new Dictionary<string, string>();

// // // //   foreach (var item in Program.studentDetails)
// // // //   {
// // // //       if (item.Value.Id == id)
// // // //       {
// // // //         result.Add(id,$"{item.Value.Name}_{item.Value.Course}");


// // // //       }

// // // //   }

// // // //   return result;
// // // //   }

// // // //   public Dictionary<string,Student> UpdateStudent(string id,int marks)
// // // //   {
// // // //     Dictionary<string ,Student> result=new Dictionary<string, Student>();


// // // //     foreach (var item in Program.studentDetails)
// // // //     {
// // // //       if (item.Value.Id == id)
// // // //       {
// // // //         Student student=new Student()
// // // //         {
// // // //           Id=id, Name=item.Value.Name,Course=item.Value.Course,Marks=marks

// // // //         };
// // // //         result.Add(id,student);
// // // //       }

// // // //     }
// // // //     return result;
// // // //   }

// // // // }

// // // // class Program
// // // // {
// // // //   public static Dictionary<int ,Student> studentDetails=new Dictionary<int, Student>()
// // // //   {
// // // //     {1,new Student{Id="S01",Name="Shubham",Course="ECE",Marks=40}},
// // // //     {2,new Student{Id="S02",Name="Rohit",Course="Mechanical",Marks=80}},
// // // //     {3,new Student{Id="S03",Name="Harsh",Course="ECE",Marks=70}},
// // // //     {4,new Student{Id="S04",Name="Raj",Course="MAths",Marks=90}}




// // // //   };

// // // //   public static void Main()
// // // //   {
// // // //     Console.WriteLine("G1.et Student Details");
// // // //     Console.WriteLine("2.Update Marks");
// // // //     Console.WriteLine("3.Exit");

// // // //     Console.WriteLine("Enter the choice");

// // // //     int choice=int.Parse(Console.ReadLine());
// // // //     StudentUtility studentUtility=new StudentUtility();


// // // //     if (choice == 1)
// // // //     {
// // // //       Console.WriteLine("ENter the student id");
// // // //       string id=Console.ReadLine();
// // // //     var res=  studentUtility.GetStudentDetails(id);

// // // //   foreach (var item in res)
// // // //   {
// // // //     Console.WriteLine($"{item.Key}  and {item.Value}");
// // // //   }

// // // //     }else if (choice == 2)
// // // //     {
// // // //       Console.WriteLine("Enter the id ");
// // // //       string id=Console.ReadLine();

// // // //       Console.WriteLine("Enter the marks");
// // // //       int marks=int.Parse(Console.ReadLine());

// // // //   var   res=  studentUtility.UpdateStudent(id ,marks);

// // // //   foreach (var item in res)
// // // //   {
// // // //     Console.WriteLine($"name is {item.Value.Name} marks is {item.Value.Marks} id is {item.Value.Id}");
// // // //   }


// // // //     }
// // // //     else
// // // //     {

// // // //     }
// // // //   }
// // // //

// // // // sealed class Account
// // // // {
// // // //   public string AccountNumber { get; set; }

// // // //   public double Balance { get; set; }

// // // //   public double InterestRate { get; set; }
// // // // }

// // // // public class Accountability
// // // // {
// // // //   public double CalculateInterest()
// // // //   {

// // // //     return Program.obj.Balance*Program.obj.InterestRate/100.0;
// // // //   }
// // // // }

// // // // class Program
// // // // {
// // // //   internal static Account obj=new Account();


// // // //   public static void Main()
// // // //   {
// // // //     Console.WriteLine("Enter the account number");
// // // //     obj.AccountNumber=Console.ReadLine();

// // // //     Console.WriteLine("Enter the Balance Amount ");
// // // //     obj.Balance=double.Parse(Console.ReadLine());

// // // //     Console.WriteLine("Enter the interest Rate");
// // // //      obj.InterestRate=double.Parse(Console.ReadLine());

// // // //     Accountability accountability=new Accountability();

// // // //     Console.WriteLine(accountability.CalculateInterest());

// // // //   }
// // // // }

// // // using System.Runtime.InteropServices;

// // // enum CardType
// // // {
// // //   Gold,
// // //   Silver,

// // //   Bronze,
// // //   Null

// // // }
// // // struct Purchase
// // // {
// // //   public double CalculateNetPayableAmount(CardType type,double purchaseAmount)
// // //   {
// // //     double reduced=0;

// // //     if (type == CardType.Gold)
// // //     {
// // //       reduced=1000;
// // //     }else if (type == CardType.Silver)
// // //     {
// // //       reduced=500;
// // //     }else if (type == CardType.Bronze)
// // //     {
// // //       reduced=200;
// // //     }
// // //     else
// // //     {
// // //       reduced =0;
// // //     }

// // //     return purchaseAmount-reduced;
// // //   }
// // // }

// // // class Program
// // // {
// // //   public static void Main()
// // //   {
// // //     Console.WriteLine("Enter purchase Amount");
// // //     double Amount=double.Parse(Console.ReadLine());

// // //     Console.WriteLine("ENter the Card Type");
// // //     CardType type=(CardType)Enum.Parse(typeof(CardType),Console.ReadLine(),true);


// // //     Purchase purchase=new Purchase();

// // //     Console.WriteLine(purchase.CalculateNetPayableAmount(type,Amount));


// // //   }
// // // }
// // using System.Runtime.InteropServices.Marshalling;

// // class Program
// // {

// //   public int[] GetRandomNumbersByRange(int minRange,int maxRange)
// //   {
// //     Random random=new Random();
// //     int[] arr=new int[3];

// //     for (int i = 0; i < 3; i++)
// //     {
// //       arr[i]=random.Next(minRange,maxRange+1);

// //     }
// //     return arr;

// //   }

// //   public int GenerateNumberbySeedValue(int seed)
// //   {
// //     Random random=new Random(seed);

// //     return random.Next();
// //   }
// //   public static void Main()
// //   {
// //     Program p=new Program();
// //     Console.WriteLine("Enter the min Range");
// //     int min=int.Parse(Console.ReadLine());

// //     Console.WriteLine("Enter the max Range");

// //     int max=int.Parse(Console.ReadLine());

// //     Console.WriteLine("Enter the seed value");
// //     int seed=int.Parse(Console.ReadLine());
// //     var s=p.GetRandomNumbersByRange(3,5);

// //     foreach (var item in s)
// //     {
// //       Console.WriteLine(item);

// //     }
// //     Console.WriteLine(p.GenerateNumberbySeedValue(seed));

// //   }
// // }
// class Cab
// {
//   public string BookingID { get; set; }

//   public string CabType { get; set; }

//   public double Distance { get; set; }

//   public int WaitingTime { get; set; }
// }
// class CabDetails : Cab
// {
//   public bool ValidateBookingID()
//   {

//   }
// }

class Order
{
  public int OrderId { get; set; }

  public string CustomerName { get; set; }

  public string Item { get; set; }

  public Stack<Order> AddOrderDetails(int orderId,string customerName,string item)
  {
   
    Order order=new Order(){
    OrderId=orderId,
    CustomerName=customerName,
    Item=item
    };
    Program.OrderStack.Push(order);
   
   return Program.OrderStack;


  }

  public string GetOrderDetails()
  {
 if (Program.OrderStack.Count == 0)
        return "No Orders Available";

    var data = Program.OrderStack.Peek();
    return $"{data.OrderId} {data.CustomerName} {data.Item}";  
  
    
  }
  public Stack<Order> RemoveOrderDetails()
  {

    if(Program.OrderStack.Count>0){
    Program.OrderStack.Pop();
    }

    return Program.OrderStack;
    
  }
}

class Program
{
  public static Stack<Order> OrderStack=new Stack<Order>()
  {
    new Order{OrderId=102,CustomerName="Shubham",Item="Ball"},
    new Order{OrderId=102,CustomerName="Rohit",Item="Bat"},
    new Order{OrderId=103,CustomerName="Gaurav",Item="Computer"}
  };

  public static void Main()
  {
    Order order=new Order();
    Console.WriteLine("Enter the order id");
    int orderId=int.Parse(Console.ReadLine());

    Console.WriteLine("Enter the customer Name");
    string customerName=Console.ReadLine();

    Console.WriteLine("ENter the item");
    string item=Console.ReadLine();


  // Console.WriteLine( order.GetOrderDetails());
    order.AddOrderDetails(orderId,customerName,item);
    Console.WriteLine(order.GetOrderDetails());



    

    
  }
  
}