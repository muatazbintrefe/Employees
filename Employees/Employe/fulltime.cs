using System;
using System.Collections.Generic;
using System.Text;

namespace Employees.Employe
{
    public class fulltime : Eprofiele
    {
        public double Bonus ;
        public override double CalculateSalary(double Salary) { return Salary + Bonus; }
        public string printFormatSalary() {
            return $"Name of the Employe {Name} , the salry for the month is {CalculateSalary(Salary)} , he is full time";
        }

    }
}
