using System;
using System.Security.Cryptography.X509Certificates;
class Membership
{
  public string Tier { get; set; }

  public int DurationInMonths { get; set; }

  public double BasePricePerMonth { get; set; }

  public Membership(string tier, int durationInMonths, double basePricePerMonth)
  {
    Tier=tier;
    DurationInMonths=durationInMonths;
    BasePricePerMonth=basePricePerMonth;
  }

  public bool ValidateEnrollment()
  {
    if(Tier!="Basic" && Tier !="Premium" && Tier != "Elite")
    {
      throw new InvalidTierException("Error: Tier not recognized. ");
   
    }

    if (DurationInMonths <= 0)
    {
      throw new Exception("Zero Duration	Basic	0	Error: Duration must be at least one month.");
    }

    return true;
  }

  public double CalaculateBill()
  {
    double total=DurationInMonths/BasePricePerMonth;

    double discount=0;

    if (Tier == "Basic")
    {
      discount=2/100;
    }else if (Tier == "Premium")
    {
      discount=7/100;
    }else if (Tier == "Elite")
    {
      discount=12/100;
    }
    return total-discount;
    
  }



}