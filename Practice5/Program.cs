// // // // // // // // // // // // // // // // class Loan
// // // // // // // // // // // // // // // // {
// // // // // // // // // // // // // // // //   private string loanNumber;
// // // // // // // // // // // // // // // //   private string loanProviderName;
// // // // // // // // // // // // // // // //   private double loanAmount;

// // // // // // // // // // // // // // // //   public string LoanNumber { get; set; }
// // // // // // // // // // // // // // // //   public string LoanProviderName { get; set; }
// // // // // // // // // // // // // // // //   public double LoanAmount { get; set; }
// // // // // // // // // // // // // // // // }

// // // // // // // // // // // // // // // // class PersonalLoan : Loan
// // // // // // // // // // // // // // // // {
// // // // // // // // // // // // // // // //   private int numberOfYears;
// // // // // // // // // // // // // // // //   private float interestRate;

// // // // // // // // // // // // // // // //   public int NumberOfYears { get; set; }
// // // // // // // // // // // // // // // //   public float InterestRate { get; set; }

// // // // // // // // // // // // // // // //   public double CalaculateEMI()
// // // // // // // // // // // // // // // //   {
// // // // // // // // // // // // // // // //     return (LoanAmount + (LoanAmount * NumberOfYears * InterestRate * 0.01)) / (NumberOfYears * 12);
// // // // // // // // // // // // // // // //   }
// // // // // // // // // // // // // // // // }

// // // // // // // // // // // // // // // // class HomeLoan : Loan
// // // // // // // // // // // // // // // // {
// // // // // // // // // // // // // // // //   private int houseAge;
// // // // // // // // // // // // // // // //   private float interestRate;

// // // // // // // // // // // // // // // //   public int HouseAge { get; set; }
// // // // // // // // // // // // // // // //   public float InterestRate { get; set; }

// // // // // // // // // // // // // // // //   public double CalaculateEMI()
// // // // // // // // // // // // // // // //   {
// // // // // // // // // // // // // // // //     return (LoanAmount + (LoanAmount * InterestRate * 0.01)) / (HouseAge * 12);
// // // // // // // // // // // // // // // //   }
// // // // // // // // // // // // // // // // }

// // // // // // // // // // // // // // // // class Program
// // // // // // // // // // // // // // // // {

// // // // // // // // // // // // // // // //   public double AddLoan(Loan loan,int opt)
// // // // // // // // // // // // // // // //   {
// // // // // // // // // // // // // // // //     if (opt==1)
// // // // // // // // // // // // // // // //     {
// // // // // // // // // // // // // // // //       PersonalLoan p1=loan(PersonalLoan);
// // // // // // // // // // // // // // // //      return p1.CalaculateEMI();


// // // // // // // // // // // // // // // //     }else if (opt == 2)
// // // // // // // // // // // // // // // //     {
// // // // // // // // // // // // // // // //       HomeLoan home=loan as HomeLoan;

// // // // // // // // // // // // // // // //       return home.CalaculateEMI();
// // // // // // // // // // // // // // // //     }
// // // // // // // // // // // // // // // //     return 0;


// // // // // // // // // // // // // // // //   }
// // // // // // // // // // // // // // // //   public static void Main()
// // // // // // // // // // // // // // // //   {
// // // // // // // // // // // // // // // //     Program p=new Program();
// // // // // // // // // // // // // // // //     Console.WriteLine("Enter the loan number");
// // // // // // // // // // // // // // // //     string loanNumber = Console.ReadLine();

// // // // // // // // // // // // // // // //     Console.WriteLine("Enter the loan Provider Name");
// // // // // // // // // // // // // // // //     string loanProviderName = Console.ReadLine();

// // // // // // // // // // // // // // // //     Console.WriteLine("Enter the loan Amount");
// // // // // // // // // // // // // // // //     double loanAmount = double.Parse(Console.ReadLine());

// // // // // // // // // // // // // // // //     Console.WriteLine("Choose the option 1 Personal 2. Home loan");
// // // // // // // // // // // // // // // //     int choice = int.Parse(Console.ReadLine());

// // // // // // // // // // // // // // // //     if (choice == 1)
// // // // // // // // // // // // // // // //     {
// // // // // // // // // // // // // // // //       PersonalLoan personalLoan = new PersonalLoan();
// // // // // // // // // // // // // // // //       personalLoan.LoanProviderName = loanProviderName;
// // // // // // // // // // // // // // // //       personalLoan.LoanNumber = loanNumber;
// // // // // // // // // // // // // // // //       personalLoan.LoanAmount = loanAmount;

// // // // // // // // // // // // // // // //       Console.WriteLine("Enter number of years");
// // // // // // // // // // // // // // // //       int numberOfYears = int.Parse(Console.ReadLine());

// // // // // // // // // // // // // // // //       Console.WriteLine("Enter the interest rate");
// // // // // // // // // // // // // // // //       float interestRate = float.Parse(Console.ReadLine());

// // // // // // // // // // // // // // // //       personalLoan.InterestRate = interestRate;
// // // // // // // // // // // // // // // //       personalLoan.NumberOfYears = numberOfYears;

// // // // // // // // // // // // // // // //       Console.WriteLine(p.AddLoan(personalLoan,choice));
// // // // // // // // // // // // // // // //     }
// // // // // // // // // // // // // // // //     else if (choice == 2)
// // // // // // // // // // // // // // // //     {
// // // // // // // // // // // // // // // //       HomeLoan homeLoan = new HomeLoan();
// // // // // // // // // // // // // // // //       homeLoan.LoanProviderName = loanProviderName;
// // // // // // // // // // // // // // // //       homeLoan.LoanNumber = loanNumber;
// // // // // // // // // // // // // // // //       homeLoan.LoanAmount = loanAmount;

// // // // // // // // // // // // // // // //       Console.WriteLine("Enter the house age");
// // // // // // // // // // // // // // // //       int houseAge = int.Parse(Console.ReadLine());

// // // // // // // // // // // // // // // //       Console.WriteLine("Enter the interest rate");
// // // // // // // // // // // // // // // //       float interestRate = float.Parse(Console.ReadLine());

// // // // // // // // // // // // // // // //       homeLoan.HouseAge = houseAge;
// // // // // // // // // // // // // // // //       homeLoan.InterestRate = interestRate;

// // // // // // // // // // // // // // // //       Console.WriteLine(p.AddLoan(homeLoan,choice));
// // // // // // // // // // // // // // // //     }
// // // // // // // // // // // // // // // //   }
// // // // // // // // // // // // // // // // }

// // // // // // // // // // // // // // using System.Security.Cryptography.X509Certificates;

// // // // // // // // // // // // // // class Beverage
// // // // // // // // // // // // // // {
// // // // // // // // // // // // // //   public int Id{get;set;}

// // // // // // // // // // // // // //   public string Name{get;set;}

// // // // // // // // // // // // // //   public double Cost{get;set;}

// // // // // // // // // // // // // //   public double Quantity {get;set;}
// // // // // // // // // // // // // // }
// // // // // // // // // // // // // // class BeverageUtility
// // // // // // // // // // // // // // {
// // // // // // // // // // // // // //   public static IEnumerable<Beverage> GetBeverageByCost(double cost)
// // // // // // // // // // // // // //   {
// // // // // // // // // // // // // //     var res=Program.beverageList.Where(x=>x.Cost==cost);
// // // // // // // // // // // // // //     return res;
// // // // // // // // // // // // // //   }

// // // // // // // // // // // // // //   public static IEnumerable<Beverage> GetBeveragesBySearch(char letter)
// // // // // // // // // // // // // // {

// // // // // // // // // // // // // //   var res=Program.beverageList.Where(x=>x.Name.Contains(letter.ToString()));

// // // // // // // // // // // // // //   return res;

// // // // // // // // // // // // // // }

// // // // // // // // // // // // // // public static List<string> GroupByQuantity()
// // // // // // // // // // // // // //   {
// // // // // // // // // // // // // //     var res=Program.beverageList.GroupBy(x=>x.Cost).SelectMany(g=>g.Select(n=>n.Name)).ToList();

// // // // // // // // // // // // // //     return res;
// // // // // // // // // // // // // //   }
// // // // // // // // // // // // // // }


