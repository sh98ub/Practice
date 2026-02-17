// // 

// using System;
//  namespace LogProcessing
// {
//   class Program
//   {
//     public static void Main()
//     {
//       LogParser logParser=new LogParser();
// Console.WriteLine(
//       logParser.IsValidLine("[INF]"));
//     }
//   }
// }

using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string text = "My age is 234";

       Console.WriteLine(Regex.IsMatch(text, "^[A-Za-Z].*\\d$"));

       
    }
}
