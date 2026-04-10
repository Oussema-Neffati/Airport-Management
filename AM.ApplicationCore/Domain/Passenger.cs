using System;
using System.Collections.Generic;
using System.Text;

namespace AM.ApplicationCore.Domain
{
    public class Passenger
    {
        public DateTime BirthDate { get; set; }
        public string EmailAddress { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PassportNumber { get; set; }
        public string TelNumber { get; set; }
        public ICollection<Flight> Flights { get; set; }

        public override string ToString()
        {
            return "First Name: " + this.FirstName + " Last Name: " + this.LastName + " Email: " + this.EmailAddress;

        }
        /*public bool checkProfile(string firstname, string lastname)
        {
            return this.FirstName == firstname && this.LastName == lastname;
        }

        public bool CheckProfile(string firstname, string lastname, string email)
        {
            return this.FirstName == firstname && this.LastName == lastname && this.EmailAddress == email;
        }*/

        public bool checkProfile(string firstname, string lastname, string email = null)
        {
            if (email == null)
            {
                return this.FirstName == firstname && this.LastName == lastname;
            }
            else
            {
                return this.FirstName == firstname && this.LastName == lastname && this.EmailAddress == email;
            }
        }
        public virtual string Passengertype
        {
            get { return "I am a passenger"; }
        }
    }
}
