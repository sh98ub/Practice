// using System;
// using System.Data.Common;
// using Microsoft.Win32.SafeHandles;
// class Program
// {
//   public static void Main()
//   {
//     List<Employee>  employees=new List<Employee>()
//     {
//       new Employee{Id=1,Name="Shubhaam",Department="HR",Salary=36000},
//       new Employee { Id=2,Name="Rahul",Department="IT",Salary=55000},
//        new Employee{ Id=4, Name="Priya", Department="Finance", Salary=60000 },
//       new Employee{ Id=2, Name="Neha", Department="IT", Salary=55000 },
//      new Employee{ Id=5, Name="Suresh", Department="HR", Salary=30000 }

//     };
//     // var Sal=employees.Where(e=>e.Salary>50000);

//    // var gro=employees.GroupBy(e=>e.Department);

//   //  var sortBy=employees.OrderBy(e=>e.Salary).ThenBy(e=>e.Name).Take(2);

//  // var group=employees.OrderByDescending(e=>e.Salary).GroupBy(e=>e.Department).Take(2);

//  var average=employees.Average(e=>e.Salary);

//  var sal=employees.Where(e=>e.Salary>average);
//  var vowels="aeiouAEIOU";

//  var emp=employees.Where(e=>e.Name.Count(c=>vowels.Contains(c))>2);

//  var item=employees.GroupBy(e=>e.Department).Select(g=>g.OrderByDescending(e=>e.Salary).First());






//       //Console.WriteLine($" id is {item.Id} name is {item.Name} depart {item.Department} salary is {item.Salary}");
//         // var sortBy=employees.OrderBy(e=>e.Salary);
// // if (item != null)
// // {
//      Console.WriteLine($"id is {item.Id} name is {item.Name} depart {item.Department} salary is {item.Salary}");
// // }


//     //  foreach (var item in sal)
//     //  {
//     //   Console.WriteLine($" id is {item.Id} name is {item.Name} depart {item.Department} salary is {item.Salary}");
//     //   //Console.WriteLine(item);

//     //  }

// //     foreach (var deptGroup in group)
// // {
// //     Console.WriteLine($"Department: {deptGroup.Key}");

// //     foreach (var emp in deptGroup)
// //     {
// //         Console.WriteLine($"  Id: {emp.Id}, Name: {emp.Name}, Salary: {emp.Salary}");
// //     }
// // }

//   }
// }

using System.ComponentModel.DataAnnotations;
using System.Runtime;
using System.Security.Cryptography.X509Certificates;

class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public List<string> Skills { get; set; }
    }
        class Project
    {
        public int ProjectId { get; set; }
        public int EmployeeId { get; set; }
        public string ProjectName { get; set; }
    }

class Program
{

public static List<Employee>  employees = new List<Employee>()
        {
            new Employee { Id = 101, Name = "Alice", Department = "IT", Salary = 75000, Skills = new List<string>{"C#", "SQL"} },
            new Employee { Id = 102, Name = "Bob", Department = "HR", Salary = 40000, Skills = new List<string>{"Communication", "Recruitment"} },
            new Employee { Id =103, Name = "Charlie", Department = "IT", Salary = 80000, Skills = new List<string>{"Java", "Azure"} },
            new Employee { Id =104, Name = "David", Department = "Finance", Salary = 75000, Skills = new List<string>{"Excel", "Accounting"} }
        };

 public static       List<Project> projects = new List<Project>()
        {
            new Project { ProjectId = 101, EmployeeId = 1, ProjectName = "Billing System" },
            new Project { ProjectId = 102, EmployeeId = 1, ProjectName = "Inventory App" },
            new Project { ProjectId = 103, EmployeeId = 3, ProjectName = "Cloud Migration" }
        };
    



  public List<Employee> Morethan()
  {
    var res=Program.employees.Where(x=>x.Salary>60000).ToList();

    return res;
  }

  public List<string> NameOnly()
  {
    var res=Program.employees.Select(x=>x.Name).ToList();

    return res;
  }
    static void Main()
    {


     // Program p=new Program();

    //  var res=p.Morethan();

      // foreach (var item in res)
      // {
      //   Console.WriteLine($"{item.Id}--{item.Name}--{item.Salary}");
        
      // }

    //  var res1=p.NameOnly();
      // foreach (var item in res1)
      // {
      //   Console.WriteLine(item);
        
      // }
    //   var res=Program.employees.GroupBy(x=>x.Department).Select(g=>new{ Department =g.Key , Count=g.Count()});

    //   foreach (var item in res)
    // Console.WriteLine($"{item.Department} -> {item.Count}");

    // var res=Program.employees.OrderByDescending(x=>x.Salary).First();

    // Console.WriteLine($"{res.Name}");

    // var res=Program.employees.OrderByDescending(x=>x.Salary).ThenBy(x=>x.Name);

    // foreach (var item in res)
    // {
    //   Console.WriteLine($"{item.Salary}--{item.Name}");
    // }
// var res=from e in Program.employees
// join p in Program.projects
//  on e.Id equals p.ProjectId
// select new {e.Name,p.ProjectName};

// foreach (var item in res)
// {
//   Console.WriteLine($"{item.Name}--{item.ProjectName}");

// var res=from e in Program.employees
// join p in Program.projects
// on e.Id equals p.ProjectId
//  select new {e.Name,p.ProjectName,p.ProjectId};


//  foreach (var item in res)
//  {
//   Console.WriteLine($"{item.Name}--{item.ProjectId}--{item.ProjectName}");
//  }


// }

// var res=(from e in Program.employees
// join p in Program.projects on
// e.Id equals p.ProjectId into ep
// from p in ep.DefaultIfEmpty()
// where p==null 
// select e.Name).ToList();

      

//       foreach (var item in res)
//       {
//         Console.WriteLine(item);
        
//       }


// var res=Program.employees.Where(x=>x.Salary>60000).ToList();

// var res=Program.employees.Select(x=>x.Name).ToList();

// var res=Program.employees.Any(x=>x.Department=="ECE");

//var res= from Program.employees

// foreach (var item in res)
// {
//   // Console.WriteLine($"{item.Id}--{item.Name}--{item.Salary}");

//   Console.WriteLine(item);
  
// }

// var res=Program.employees.GroupBy(x=>x.Department).Select(g=>new {Department=g.Key, Count=g.Count()});

// var res =Program.employees.OrderByDescending(x=>x.Salary).ThenBy(x=>x.Name).ToList();

var res =(from e in Program.employees 
join p in Program.projects on
e.Id equals p.ProjectId into ep
from p in ep.DefaultIfEmpty()
where p==null
 select(e.Name)).ToList();

//Console.WriteLine(${res.N})


foreach (var item in res)
Console.WriteLine($"{item}");


  
}



}

  


      





