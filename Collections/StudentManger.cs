using System;
class StudentManager
{
  public Dictionary<int,Student> Students{ get; set; } = new Dictionary<int, Student>();

  public void AddStudent(Student student)
  {
    Students[student.Id]=student;
  }

  public void DisplayStudent()
  {
    foreach (var kv in Students)
        {
            Student item = kv.Value;
            Console.WriteLine(item.Id + " " + item.Name + " " + item.Grade);
        }
  }
}