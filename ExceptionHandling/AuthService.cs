using System;
class AuthService
{
  
  public void Login(string username, string password)
  {
    if(username!="admin" || password != "1234")
    {
      throw new LoginFailedException("Transaction failed: Invalid login credentials");
    }

    Console.WriteLine("Login Suceessfull");
  }
}