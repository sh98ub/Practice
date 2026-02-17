using System;

class LowBalanceException : Exception
{
  public LowBalanceException(string msg) : base(msg)
  {
    
  }
}