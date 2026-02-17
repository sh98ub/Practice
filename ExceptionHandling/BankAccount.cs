using System;
class BankAccount
{
  
  double balance;
  public BankAccount(double balance)
  {
    this.balance=balance;
  }
  
  

  public void Withdraw( double amount)
  {

    if(amount<=0 )
    {
      throw new InvalidAmountException("amount is not valid");
    }
    if(amount > balance)
    {
      throw new LowBalanceException("Insufficient balance");
    }
    balance-=amount;
    Console.WriteLine("Current balance is "+balance);
    
  }

}