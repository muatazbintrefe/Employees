using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Employees.Employe
{
    public class Intern : Eprofiele
    {
        public double Stipend;
        public override double CalculateSalary(double Stipend) { return  Stipend; }
        public string printFormatSalary()
        {
            return $"Name of the Employe {Name} , the salry for the month is {CalculateSalary(Stipend)} , he is Intern";
        }
    }
}