// // // // // // // // // // // // // // class Program
// // // // // // // // // // // // // // {
// // // // // // // // // // // // // // public static List<Beverage> beverageList = new List<Beverage>()
// // // // // // // // // // // // // // {
// // // // // // // // // // // // // //     new Beverage
// // // // // // // // // // // // // //     {
// // // // // // // // // // // // // //         Id = 1,
// // // // // // // // // // // // // //         Name = "Tea",
// // // // // // // // // // // // // //         Cost = 10.5,
// // // // // // // // // // // // // //         Quantity = 100
// // // // // // // // // // // // // //     },
// // // // // // // // // // // // // //     new Beverage
// // // // // // // // // // // // // //     {
// // // // // // // // // // // // // //         Id = 2,
// // // // // // // // // // // // // //         Name = "Coffee",
// // // // // // // // // // // // // //         Cost = 20.0,
// // // // // // // // // // // // // //         Quantity = 50
// // // // // // // // // // // // // //     },
// // // // // // // // // // // // // //     new Beverage
// // // // // // // // // // // // // //     {
// // // // // // // // // // // // // //         Id = 3,
// // // // // // // // // // // // // //         Name = "Cold Drink",
// // // // // // // // // // // // // //         Cost = 35.0,
// // // // // // // // // // // // // //         Quantity = 30
// // // // // // // // // // // // // //     },
// // // // // // // // // // // // // //     new Beverage
// // // // // // // // // // // // // //     {
// // // // // // // // // // // // // //         Id = 4,
// // // // // // // // // // // // // //         Name = "Juice",
// // // // // // // // // // // // // //         Cost = 25.0,
// // // // // // // // // // // // // //         Quantity = 40
// // // // // // // // // // // // // //     }
// // // // // // // // // // // // // // };

// // // // // // // // // // // // // // }

// // // // // // // // // // // // public class Car
// // // // // // // // // // // // {
// // // // // // // // // // // //   public string Make { get; set; }

// // // // // // // // // // // //   public string Model { get; set; }

// // // // // // // // // // // //   public int Year { get; set; }

// // // // // // // // // // // //   public virtual double CalaculateCost(double basePrice,int currentYear)
// // // // // // // // // // // //   {
// // // // // // // // // // // //     return basePrice;
// // // // // // // // // // // // }

// // // // // // // // // // // // public class SportsCar : Car
// // // // // // // // // // // // {
// // // // // // // // // // // //   public override double CalaculateCost(double basePrice, int currentYear)
// // // // // // // // // // // //   {


// // // // // // // // // // // //     return basePrice+(basePrice*0.1*(currentYear));
// // // // // // // // // // // //   }
// // // // // // // // // // // // }
// // // // // // // // // // // // public class SUV : Car
// // // // // // // // // // // // {
// // // // // // // // // // // //   public override double CalaculateCost(double basePrice, int currentYear)
// // // // // // // // // // // //   {
// // // // // // // // // // // //        return basePrice+(basePrice*0.05*(currentYear));

// // // // // // // // // // // // }

// // // // // // // // // // // // class Program
// // // // // // // // // // // // {
// // // // // // // // // // // //   public static void Main()
// // // // // // // // // // // //   {
// // // // // // // // // // // //     Console.WriteLine(@"1. Sports car
// // // // // // // // // // // // 2. SUV car
// // // // // // // // // // // // 3. None of the above
// // // // // // // // // // // // Choose the option
// // // // // // // // // // // // ");

// // // // // // // // // // // // int choice=int.Parse(Console.ReadLine());
// // // // // // // // // // // // Car car=new Car();
// // // // // // // // // // // // Console.WriteLine("Enter the make");
// // // // // // // // // // // //       string make=Console.ReadLine();

// // // // // // // // // // // //       Console.WriteLine("Enter the model");

// // // // // // // // // // // //       string model=Console.ReadLine();

// // // // // // // // // // // //       Console.WriteLine("Enter the year car was made");
// // // // // // // // // // // //       int yearMade=int.Parse(Console.ReadLine());
// // // // // // // // // // // //             Console.WriteLine("Enter the base price");
// // // // // // // // // // // //       double price=double.Parse(Console.ReadLine());

// // // // // // // // // // // //       Console.WriteLine("Enter the current year");
// // // // // // // // // // // //       int currentYear=int.Parse(Console.ReadLine());
// // // // // // // // // // // //     if (choice == 1)
// // // // // // // // // // // //     {
// // // // // // // // // // // //       SportsCar sports=new SportsCar();
// // // // // // // // // // // //       sports.Make=make;
// // // // // // // // // // // //       sports.Model=model;
// // // // // // // // // // // //       sports.Year=yearMade;



// // // // // // // // // // // //       Console.WriteLine(sports.CalaculateCost(price,currentYear));

// // // // // // // // // // // //     }else if (choice == 2)
// // // // // // // // // // // //     {
// // // // // // // // // // // //       SUV suv=new SUV();

// // // // // // // // // // // //       suv.Make=make;
// // // // // // // // // // // //       suv.Model=model;
// // // // // // // // // // // //       suv.Year=yearMade;

// // // // // // // // // // // //       Console.WriteLine(suv.CalaculateCost(price,currentYear));
// // // // // // // // // // // //     }
// // // // // // // // // // // //     else
// // // // // // // // // // // //     {
// // // // // // // // // // // //       car.Make=make;
// // // // // // // // // // // //       car.Model=model;
// // // // // // // // // // // //       car.Year=yearMade;

// // // // // // // // // // // //       Console.WriteLine(car.CalaculateCost(price,currentYear));
// // // // // // // // // // // //     }
// // // // // // // // // // // //   }
// // // // // // // // // // // // }
// // // // // // // // // // // // }
// // // // // // // // // // // // }
// // // // // // // // // // // // //   }
// // // // // // // // // // // // // }
// // // // // // // // // // // // // }
// // // // // // // // // // // // // }

// // // // // // // // // // // // // public class Loan
// // // // // // // // // // // // // {
// // // // // // // // // // // // //   private string loanNumber;

// // // // // // // // // // // // //   private string loanProviderName;

// // // // // // // // // // // // //   private double loanAmount;

// // // // // // // // // // // // //   public string LoanNumber { get; set; }

// // // // // // // // // // // // //   public string LoanProviderName { get; set; }

// // // // // // // // // // // // //   public double LoanAmount { get; set; }
// // // // // // // // // // // // // }
// // // // // // // // // // // // // public class PersonalLoan : Loan
// // // // // // // // // // // // // {
// // // // // // // // // // // // //   private int numberOfYears;

// // // // // // // // // // // // //   private float interestRate;

// // // // // // // // // // // // //   public int NumberOfYears { get; set; }

// // // // // // // // // // // // //   public float InterestRate { get; set; }

// // // // // // // // // // // // //   public double CalaculateEMI()
// // // // // // // // // // // // //   {
// // // // // // // // // // // // //     return (LoanAmount+(LoanAmount*NumberOfYears*InterestRate*0.01))/(NumberOfYears*12);
// // // // // // // // // // // // //   }
// // // // // // // // // // // // // }

// // // // // // // // // // // // // public class  HomeLoan : Loan
// // // // // // // // // // // // // {
// // // // // // // // // // // // //   private int houseAge;

// // // // // // // // // // // // //   private float interestRate;

// // // // // // // // // // // // //   public int HouseAge { get; set; }

// // // // // // // // // // // // //   public float InterestRate { get; set; }

// // // // // // // // // // // // //   public double CalaculateEMI()
// // // // // // // // // // // // //   {
// // // // // // // // // // // // //     return (LoanAmount + (LoanAmount * InterestRate * 0.01)) / (HouseAge * 12);

// // // // // // // // // // // // //  }
// // // // // // // // // // // // // }
// // // // // // // // // // // // // class Program
// // // // // // // // // // // // // {

// // // // // // // // // // // // //   public double AddLoan(Loan loan,int opt)
// // // // // // // // // // // // //   {
// // // // // // // // // // // // //     if (opt == 1)
// // // // // // // // // // // // //     {
// // // // // // // // // // // // //       PersonalLoan personal=(PersonalLoan)loan;

