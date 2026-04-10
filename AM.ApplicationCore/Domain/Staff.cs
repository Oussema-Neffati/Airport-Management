using System;
using System.Collections.Generic;
using System.Text;

namespace AM.ApplicationCore.Domain
{
    public class Staff : Passenger
    {
        public DateTime EmploymentDate { get; set; }
        public string Function { get; set; }
        public double Salary { get; set; }

        public override string ToString()
        {
            return base.ToString() + " Employment Date: " + this.EmploymentDate + " Function: " + this.Function + " Salary: " + this.Salary;
        }
        public override string Passengertype
        {
            get { return "I am a staff"; }
        }
    }
}
