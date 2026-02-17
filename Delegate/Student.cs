using System;

class Student
{
  public delegate void  Getchang(int num);

  public event Getchang Getchanged;

  int newGrade;
  public void UpdateGrade(int grade)
  {
    newGrade=grade;
    Getchanged?.Invoke(newGrade);
  }



}