// // // // // // // // // // // // //       return personal.CalaculateEMI();
// // // // // // // // // // // // //     }
// // // // // // // // // // // // //     else
// // // // // // // // // // // // //     {
// // // // // // // // // // // // //       HomeLoan home=loan as HomeLoan;

// // // // // // // // // // // // //       return home.CalaculateEMI();
// // // // // // // // // // // // //     }
// // // // // // // // // // // // //   }
// // // // // // // // // // // // //   public static void Main()
// // // // // // // // // // // // //   {
// // // // // // // // // // // // //     Console.WriteLine("Loan Number");
// // // // // // // // // // // // //     string loanNumber=Console.ReadLine();

// // // // // // // // // // // // //     Console.WriteLine("Loan Provider Name");
// // // // // // // // // // // // //     string loanProviderName=Console.ReadLine();

// // // // // // // // // // // // //     Console.WriteLine("Loan Amount Covered");
// // // // // // // // // // // // //     double loanAmount=double.Parse(Console.ReadLine());

// // // // // // // // // // // // //     Console.WriteLine(@"Select
// // // // // // // // // // // // // 1.Personal Loan
// // // // // // // // // // // // // 2.Home Loan 
// // // // // // // // // // // // // ");
// // // // // // // // // // // // // Program p=new Program();

// // // // // // // // // // // // // int choice=int.Parse(Console.ReadLine());

// // // // // // // // // // // // //     if (choice == 1)
// // // // // // // // // // // // //     {
// // // // // // // // // // // // //       PersonalLoan personalLoan=new PersonalLoan();
// // // // // // // // // // // // //       personalLoan.LoanNumber=loanNumber;

// // // // // // // // // // // // //       personalLoan.LoanProviderName=loanProviderName;

// // // // // // // // // // // // //       personalLoan.LoanAmount=loanAmount;

// // // // // // // // // // // // //       Console.WriteLine("ENter number of Years");
// // // // // // // // // // // // //       personalLoan.NumberOfYears=int.Parse(Console.ReadLine());

// // // // // // // // // // // // //       Console.WriteLine("Enter the interest rate");
// // // // // // // // // // // // //       personalLoan.InterestRate=float.Parse(Console.ReadLine());

// // // // // // // // // // // // //       Console.WriteLine(p.AddLoan(personalLoan,choice));
// // // // // // // // // // // // //     }else if (choice == 2)
// // // // // // // // // // // // //     {
// // // // // // // // // // // // //        HomeLoan homeLoan=new HomeLoan();
// // // // // // // // // // // // //       homeLoan.LoanNumber=loanNumber;

// // // // // // // // // // // // //       homeLoan.LoanProviderName=loanProviderName;

// // // // // // // // // // // // //       homeLoan.LoanAmount=loanAmount;
// // // // // // // // // // // // //       Console.WriteLine("Enter the house Age");
// // // // // // // // // // // // //       homeLoan.HouseAge=int.Parse(Console.ReadLine());

// // // // // // // // // // // // //       Console.WriteLine("Enter the interest Rate");
// // // // // // // // // // // // //       homeLoan.InterestRate=float.Parse(Console.ReadLine());

// // // // // // // // // // // // //       Console.WriteLine(p.AddLoan(homeLoan,choice));



// // // // // // // // // // // // //     }

// // // // // // // // // // // // //   }
// // // // // // // // // // // // // 
// // // // // // // // // // // using System.Text;

// // // // // // // // // // // class Insurance
// // // // // // // // // // // {
// // // // // // // // // // //   private string insuranceNo;
// // // // // // // // // // //   private string insurancName;

// // // // // // // // // // //   private double amountCovered;

// // // // // // // // // // //   public string InsuranceNo { get; set; }

// // // // // // // // // // //   public string InsurancName { get; set; }

// // // // // // // // // // //   public double AmountCovered { get; set; }
// // // // // // // // // // // }

// // // // // // // // // // // class MotorInsurance : Insurance
// // // // // // // // // // // {
// // // // // // // // // // //   private double idv;

// // // // // // // // // // //   private float depPercent;

// // // // // // // // // // //   public double Idv { get; set; }

// // // // // // // // // // //   public float DepPercent { get; set; }

// // // // // // // // // // //   public double CalculatePremium()
// // // // // // // // // // //   {
// // // // // // // // // // //     Idv=AmountCovered- (( AmountCovered*DepPercent)/100);

// // // // // // // // // // //     return Idv*0.03;
// // // // // // // // // // //   }
// // // // // // // // // // // }

// // // // // // // // // // // class LifeInsurance : Insurance
// // // // // // // // // // // {
// // // // // // // // // // //   private int policyTerm;
// // // // // // // // // // //   private float benefitPercent;

// // // // // // // // // // //   public int PolicyTerm { get; set; }

// // // // // // // // // // //   public float BenefitPercent { get; set; }


// // // // // // // // // // //   public double CalculatePremium()
// // // // // // // // // // //   {
// // // // // // // // // // //     return (AmountCovered-((AmountCovered*BenefitPercent)/100))/PolicyTerm;
// // // // // // // // // // //   }
// // // // // // // // // // // }

// // // // // // // // // // // class Program
// // // // // // // // // // // {
// // // // // // // // // // //   public static void Main()
// // // // // // // // // // //   {

// // // // // // // // // // //     Program p=new Program();
// // // // // // // // // // //     Console.WriteLine(@"Select
// // // // // // // // // // // 1.Life Insurance
// // // // // // // // // // // 2.Motor Insurance
// // // // // // // // // // // ");
// // // // // // // // // // // int choice=int.Parse(Console.ReadLine());

// // // // // // // // // // // Console.WriteLine("Insurance Number : ");
// // // // // // // // // // // string insuranceNo=Console.ReadLine();

// // // // // // // // // // // Console.WriteLine("Insurance name");
// // // // // // // // // // // string name=Console.ReadLine();
// // // // // // // // // // // Console.WriteLine("Amount Coveres");
// // // // // // // // // // // double amountCovered=double.Parse(Console.ReadLine());

// // // // // // // // // // //     if (choice == 1)
// // // // // // // // // // //     {
// // // // // // // // // // //      MotorInsurance motor=new MotorInsurance();

// // // // // // // // // // //       Console.WriteLine("Enter idv");
// // // // // // // // // // //       double idv=double.Parse(Console.ReadLine());

// // // // // // // // // // //       Console.WriteLine("Enter DepPercent");

// // // // // // // // // // //       float depPercent=float.Parse(Console.ReadLine());

// // // // // // // // // // // motor.InsuranceNo=insuranceNo;
// // // // // // // // // // // motor.InsurancName=name;
// // // // // // // // // // //       motor.AmountCovered=amountCovered;

// // // // // // // // // // //       motor.Idv=idv;
// // // // // // // // // // //       motor.DepPercent=depPercent;

// // // // // // // // // // //       Console.WriteLine(p.AddPolicy(motor,choice));


// // // // // // // // // // //     }else if (choice == 2)
// // // // // // // // // // //     {
// // // // // // // // // // //       LifeInsurance life=new LifeInsurance();

// // // // // // // // // // //       Console.WriteLine("Enter Policy term");
// // // // // // // // // // //       int policyTerm=int.Parse(Console.ReadLine());

// // // // // // // // // // //       Console.WriteLine("Enter the BenefitPerxcert");

// // // // // // // // // // //       float benefitPercent=float.Parse(Console.ReadLine());

// // // // // // // // // // //       life.InsuranceNo=insuranceNo;
// // // // // // // // // // //       life.InsurancName=name;
// // // // // // // // // // //       life.AmountCovered=amountCovered;
// // // // // // // // // // //       life.PolicyTerm=policyTerm;
// // // // // // // // // // //       life.BenefitPercent=benefitPercent;

// // // // // // // // // // //       Console.WriteLine(p.AddPolicy(life,choice));
// // // // // // // // // // //     }




// // // // // // // // // // //   }

