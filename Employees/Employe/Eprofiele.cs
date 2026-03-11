using System;
using System.Collections.Generic;
using System.Text;

namespace Employees.Employe
{
    public class Eprofiele
    {

        public string Name { get; set; }
        public double Salary { get; set; }
        public virtual double CalculateSalary(double Salary) { return Salary; }
    }
}
