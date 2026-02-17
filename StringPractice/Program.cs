// using System;

// class Program
// {
//     public static void Main()
//     {
//         string str = "Hello";
//         string res = "";

//         for (int i = str.Length - 1; i >= 0; i--)
//             res += str[i];

//         Console.WriteLine(res);

//         char[] arr = res.ToCharArray();

//         for (int i = 0; i < arr.Length; i++)
//         {
//             switch (arr[i])
//             {
//                 case 'a': arr[i] = 'e'; break;
//                 case 'e': arr[i] = 'i'; break;
//                 case 'i': arr[i] = 'o'; break;
//                 case 'o': arr[i] = 'u'; break;
//                 case 'u': arr[i] = 'a'; break;

//                 case 'A': arr[i] = 'E'; break;
//                 case 'E': arr[i] = 'I'; break;
//                 case 'I': arr[i] = 'O'; break;
//                 case 'O': arr[i] = 'U'; break;
//                 case 'U': arr[i] = 'A'; break;
//             }
//         }

//         res = new string(arr);

//         HashSet<char> set=new HashSet<char>();
//         string res1="";

//         for(int i = 0; i < res.Length; i++)
//     {
//       if (!set.Contains(res[i]))
//       {
//         res1+=res[i];
//       }
//       set.Add(res[i]);

//     }
//     Console.WriteLine(res1);

//     char[] arr1=res1.ToCharArray();
//     char[] arr2=new char[arr1.Length];
//     int n=arr1.Length;
//     int k=2;

//     for(int i = 0; i < arr1.Length; i++)
//     {
//       arr2[i]=arr1[(i+k)%n];
//     }

//     res=new string(arr2);
//     Console.WriteLine(res);




//     }
// }

class Program
{
    public static void Main()
    {
        string str="ABc";

        for(int i = 0; i < str.Length; i++)
        {
            for(int j = 1; j <= str.Length - i; j++)
            {
                Console.WriteLine(str.Substring(i,j));
            }
        }
    }
}
