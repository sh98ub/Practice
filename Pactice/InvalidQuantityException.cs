using System;
class InvalidQuantityException : SystemException
{
  public InvalidQuantityException(): base("Invalid price entered. Price cannot be zero or negative.")
  {
    
  }
    public InvalidQuantityException(string msg):base(msg)
  {
    
  }
}