using Employees.Employe;
using System;
fulltime ahmad = new fulltime();
ahmad.Name = "Ahmad";
ahmad.Salary = 5000;
ahmad.Bonus = 1000;
Console.WriteLine(ahmad.printFormatSalary());
//________________________________________________________________
parttime sumy = new parttime();
sumy.Name = "Sumy";
sumy.HoursWorked = 22;
sumy.HourRate = 15;
Console.WriteLine(sumy.printFormatSalary());
//________________________________________________________________
Intern ramy = new Intern();
ramy.Name = "ramy";
ramy.Stipend= 800;
Console.WriteLine(ramy.printFormatSalary());