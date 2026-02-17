using System;

class Account
{
  public string AccountNumber { get; set; }
  public decimal Balance { get; set; }

public Account( string accountNumber,decimal balance )
  {
    AccountNumber=accountNumber;
    Balance=balance;
  }


  public decimal Deposit(decimal amount){

  try
    {
      if (amount < 0)
      {
        throw new ArgumentException("Deposit amount  must be positive");
      }
    
    }
      
    catch (ArgumentException e)
    {
      Console.WriteLine(e.Message);
      
      
    }
    Balance+=amount;
      return Balance;

  }
  public decimal Withdraw(decimal amount)
  {
    try
    {
      if( amount < 0)
      {
        throw new ArgumentException("Withdrawal amount must be positive");
      }

      if (amount > Balance)
      {
        throw new InvalidOperationException("Insufficient funds");
      }

     
    }
    catch (ArgumentException e)
    {
      Console.WriteLine(e.Message);
      
      
    }
    catch(InvalidOperationException e)
    {
      Console.WriteLine(e.Message);
    }
    return  Balance-=amount;;
  }
}