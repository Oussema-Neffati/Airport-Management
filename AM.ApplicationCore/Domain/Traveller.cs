using System;
using System.Collections.Generic;
using System.Text;

namespace AM.ApplicationCore.Domain
{
    public class Traveller : Passenger
    {
        public string HealthInformation { get; set; }
        public string Nationality { get; set; }

        public override string ToString()
        {
            return base.ToString() + " Health Information: " + this.HealthInformation;
        }

        public override string Passengertype
        {
            get { return "I am a traveller"; }
        }
    }
}
