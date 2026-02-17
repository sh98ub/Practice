using System;

class InvalidAmountException : Exception
{
  public InvalidAmountException(string msg) : base(msg)
  {
    
  }
}