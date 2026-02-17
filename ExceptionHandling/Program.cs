using System;
class Program
{
  public static void Main(string[] args)
  {

    BankAccount bank=new BankAccount(1000);

    AuthService ser=new AuthService();
    try
    {
      Console.WriteLine("Enter the user name");
      string name=Console.ReadLine();
      Console.WriteLine("Enter the password");
      string pass=Console.ReadLine();
      ser.Login(name,pass);

      Console.WriteLine("Enter the amount to withdraw");
      double val=double.Parse(Console.ReadLine());
      bank.Withdraw(val);
      
    }
      catch (LoginFailedException ex)
        {
            Console.WriteLine("Transaction failed: " + ex.Message);
        }
        catch (InvalidAmountException ex)
        {
            Console.WriteLine("Transaction failed: " + ex.Message);
        }
        catch (LowBalanceException ex)
        {
            Console.WriteLine("Transaction failed: " + ex.Message);
        }
        catch (FormatException ex)
        {
            Console.WriteLine("Transaction failed: Invalid amount format");
            Console.WriteLine("Reason: " + ex.Message);
        }
   
   
 
  }
}
