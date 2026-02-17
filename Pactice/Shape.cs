using System;
abstract class  Shape
{
  public abstract double Area();

  
}
class Rectangle : Shape
{
  public override double Area()
  {
    return 10*5;
  }
  
}
class Circle : Shape
{
  public override double Area()
  {
 return 2*3.14*4*4;
  }
}