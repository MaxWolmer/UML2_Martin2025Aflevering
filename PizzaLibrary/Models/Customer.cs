using PizzaLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibrary.Models
{
    public class Customer : ICustomerRepo
    {
        private int _id;
        private static int _counter = 1;
        private string _mobile;

        public int Id { get { return _id; } }
        public string Address { get; set; }
        public bool ClubMember { get; set; }
        public string Mobile { get; set; }
        public string Name { get; set; }
        public static int Counter { get; }

        public Customer(string name, string mobile, string address)
        {
            Name = name;
            Mobile = mobile;
            Address = address;
            _id = _counter++;
        }

        public virtual string ToString()
        {

            return $"Name {Name}\nMobile {Mobile}\nAddress {Address}\nId {Id}\n";
        }

    }

}
