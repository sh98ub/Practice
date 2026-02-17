using System;

class Bank
{
  private double balance;

  public void deposit(double amount)
  {
    if (amount > 0)
    {
      balance+=amount;
    }
    
  }

  public double Withdraw(int amount)
  {
    if (balance > amount)
    {
      return balance-amount;
    }

    return 0;
  }
}