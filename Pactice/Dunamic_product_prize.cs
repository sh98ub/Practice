using System;

class Dunamic_product_prize
{
  public int[] arr;

  public int avg=0;
public void Product()
  {
    Console.WriteLine("Enter thr no of Products ");
    int n=int.Parse(Console.ReadLine());

     arr=new int[n];
    Console.WriteLine("Enter the prize of Products: ");

    for(int i = 0; i < n; i++)
    {
      arr[i]=int.Parse(Console.ReadLine());
    }

    


  }

  public void Calcuate()
  {
    int sum=0;
    foreach(int i in arr)
    {
      sum+=i;
    }
    avg=sum/arr.Length;
    Console.WriteLine("Average price is "+(avg));
  }


  public void Resize()
  {
    Array.Resize(ref arr, 5);



  }

  public void Sort()
  {
    Array.Sort(arr);

  }

  public void DispalyFinal()
  {

    for(int i=0;i<arr.Length;i++){
    Console.WriteLine("Value at index "+i+" is "+arr[i]);
    }
  }

  
}