// // // // // // // // // // //   public double AddPolicy(Insurance ins, int opt)
// // // // // // // // // // //   {
// // // // // // // // // // //     if (opt == 1)
// // // // // // // // // // //     {
// // // // // // // // // // //       MotorInsurance motor=(MotorInsurance)ins;
// // // // // // // // // // //       return motor.CalculatePremium();
// // // // // // // // // // //     }else if (opt == 2)
// // // // // // // // // // //     {
// // // // // // // // // // //       LifeInsurance life=(LifeInsurance)ins;

// // // // // // // // // // //       return life.CalculatePremium();
// // // // // // // // // // //     }

// // // // // // // // // // //     return 0;
// // // // // // // // // // //   }
// // // // // // // // // // // }

// // // // // // // // // // public abstract class Employee
// // // // // // // // // // {
// // // // // // // // // //   public string Id { get; set; }

// // // // // // // // // //   public string Name { get; set; }

// // // // // // // // // //   public double Salary { get; set; }


// // // // // // // // // //   public bool ValidateEmployeeid()
// // // // // // // // // //   {
// // // // // // // // // //     if (Id.Length != 5)
// // // // // // // // // //     {
// // // // // // // // // //       return false;
// // // // // // // // // //     }

// // // // // // // // // //     if(Id[0]=='E' && Id[1]=='M' && char.IsLetter(Id[2]) && char.IsLetter(Id[3])&& char.IsLetter(Id[4]))
// // // // // // // // // //     {
// // // // // // // // // //       return true;
// // // // // // // // // //     }

// // // // // // // // // //     return false;
// // // // // // // // // //   }

// // // // // // // // // //   public abstract Employee SalaryCalculation();

// // // // // // // // // // }
// // // // // // // // // // class Permanent:Employee
// // // // // // // // // // {
// // // // // // // // // //   public double BasicPay { get; set; }

// // // // // // // // // //   public override Employee SalaryCalculation()
// // // // // // // // // //   {

// // // // // // // // // //     double da=BasicPay*0.5;

// // // // // // // // // //     double hra=BasicPay*0.3;

// // // // // // // // // //     this.Salary=BasicPay+da+hra;

// // // // // // // // // //     return this;
// // // // // // // // // //   }



// // // // // // // // // // }
// // // // // // // // // // class Temperoary : Employee
// // // // // // // // // // {
// // // // // // // // // //   public int HrsWorked { get; set; }

// // // // // // // // // //   public int HrlyWages { get; set; }


// // // // // // // // // //   public override Employee SalaryCalculation()
// // // // // // // // // //   {
// // // // // // // // // //      this.Salary= HrlyWages*HrsWorked;

// // // // // // // // // //      return this;
// // // // // // // // // //   }
// // // // // // // // // // }

// // // // // // // // // // class Program
// // // // // // // // // // {
// // // // // // // // // //   public static void Main()
// // // // // // // // // //   {
// // // // // // // // // //     Console.WriteLine(@"1.Permanent
// // // // // // // // // // 2.Temporary
// // // // // // // // // // Choose the employee type
// // // // // // // // // // ");
// // // // // // // // // // int choice=int.Parse(Console.ReadLine());

// // // // // // // // // // Console.WriteLine("Enter the id");
// // // // // // // // // // string id=Console.ReadLine();
// // // // // // // // // // Console.WriteLine("Enter the name");
// // // // // // // // // // string name=Console.ReadLine();


// // // // // // // // // //     if (choice == 1)
// // // // // // // // // //     {
// // // // // // // // // //       Permanent permanent=new Permanent();


// // // // // // // // // //       permanent.Id=id;
// // // // // // // // // //       permanent.Name=name;

// // // // // // // // // //       Console.WriteLine("Enter the basic pay");
// // // // // // // // // //       permanent.BasicPay=double.Parse(Console.ReadLine());
// // // // // // // // // // var res=permanent.SalaryCalculation();

// // // // // // // // // // Console.WriteLine($"id {res.Id}--Name {res.Name}--{res.Salary}");


// // // // // // // // // //     }else if (choice == 2)
// // // // // // // // // //     {
// // // // // // // // // //       Temperoary temperoary=new Temperoary();
// // // // // // // // // //       Console.WriteLine("Enter hours workes");
// // // // // // // // // //       temperoary.HrsWorked=int.Parse(Console.ReadLine());

// // // // // // // // // //       Console.WriteLine("ENter hourly worked");

// // // // // // // // // //       temperoary.HrlyWages=int.Parse(Console.ReadLine());

// // // // // // // // // //       temperoary.Id=id;
// // // // // // // // // //       temperoary.Name=name;

// // // // // // // // // //       var res=temperoary.SalaryCalculation();
// // // // // // // // // //       Console.WriteLine($"id {res.Id}--Name {res.Name}--{res.Salary}");
// // // // // // // // // //     }
// // // // // // // // // //   }
// // // // // // // // // // }

// // // // // // // // // public interface IAccount
// // // // // // // // // {
// // // // // // // // //   public string AccountNumber { get; set; }

// // // // // // // // //   public double Balance { get; set; }

// // // // // // // // //   public double InterestRate { get; set; }

// // // // // // // // //   public double CalculateInterest();
// // // // // // // // // }

// // // // // // // // // class SavingsAccount : IAccount
// // // // // // // // // {
// // // // // // // // // public string AccountNumber { get; set; }

// // // // // // // // //   public double Balance { get; set; }

// // // // // // // // //   public double InterestRate { get; set; }  
// // // // // // // // //   public double CalculateInterest()
// // // // // // // // //   {
// // // // // // // // //     double interest=(Balance*InterestRate)/100;
// // // // // // // // //     if (Balance < 1000)
// // // // // // // // //     {
// // // // // // // // //       interest=interest-interest*0.1/100.0;
// // // // // // // // //     }

// // // // // // // // //     return interest;
// // // // // // // // //   }
// // // // // // // // // }

// // // // // // // // //  class CheckingAccount : IAccount
// // // // // // // // // {
// // // // // // // // // public string AccountNumber { get; set; }

// // // // // // // // //   public double Balance { get; set; }

// // // // // // // // //   public double InterestRate { get; set; }
// // // // // // // // //   public double CalculateInterest(){
// // // // // // // // //    double interest=(Balance*InterestRate)/100;
// // // // // // // // //     if (Balance < 5000)
// // // // // // // // //     {
// // // // // // // // //       interest=interest-interest*.5/100.0;
// // // // // // // // //     }

// // // // // // // // //     return  interest;
// // // // // // // // //   }

// // // // // // // // // }
// // // // // // // // // class Program
// // // // // // // // // {
// // // // // // // // //   public static void Main()
// // // // // // // // //   {

// // // // // // // // //     Console.WriteLine(@"1. Savings account
// // // // // // // // // 2. Checking account
// // // // // // // // // Choose the option
// // // // // // // // // ");
// // // // // // // // //     int choice=int.Parse(Console.ReadLine());
// // // // // // // // //     Console.WriteLine("ENter the account number");

// // // // // // // // //     string accountNumber=Console.ReadLine();

// // // // // // // // //     Console.WriteLine("Enter the balance amount");

// // // // // // // // //     double balance=double.Parse(Console.ReadLine());

// // // // // // // // //     Console.WriteLine("ENter the interest rate");

// // // // // // // // //     double interest=double.Parse(Console.ReadLine());
// // // // // // // // //     if (choice == 1)
// // // // // // // // //     {
// // // // // // // // //       SavingsAccount savings=new SavingsAccount();
// // // // // // // // //       savings.AccountNumber=accountNumber;
// // // // // // // // //       savings.Balance=balance;
// // // // // // // // //       savings.InterestRate=interest;

// // // // // // // // //       Console.WriteLine(savings.CalculateInterest());
// // // // // // // // //     }else if (choice == 2)
// // // // // // // // //     {
// // // // // // // // //       CheckingAccount checking=new CheckingAccount();

// // // // // // // // //        checking.AccountNumber=accountNumber;
// // // // // // // // //       checking.Balance=balance;
// // // // // // // // //       checking.InterestRate=interest;

// // // // // // // // //       Console.WriteLine(checking.CalculateInterest());

// // // // // // // // //     }



// // // // // // // // //   }
// // // // // // // // // }
// // // // // // // // // class Employee<Y> where Y : class
// // // // // // // // // {
// // // // // // // // //   public int Id { get; set; }

