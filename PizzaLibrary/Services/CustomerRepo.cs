using PizzaLibrary.Data;
using PizzaLibrary.Exceptions;
using PizzaLibrary.Interfaces;
using PizzaLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibrary.Services
{
    public class CustomerRepo : ICustomerRepository
    {

        private Dictionary<string, Customer> _customers;

        private int _allClubMembers = 0;

        public int Count { get { return _customers.Count; } }


        public CustomerRepo()
        {
            //_customers = new Dictionary<string, Customer>();
            _customers = MockData.CustomerData;
        }

        public List<Customer> GetAll()
        {
            return _customers.Values.ToList();
        }

        //public void AddCustomer(Customer customer)
        //{
        //    if (_customers.ContainsKey(customer.Mobile) != true)
        //    {
        //        _customers.Add(customer.Mobile, customer);
        //    }
        //}

        public void AddCustomer(Customer customer)
        {
            foreach (Customer c in _customers.Values)
            {
                if (c.Mobile == customer.Mobile)
                {
                    throw new CustomerMobileNumberExist($"The mobilenumber {customer.Mobile} already exists");
                }
            }
            _customers.Add(customer.Mobile, customer);
        }

public Customer? GetCustomerByMobile(string mobile)
        {
            if (_customers.ContainsKey(mobile))
            {
                return _customers[mobile];
            }
            return null;
        }

        public void RemoveCustomer(string mobile)
        {
            _customers.Remove(mobile);
        }

        public void PrintAllCustomers()
        {
            foreach (Customer customer in _customers.Values)
            {
                Console.WriteLine(customer.ToString());
            }
        }
        public void AddToClub(string mobile)
        {
            foreach (Customer customer in _customers.Values)
            {
                if (customer.Mobile == mobile)
                {
                    customer.ClubMember = true;
                    Console.WriteLine($"Congrats! {customer.Name} is now a clubmember");
                    _allClubMembers = _allClubMembers + 1;
                }
            }
            Console.WriteLine($"All Clubmembers {_allClubMembers}");
        }

        public int GetAllCustomersRos()
        {
            string searchDescription = "Roskilde";
            int numberOfCustomersInRos = 0;
            foreach (Customer c in _customers.Values)
            {
                if (c.Address.Contains("Roskilde"))
                {
                    numberOfCustomersInRos++;
                }
            }
            Console.WriteLine($"Number of customers in Roskilde is {numberOfCustomersInRos}");
            return numberOfCustomersInRos;

            //Alternativ virker ikke helt
            //List<Customer> roskildeC = new List<Customer>();
            //foreach (Customer c in _customers.Values)
            //    {
            //    if (c.Address.Contains("Roskilde"))
            //    {
            //        roskildeC.Add(c);
            //    }
            //}
            //return roskildeC;
        }        
    }
}
