using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibrary.Models
{
    public class Country
    {
        private string _countryName;
        private string _countryCode;

        public string CountryName { get { return _countryName; } set { _countryName = value; } }
        public string CountryCode { get { return _countryCode; } set { _countryCode = value; } }

        public Country(string countryName, string countryCode)
        {
            _countryName = countryName;
            _countryCode = countryCode;
        }


    }
    
}