// // // // // // // // //   public string Name { get; set; }

// // // // // // // // //   public string DOB { get; set; }

// // // // // // // // //   public bool UsernamePasswordChecking<T>(T employId,Y employDOB)
// // // // // // // // //   {
// // // // // // // // //     foreach (var item in Program.EmployeesList)
// // // // // // // // //     {
// // // // // // // // //       if (item.Id.CompareTo(employId)==0 && (item.DOB.CompareTo(employDOB)==0))
// // // // // // // // //       {
// // // // // // // // //         return true;
// // // // // // // // //       }

// // // // // // // // //     }
// // // // // // // // //     return false;

// // // // // // // // //   }

// // // // // // // // //   public double SalaryCalculation(double basicPay)
// // // // // // // // //   {
// // // // // // // // //     double da=basicPay*0.4;

// // // // // // // // //     double hr=basicPay*0.2;

// // // // // // // // //     return basicPay+da+hr;
// // // // // // // // //   }
// // // // // // // // // }
// // // // // // // // // class Program
// // // // // // // // // {
// // // // // // // // //  public static List<Employee<string>> EmployeesList=new List<Employee<string>>()
// // // // // // // // //   {
// // // // // // // // //   new Employee<string> {Id=180315,Name="Rosy", DOB="10/07/1999"},

// // // // // // // // //   new Employee<string>{Id=180316,Name="David",DOB="05/03/1998"},
// // // // // // // // //   new Employee<string>{Id=180317,Name="Peter",DOB="12/12/2000"}
// // // // // // // // //   };

// // // // // // // // //   public static void Main()
// // // // // // // // //   {
// // // // // // // // //     Employee<string> employee=new Employee<string>();
// // // // // // // // //     Console.WriteLine("ENter the username");

// // // // // // // // //     int username=int.Parse(Console.ReadLine());
// // // // // // // // //     employee.Id=username;

// // // // // // // // //     Console.WriteLine("Enterr user name");
// // // // // // // // //     string name=Console.ReadLine();
// // // // // // // // //     employee.Name=name;

// // // // // // // // //     Console.WriteLine("Enter the DOB");

// // // // // // // // //     string dob=Console.ReadLine();

// // // // // // // // //     employee.DOB=dob;

// // // // // // // // //     Console.WriteLine("ENter the bsic paye");

// // // // // // // // //     double pay=double.Parse(Console.ReadLine());


// // // // // // // // //     if (employee.UsernamePasswordChecking<int>(username, dob))
// // // // // // // // //     {
// // // // // // // // //       Console.WriteLine(employee.SalaryCalculation(pay));
// // // // // // // // //     }
// // // // // // // // //   }
// // // // // // // // // }
// // // // // // // // class Jwellery{
// // // // // // // //   public string Id { get; set; }

// // // // // // // //   public string Type { get; set; }

// // // // // // // //   public string Material { get; set; }

// // // // // // // //   public int Price { get; set; }
// // // // // // // // }
// // // // // // // // class JwelleryUtility
// // // // // // // // {
// // // // // // // //   public Dictionary<string,string> GetJwelleryDetails(string id)
// // // // // // // //   {
// // // // // // // //     Dictionary<string,string> result=new Dictionary<string, string>();
// // // // // // // //     foreach (var item in Program.jwelleryDetails.Values)
// // // // // // // //     {
// // // // // // // //       if (item.Id == id)
// // // // // // // //       {
// // // // // // // //         result.Add(id, $"{item.Type}_{item.Material}");
// // // // // // // //         break;

// // // // // // // //       }

// // // // // // // //     }
// // // // // // // //     return result;
// // // // // // // //   }

// // // // // // // //   public Dictionary<string,Jwellery> UpdateJwellery(string id, int price)
// // // // // // // //   {
// // // // // // // //     Dictionary<string, Jwellery> result=new Dictionary<string, Jwellery>();

// // // // // // // //     foreach (var item in Program.jwelleryDetails.Values)
// // // // // // // //     {
// // // // // // // //       if (item.Id == id)
// // // // // // // //       {
// // // // // // // //         item.Price=price;
// // // // // // // //         result.Add(id,item);
// // // // // // // //         break;
// // // // // // // //       }

// // // // // // // //     }
// // // // // // // //     return result;

// // // // // // // //   }
// // // // // // // // }

// // // // // // // // class Program{

// // // // // // // //   public static Dictionary<int, Jwellery> jwelleryDetails = new Dictionary<int, Jwellery>()
// // // // // // // // {
// // // // // // // //     {1, new Jwellery { Id = "JW01", Type = "Silver", Material = "Ring",      Price = 10000 }},
// // // // // // // //     {2, new Jwellery { Id = "JW02", Type = "Gold",   Material = "Necklace", Price = 55000 }},
// // // // // // // //     {3, new Jwellery { Id = "JW03", Type = "Diamond",Material = "Earrings", Price = 75000 }},
// // // // // // // //     {4, new Jwellery { Id = "JW04", Type = "Platinum",Material = "Bracelet",Price = 65000 }},
// // // // // // // //     {5, new Jwellery { Id = "JW05", Type = "Silver", Material = "Anklet",   Price = 12000 }}
// // // // // // // // };



// // // // // // // //   public static void Main()
// // // // // // // //   {
// // // // // // // //     JwelleryUtility jwellery=new JwelleryUtility();

// // // // // // // //     while (true)
// // // // // // // //     {
// // // // // // // //       Console.WriteLine(@"1. Get Jewellery Details
// // // // // // // // 2. Update Price
// // // // // // // // 3. Exit

// // // // // // // // Enter your choice");
// // // // // // // // int choice=int.Parse(Console.ReadLine());

// // // // // // // //       if (choice == 1)
// // // // // // // //       {
// // // // // // // //         Console.WriteLine("ENter the id to get the details");
// // // // // // // //         string id=Console.ReadLine();
// // // // // // // //         var res =jwellery.GetJwelleryDetails(id);

// // // // // // // //         if (res.Count == 0)
// // // // // // // //         {
// // // // // // // //           Console.WriteLine("id is not valid");
// // // // // // // //         }else{

// // // // // // // //         foreach (var item in res)
// // // // // // // //         {
// // // // // // // //           Console.WriteLine($"{item.Key}--{item.Value}");

// // // // // // // //         }
// // // // // // // //         }
// // // // // // // //       }else if (choice == 2)
// // // // // // // //       {
// // // // // // // //         Console.WriteLine("Enter the id");
// // // // // // // //         string id=Console.ReadLine();
// // // // // // // //         Console.WriteLine("Enter the price to update");

// // // // // // // //         int price=int.Parse(Console.ReadLine());
// // // // // // // //         var res1=jwellery.UpdateJwellery(id,price);
// // // // // // // //          if (res1.Count == 0)
// // // // // // // //         {
// // // // // // // //           Console.WriteLine("id is not valid");
// // // // // // // //         }{

// // // // // // // //         foreach (var res in res1)
// // // // // // // //         {
// // // // // // // //                   Console.WriteLine($"{res.Key}--{res.Value.Price}--{res.Value.Type}--{res.Value.Material}");


// // // // // // // //         }
// // // // // // // //         }



// // // // // // // //       }else if (choice == 3)
// // // // // // // //       {
// // // // // // // //         break;
// // // // // // // //       }
// // // // // // // //     }

// // // // // // // //   }

// // // // // // // // }

// // // // // // // class UserInput
// // // // // // // {
// // // // // // //   private int[] values=new int[5];

// // // // // // //   public int this[int index]
// // // // // // //   {
// // // // // // //     get{return values[index];}

// // // // // // //     set{values[index]=value ;}
// // // // // // //   }

// // // // // // //   public int Sum()
// // // // // // //   {
// // // // // // //     int sum=0;

// // // // // // //     for (int i = 0; i <5; i++)
// // // // // // //     {
// // // // // // //       sum+=values[i];

// // // // // // //     }

// // // // // // //     return sum;

// // // // // // //   }


// // // // // // // }

// // // // // // // class Program
// // // // // // // {
// // // // // // //   public static void Main()
// // // // // // //   {
// // // // // // //     UserInput user=new UserInput();

