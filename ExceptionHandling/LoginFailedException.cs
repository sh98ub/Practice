using System;
class LoginFailedException : Exception
{
  public LoginFailedException(string msg) : base(msg)
  {
    
  }
}