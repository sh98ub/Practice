using System;

class Employee
{


  public virtual double CalaculateSalary()
  {
 return 100;
  }
}
class Manager : Employee
{


  public override double CalaculateSalary()
  {
 return 60000;
  }
}
class Developer : Employee
{
  public override double CalaculateSalary()
  {
    return 40000;
  }
}