// // // // // // //     for (int i = 0; i < 5; i++)
// // // // // // //     {
// // // // // // //       user[i]=int.Parse(Console.ReadLine());

// // // // // // //     }

// // // // // // //     Console.WriteLine(user.Sum());

// // // // // // //   }
// // // // // // // // }

// // // // // // // public static class Movie
// // // // // // // {
// // // // // // //   public static string MovieName { get; set; }

// // // // // // //   public static string ScreenNumber { get; set; }

// // // // // // //   public static double TicketPrice { get; set; }

// // // // // // //   public static int NoOfTickets { get; set; }
// // // // // // // }

// // // // // // // class MovieUtility
// // // // // // // {
// // // // // // //   public double CalculateTicketFare(string seatingType)
// // // // // // //   {
// // // // // // //     double  subcharge=0;

// // // // // // //     if (seatingType == "VIP")
// // // // // // //     {
// // // // // // //       subcharge=Movie.TicketPrice*50/100.0;
// // // // // // //     }else if (seatingType == "Premium")
// // // // // // //     {
// // // // // // //       subcharge=Movie.TicketPrice*30/100.0;
// // // // // // //     }else if (seatingType == "Standard")
// // // // // // //     {
// // // // // // //       subcharge=0;

// // // // // // //     }
// // // // // // //     return Movie.TicketPrice*Movie.NoOfTickets +Movie.NoOfTickets*2+subcharge*Movie.NoOfTickets;

// // // // // // //   }
// // // // // // // }

// // // // // // // class Program
// // // // // // // {
// // // // // // //   public static void Main()
// // // // // // //   {
// // // // // // //     Console.WriteLine("Enter the Movie Name");
// // // // // // //     Movie.MovieName=Console.ReadLine();
// // // // // // //     Console.WriteLine("Enter the screen number");
// // // // // // //     Movie.ScreenNumber=Console.ReadLine();

// // // // // // //     Console.WriteLine("Enter the  no. of tickes");
// // // // // // //     Movie.NoOfTickets=int.Parse(Console.ReadLine());

// // // // // // //     Console.WriteLine("ENter the price of ticket");
// // // // // // //     Movie.TicketPrice=double.Parse(Console.ReadLine());

// // // // // // //     Console.WriteLine("ENter the seating type");
// // // // // // //     string seatingType=Console.ReadLine();

// // // // // // //     MovieUtility movie=new MovieUtility();

// // // // // // //     Console.WriteLine(movie.CalculateTicketFare(seatingType));



// // // // // // //   }
// // // // // // // }

// // // // // // // sealed class Account
// // // // // // // {
// // // // // // //   public string AccountNumber { get; set; }

// // // // // // //   public double Balance { get; set; }

// // // // // // //   public double InterestRate { get; set; }
// // // // // // // }

// // // // // // // public class AccountUtility
// // // // // // // {
// // // // // // //   public double CalculateInterest()
// // // // // // //   {
// // // // // // //     return Program.accountObj.Balance*Program.accountObj.InterestRate/100.0;

// // // // // // //   }
// // // // // // // }

// // // // // // // public class Program
// // // // // // // {
// // // // // // //   internal static Account accountObj=new Account();

// // // // // // //   public static void Main()
// // // // // // //   {
// // // // // // //     Console.WriteLine("Enter the account number");
// // // // // // //     accountObj.AccountNumber=Console.ReadLine();

// // // // // // //     Console.WriteLine("Enter the Balance AMount");
// // // // // // //     accountObj.Balance=double.Parse(Console.ReadLine());
// // // // // // //     Console.WriteLine("ENter the interestRate ");
// // // // // // //     accountObj.InterestRate=int.Parse(Console.ReadLine());
// // // // // // //     AccountUtility utility=new AccountUtility();

// // // // // // //     Console.WriteLine(utility.CalculateInterest());

// // // // // // //   }
// // // // // // // }


// // // // // // // using System.Runtime.Serialization;

// // // // // // // enum CardType
// // // // // // // {
// // // // // // //   Gold,
// // // // // // //   Silver,
// // // // // // //   Bronze,
// // // // // // //   Null
// // // // // // // }

// // // // // // // struct Purchase
// // // // // // // {
// // // // // // //   public CardType MemberCardType { get; set; }

// // // // // // //   public double CalculateNetPayableAmount(CardType type,double purchaseAmount)
// // // // // // //   {
// // // // // // //     double amount=0;
// // // // // // //     if (type == CardType.Gold)
// // // // // // //     {
// // // // // // //       amount=1000;
// // // // // // //     }else if (type == CardType.Silver)
// // // // // // //     {
// // // // // // //       amount=500;
// // // // // // //     }else if (type == CardType.Bronze)
// // // // // // //     {
// // // // // // //       amount=200;
// // // // // // //     }
// // // // // // //     else
// // // // // // //     {
// // // // // // //       amount=0;
// // // // // // //     }

// // // // // // //     return purchaseAmount-amount;
// // // // // // //   }
// // // // // // // }
// // // // // // // class Program
// // // // // // // {
// // // // // // //   public static void Main()
// // // // // // //   {
// // // // // // //     Console.WriteLine("Enter purchase Amount");
// // // // // // //     double amount=double.Parse(Console.ReadLine());

// // // // // // //     Console.WriteLine("Enter card type");
// // // // // // //     CardType str=(CardType)Enum.Parse(typeof (CardType),Console.ReadLine());

// // // // // // //     Purchase purchase=new Purchase();



// // // // // // //     Console.WriteLine(purchase.CalculateNetPayableAmount(str,amount));


// // // // // // //   }
// // // // // // // }

// // // // // // // class Program
// // // // // // // {

// // // // // // //   public int[] GetRandomNumbersByRange(int minRange,int maxRange)
// // // // // // //   {
// // // // // // //     Random random=new Random();
// // // // // // //     int[] arr=new int[3];

// // // // // // //     for (int i = 0; i < 3; i++)
// // // // // // //     {
// // // // // // //       arr[i]=random.Next(minRange,maxRange);

// // // // // // //     }

// // // // // // //     return arr;
// // // // // // //   }

// // // // // // //   public int GenerateRandomNumberBySeedValue(int seed)
// // // // // // //   {


// // // // // // //     return  new Random(seed).Next();
// // // // // // //   }
// // // // // // //   public static void Main()
// // // // // // //   {
// // // // // // //     Program pr=new Program();
// // // // // // //     Console.WriteLine("Enter the min range");
// // // // // // //     int minRange=int.Parse(Console.ReadLine());

// // // // // // // Console.WriteLine("Enter the max range");
// // // // // // //     int maxRange=int.Parse(Console.ReadLine());

// // // // // // //     Console.WriteLine(pr.GetRandomNumbersByRange(minRange,maxRange));

// // // // // // //     Console.WriteLine("Enter the seed value");

// // // // // // //     int seed=int.Parse(Console.ReadLine());

// // // // // // //     Console.WriteLine(pr.GenerateRandomNumberBySeedValue(seed));







// // // // // // //   }
// // // // // // // }

// // // // // // // class Account
// // // // // // // {
// // // // // // //   public string AccountNumber { get; set; }

// // // // // // //   public decimal Balance { get; set; }

// // // // // // //   public decimal Deposit(decimal amount)
// // // // // // //   {
// // // // // // //     if (amount <= 0)
// // // // // // //     {
// // // // // // //       throw new ArgumentException("Deposit amount be positive");

// // // // // // //     }

// // // // // // //     Balance+=amount;

// // // // // // //     return Balance;
// // // // // // //   }

// // // // // // //   public decimal Withdraw(decimal amount)
// // // // // // //   {
// // // // // // //     if (amount <= 0)
// // // // // // //     {
// // // // // // //       throw new ArgumentException("Withdraw amount must be positive");
// // // // // // //     }

// // // // // // //     if (Balance <= amount)
// // // // // // //     {
// // // // // // //       throw new InvalidOperationException("Insufficient funds");
// // // // // // //     }

// // // // // // //     Balance-=amount;

// // // // // // //     return Balance;
// // // // // // //   }
// // // // // // // }

