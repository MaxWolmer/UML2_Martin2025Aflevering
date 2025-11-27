using PizzaLibrary.Interfaces;
using PizzaLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibrary.Services
{
    public class CountryRepo : ICountryRepository
    {
        private Dictionary<string, Country> _country;

        public CountryRepo()
        {
            _country = new Dictionary<string, Country>();
        }

        public void PrintAllCountry()
        {

            foreach (Country country in _country.Values)
            {
                Console.WriteLine(country.ToString());
            }
        }

        //public void PrintAllCountryFor()
        //{
        //    for (int i = 0; i < _country.Count; i++)
        //    {
        //        _country.Values.get
        //    }
        //}



    }
}
