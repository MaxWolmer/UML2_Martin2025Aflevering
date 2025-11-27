//using PizzaLibrary.Interfaces;
//using PizzaLibrary.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleMenu.Controllers.Pizzas
//{
//    public class AddPizzaController
//    {
//        IPizzaRepository _pizzaRepository;
//        public Pizza pizza { get; set; }

//        public AddPizzaController(string name, string mobile, string address, bool clubMember, ICustomerRepository customerRepository)
//        {
//            Pizza = new Pizzas(name, mobile, address);
//            Pizza.ClubMember = clubMember;
//            _pizzaRepository = customerRepository;
//        }

//        public void AddPizza()
//        {
//            _pizzaRepository.AddPizza(Pizza);
//        }


//    }
//}