// // // // // // // class Program
// // // // // // // {
// // // // // // //   public static void Main()
// // // // // // //   {
// // // // // // //     Console.WriteLine(@"1. Deposit
// // // // // // // 2. Withdraw
// // // // // // // Enter the choice
// // // // // // // ");
// // // // // // // int choice=int.Parse(Console.ReadLine());

// // // // // // // Account account=new Account();
// // // // // // // Console.WriteLine("Enter the account number");
// // // // // // // account.AccountNumber=Console.ReadLine();

// // // // // // // Console.WriteLine("Enter the balance");
// // // // // // // account.Balance=decimal.Parse(Console.ReadLine());
// // // // // // // try{

// // // // // // //     if (choice == 1)
// // // // // // //     {
// // // // // // //       Console.WriteLine("Enter the amount to be depsoit");
// // // // // // //       decimal amount=decimal.Parse(Console.ReadLine());

// // // // // // //       Console.WriteLine(account.Deposit(amount));
// // // // // // //     }else if (choice == 2)
// // // // // // //     {
// // // // // // //       Console.WriteLine("Enter the amount to withdraw");

// // // // // // //       decimal amount=decimal.Parse(Console.ReadLine());

// // // // // // //       Console.WriteLine(account.Withdraw(amount));
// // // // // // //     }
// // // // // // // }
// // // // // // // catch(ArgumentException e)
// // // // // // //     {
// // // // // // //       Console.WriteLine(e.Message);
// // // // // // //     }
// // // // // // //     catch(InvalidOperationException e)
// // // // // // //     {
// // // // // // //       Console.WriteLine(e.Message);
// // // // // // //     }
// // // // // // //   }
// // // // // // // }

// // // // // // class InvalidFlavourException : Exception
// // // // // // {
// // // // // //   public InvalidFlavourException(string msg) : base(msg)
// // // // // //   {

// // // // // //   }
// // // // // // }

// // // // // // class InvalidQuantityException : Exception
// // // // // // {
// // // // // //   public InvalidQuantityException(string msg) : base(msg)
// // // // // //   {

// // // // // //   }
// // // // // // }

// // // // // // class Cake
// // // // // // {
// // // // // //   public string Flavour { get; set; }

// // // // // //   public int QuantityInKg { get; set; }

// // // // // //   public double PricePerkg { get; set; }


// // // // // //   public bool CakeOrder()
// // // // // //   {
// // // // // //     if(Flavour!="Choclate" && Flavour!="Red Velvet" && Flavour != "Vanilla")
// // // // // //     {
// // // // // //     throw new InvalidFlavourException("Flavour not available .Please select the available flavour");
// // // // // //     }

// // // // // //     if (QuantityInKg <= 0)
// // // // // //     {
// // // // // //       throw new InvalidQuantityException("Quantity must be greater than zero");
// // // // // //     }

// // // // // //     return true;
// // // // // //   }

// // // // // //   public double CalculatePrice()
// // // // // //   {
// // // // // //     double discount=0;
// // // // // //     if (Flavour == "Vanilla")
// // // // // //     {
// // // // // //       discount=3;
// // // // // //     }else if (Flavour == "Choclate")
// // // // // //     {
// // // // // //       discount=5;
// // // // // //     }else if(Flavour=="Red Velvet")
// // // // // //     {
// // // // // //       discount=10;
// // // // // //     }

// // // // // //     double total=QuantityInKg*PricePerkg;

// // // // // //     return total-(total*discount/100.0);
// // // // // //   }
// // // // // // }
// // // // // // class Program
// // // // // // {
// // // // // //   public static void Main()
// // // // // //   {
// // // // // //     Cake cake=new Cake();
// // // // // //     Console.WriteLine("ENter the flavour");
// // // // // //     cake.Flavour=Console.ReadLine();

// // // // // //     Console.WriteLine("Enter the quantity");
// // // // // //     cake.QuantityInKg=int.Parse(Console.ReadLine());
// // // // // //     Console.WriteLine("Enter the price");
// // // // // //     cake.PricePerkg=double.Parse(Console.ReadLine());

// // // // // //     try
// // // // // //     {
// // // // // //       if (cake.CakeOrder())
// // // // // //       {
// // // // // //         Console.WriteLine(cake.CalculatePrice());
// // // // // //       }

// // // // // //     }catch(InvalidFlavourException e)
// // // // // //     {
// // // // // //       Console.WriteLine(e.Message);
// // // // // //     }catch(InvalidQuantityException e)
// // // // // //     {
// // // // // //       Console.WriteLine(e.Message);
// // // // // //     }
// // // // // //   }
// // // // // // }
// // // // // using System.Collections;
// // // // // using System;
// // // // // public class Program{

// // // // //   public static ArrayList Attendance =new ArrayList()
// // // // //   {
// // // // //     "John","Peter","Jacob","Archie","Sophie","Veronica","Elizabeth","Charles"

// // // // //   };
// // // // //   public bool RemoveStudent(string name)
// // // // //   {
// // // // //     if (Program.Attendance.Contains(name))
// // // // //     {
// // // // //       Program.Attendance.Remove(name);

// // // // //       return true;
// // // // //     }

// // // // //     return false;
// // // // //   }
// // // // //   public void SortTheAttendance()
// // // // //   {
// // // // //     Program.Attendance.Sort();
// // // // //   }

// // // // //   public static void Main()
// // // // //   {
// // // // //     Program p=new Program();

// // // // //     Console.WriteLine(@"1. Remove student
// // // // // 2. Sort attendance
// // // // // Enter your choice
// // // // // ");

// // // // // int choice=int.Parse(Console.ReadLine());

// // // // //     if (choice == 1)
// // // // //     {
// // // // //       Console.WriteLine("ENter the student name");
// // // // //       string name=Console.ReadLine();
// // // // //       if (p.RemoveStudent(name))
// // // // //       {
// // // // //         Console.WriteLine("Remove SucessFully");
// // // // //       }
// // // // //       else
// // // // //       {
// // // // //         Console.WriteLine("Student not available");
// // // // //       }
// // // // //     }
// // // // //     if (choice == 2)
// // // // //     {
// // // // //       p.SortTheAttendance();

// // // // //       foreach (var item in Program.Attendance)
// // // // //       {
// // // // //         Console.WriteLine(item);

// // // // //       }
// // // // //     }
// // // // //   }


// // // // // }

// // // // public class Case
// // // // {
// // // //   public int CaseNo { get; set; }

// // // //   public string CaseCode { get; set; }

// // // //   public string CaseConent { get; set; }

// // // //   public DateTime Date { get; set; }


// // // // }

// // // // class Program
// // // // {
// // // //   public static List<Case> CaseFile=new List<Case>();

// // // //   public bool AddToList(Case caseObj)
// // // //   {
// // // //     Program.CaseFile.Add(caseObj);

// // // //     return  true;
// // // //   }

// // // //   public bool DeleteFromList(int caseNo)
// // // //   {
// // // //     foreach (var item in Program.CaseFile)
// // // //     {
// // // //       if (item.CaseNo == caseNo)
// // // //       {
// // // //         Program.CaseFile.Remove(item);

// // // //         return true;
// // // //       }

// // // //     }
// // // //     return false;
// // // //   }

// // // //   public static void Main()
// // // //   {
// // // //     Program p=new Program();


// // // //     while (true)
// // // //     {
// // // //       Console.WriteLine(@"1. Add to the list
// // // // 2. Delete from the list
// // // // Enter your choice
// // // // ");

// // // // int choice=int.Parse(Console.ReadLine());

// // // //       if (choice == 1)
// // // //       {
// // // //          Case case1=new Case();
// // // //          Console.WriteLine("Enter the case no");
// // // //          case1.CaseNo=int.Parse(Console.ReadLine());

// // // //          Console.WriteLine("Enter the case code");
// // // //          case1.CaseCode=Console.ReadLine();

// // // //          Console.WriteLine("Enter the case content");
// // // //          case1.CaseConent=Console.ReadLine();

// // // //          Console.WriteLine("Enterr the date");
// // // //          case1.Date=DateTime.Parse(Console.ReadLine());

