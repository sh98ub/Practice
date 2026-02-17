using System;

class InvalidPriceException : SystemException
{
  public InvalidPriceException():base("Error: Price must be greater than zero.")
  {
    
  }

  public InvalidPriceException(string str) : base(str){
    
  }

}