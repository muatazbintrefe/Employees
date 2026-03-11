using System;
using System.Collections.Generic;
using System.Text;

namespace Employees.Employe
{
    internal class parttime : Eprofiele
    {
        public double HoursWorked;
        public double HourRate;
        public override double CalculateSalary(double Salary) { return Salary = HoursWorked * HourRate; }
        public string printFormatSalary()
        {
            return $"Name of the Employe {Name} , the salry for the month is {CalculateSalary(Salary)} , he is part time";
        }

    }
}
    