// // // //         if (p.AddToList(case1))
// // // //         {
// // // //           Console.WriteLine("Added SucessFully");
// // // //         }


// // // //       }else if (choice == 2)
// // // //       {
// // // //         Console.WriteLine("ENter the case no");
// // // //         int casno=int.Parse(Console.ReadLine());
// // // //         if (p.DeleteFromList(casno))
// // // //         {
// // // //           Console.WriteLine("Removed Sucesfully");
// // // //         }
// // // //       }
// // // //     }
// // // //   }

// // // // }

// // // class Mobile
// // // {
// // //   public string Model { get; set; }

// // //   public string Brand { get; set; }

// // //   public int Price { get; set; }
// // // }
// // // class MobileUtility
// // // {
// // //   public void AddMobileDetails(string model,string brand,int price)
// // //   {
// // //     Mobile mobile=new Mobile();

// // //     mobile.Brand=brand;
// // //     mobile.Model=model;
// // //     mobile.Price=price;

// // //     Program.mobileDetails.Add(Program.mobileDetails.Count+1,mobile);
// // //   }

// // //   public SortedDictionary<string,List<Mobile>> GroupMobileByBrand()
// // //   {
// // //     SortedDictionary<string,List<Mobile>> res=new SortedDictionary<string, List<Mobile>>();

// // //     foreach (var item in Program.mobileDetails)
// // //     {


// // //       if (res.ContainsKey(item.Value.Brand))
// // //       {
// // //         res[item.Value.Brand].Add(item.Value);

// // //       }
// // //       else
// // //       {
// // //         List<Mobile> mobiles=new List<Mobile>();
// // //         mobiles.Add(item.Value);
// // //         res.Add(item.Value.Brand,mobiles);
// // //       }



// // //     }
// // //     return res;

// // //   }
// // // }

// // // class Program
// // // {
// // //   public static SortedDictionary<int,Mobile> mobileDetails=new SortedDictionary<int, Mobile>();

// // //   public static void Main()
// // //   {
// // //     MobileUtility utility=new MobileUtility();



// // //     while (true)
// // //     {
// // //        Console.WriteLine(@"1. Add Mobile Details
// // // 2. Group Mobiles By Brand
// // // 3. Exit
// // // Enter your choice
// // // ");
// // //       int choice=int.Parse(Console.ReadLine());

// // //       if (choice == 1)
// // //       {
// // //         Console.WriteLine("Enter the model");
// // //         string model=Console.ReadLine();
// // //         Console.WriteLine("Enter the  brand");
// // //         string brand=Console.ReadLine();

// // //         Console.WriteLine("Enter the price");
// // //         int price=int.Parse(Console.ReadLine());
// // //         utility.AddMobileDetails(model,brand,price);
// // //         Console.WriteLine("Mobile Added sucessfully");
// // //       }else if (choice == 2)
// // //       {
// // //         var res=utility.GroupMobileByBrand();
// // //         foreach (var item in res)
// // //         {
// // //           Console.WriteLine($"{item.Key}");

// // //           foreach (var item1 in item.Value)
// // //           {
// // //             Console.WriteLine($"{item1.Model}");

// // //           }

// // //         }
// // //       }
// // //       else
// // //       {
// // //         {
// // //           break;
// // //         }
// // //       }
// // //     }

// // //   }
// // // }

// // using System.Collections.Concurrent;
// // using System.Security.Claims;

// // class Book
// // {
// //   public int Id { get; set; }

// //   public string Name { get; set; }

// //   public string Author { get; set; }


// //   public Stack<Book> AddBookDetails (int id,string name,string author)
// //   {
// //     Book book=new Book();
// //     book.Id=id;
// //     book.Name=name;
// //     book.Author=author;
// //     Program.BookStack.Push(book);

// //     return Program.BookStack;
// //   }

// //   public string GetBookDetails()
// //   {
// //     var res=Program.BookStack.Peek();
// //     return $"Id {res.Id} Name {res.Name} Auhtor {res.Author}";
// //   }

// //   public Stack<Book> RemoveBookDetails()
// //   {
// //     Program.BookStack.Pop();

// //     return Program.BookStack;
// //   }
// // }

// // class Program
// // {
// //   public static Stack<Book> BookStack=new Stack<Book>();

// //   public static void Main()
// //   {
// //     Book book=new Book();

// //     while(true){

// //     Console.WriteLine(@"Choose the option 
// // 1. Add the collected book details 
// // 2. Display the most recently collected book 
// // 3. Remove the most recently collected book 
// // 4. Exit 
// // ");
// // int choice=int.Parse(Console.ReadLine());

// //       if (choice == 1)
// //       {
// //         Console.WriteLine("ENter the book id");
// //         int id=int.Parse(Console.ReadLine());
// //         Console.WriteLine("ENter the book name");
// //         string name=Console.ReadLine();

// //         Console.WriteLine("Enter thr book author");
// //         string author=Console.ReadLine();
// //       var res=  book.AddBookDetails(id,name,author);

// //       foreach (var item in res)
// //       {
// //         Console.WriteLine($"{item.Id}--{item.Name}--{item.Author}");

// //       }
// //       }else if (choice == 2)
// //       {
// //         Console.WriteLine(book.GetBookDetails());
// //       }else if (choice == 3)
// //       {
// //         var res=book.RemoveBookDetails();

// //         foreach (var item in res)
// //         {
// //           Console.WriteLine($"{item.Id}--{item.Name}--{item.Author}");

// //         }

// //       }
// //     }
// //   }
// // }
// class Employee
// {
//   public int empId;
//   public string empName;

//   public string band;

// }

// class Program
// {
// public static List<Employee> empList = new List<Employee>
//     {
//         new Employee { empId = 101, empName = "Sam", band = "B2" },
//         new Employee { empId = 102, empName = "John", band = "B3" },
//         new Employee { empId = 103, empName = "Peter", band = "B1" },
//         new Employee { empId = 104, empName = "David", band = "B1" }
//     };

//   public static IEnumerable<Employee> nameList=empList.Where(e=>e.band=="B1");

//   public static void Main()
//   {

//     foreach (var emp in nameList)
//     {
//       Console.WriteLine($"Employee Id : {emp.empId}");
//             Console.WriteLine($"Name : {emp.empName}");
//             Console.WriteLine($"Band : {emp.band}");
//             Console.WriteLine();

//     }

//   }
// }

class Shipment
{
  public string ShipmentCode { get; set; }

  public string TransportMode { get; set; }

  public double Weight { get; set; }

  public int StorageDays { get; set; }
}

class ShipmentDetails:Shipment
{
  public bool ValidateShipmentCode()
  {
    if (ShipmentCode.Length == 7)
    {
      if(ShipmentCode[0]=='G' && ShipmentCode[1]=='C' && ShipmentCode[2]=='#' && Char.IsDigit(ShipmentCode[3])&& Char.IsDigit(ShipmentCode[5])&& Char.IsDigit(ShipmentCode[5])&& Char.IsDigit(ShipmentCode[6]))
      {
        return true;
      }
    }

    return false;
  }

  public double CalaculateCost()
  {
    double transport=0;

    if (TransportMode == "Sea")
    {
      transport=15;

    }else if (TransportMode == "Air")
    {
      transport=50;
    }else if (TransportMode == "Land")
    {
      transport=20;
    }

    double cost=Weight*transport+Math.Sqrt(StorageDays);
   

    return Math.Round(cost,2);
    
  }
}

class Program
{
  public static void Main()
  {
    ShipmentDetails shipment=new ShipmentDetails();
    Console.WriteLine("Enter the shipment code");
    string code=Console.ReadLine();
    shipment.ShipmentCode=code;

    if (shipment.ValidateShipmentCode())
    {
      Console.WriteLine("ENter transport mode");
      shipment.TransportMode=Console.ReadLine();

      Console.WriteLine("ENter the weight");
      shipment.Weight=double.Parse(Console.ReadLine());

      Console.WriteLine("ENter the storage days");

      shipment.StorageDays=int.Parse(Console.ReadLine());

      double cost=shipment.CalaculateCost();

    Console.WriteLine( cost.ToString("F2"));
    }
    else
    {
      Console.WriteLine("Invalid Shipment code");
    }
  }
}