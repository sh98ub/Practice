using System;
class Shipment
{
  public string ShipmentCode { get; set; }

  public string TransportMode { get; set; }

  public double Weight { get; set; }

  public int StorageDays { get; set; }

  // public virtual bool ValidateShipmentCode();

  // public virtual double CalaculateTotal();
 

}
class ShipmentDetails : Shipment
{
  public  bool ValidateShipmentCode()
  {
    if (ShipmentCode.Length !=7 )
    {
      return false;
    }
    
     if(!ShipmentCode.StartsWith("GC#"))
     return false;

     string num=ShipmentCode.Substring(3);

     return int.TryParse(num, out _);
      
        
      
    
  }

  public  double CalaculateTotal()
  {
    double total=0;
    total=Weight+StorageDays+StorageDays;

    return total;
  }
}