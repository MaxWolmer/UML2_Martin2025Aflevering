using PizzaLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibrary.Data
{
    public static class MockData
    {
        #region Instance fields
        private static Dictionary<string, Customer> _customerData =
            new Dictionary<string, Customer>()
            {
            { "12121212", new Customer("Mikkel", "12121212", "Street 123, Roskilde") },
            { "13131313", new Customer("Charlotte", "13131313", "Avenue 321, Roskilde") },
            { "14141414", new Customer("Carina", "14141414", "High Street 234, Roskilde") },
            { "15151515", new Customer("Muhammed", "15151515", "North Street 345, Køge") }
            };

        private static List<MenuItem> _menuItemData =
            new List<MenuItem>()
            {
            new MenuItem("Margherita", 85, "Tomat, ost", MenuType.PIZZECLASSSICHE),
            new MenuItem("Vesuvio", 95, "Tomat, ost & skinke", MenuType.PIZZECLASSSICHE),
            new MenuItem("Capricciosa", 104, "Tomat, ost, skinke & champignon", MenuType.PIZZECLASSSICHE),
            new MenuItem("Calzone", 102, "Indbagt pizza med tomat, ost, skinke & champignon", MenuType.PIZZECLASSSICHE),
            new MenuItem("Quattro Stagioni", 98, "Tomat, ost, skinke, champignon, rejer & paprika", MenuType.PIZZECLASSSICHE),
            new MenuItem("Marinara", 82, "Tomat, ost, rejer, muslinger & hvidløg", MenuType.PIZZECLASSSICHE),
            new MenuItem("Vegetariana", 99, "Tomat, ost & grønsager", MenuType.PIZZECLASSSICHE),
            new MenuItem("Italiana", 97, "Tomat, ost, løg & kødsauce", MenuType.PIZZECLASSSICHE),

            new MenuItem("Pariser", 85, "Tomat, ost", MenuType.SANDWICHES),
            new MenuItem("Vesuvio", 95, "Tomat, ost & skinke", MenuType.BRUCHETTA_CROSTINO),
            new MenuItem("Capricciosa", 113, "Tomat, ost, skinke & champignon", MenuType.BRUCHETTA_CROSTINO),
            new MenuItem("Calzone", 54, "Indbagt pizza med tomat, ost, skinke & champignon", MenuType.SALATER),
            new MenuItem("Quattro Stagioni", 98, "Tomat, ost, skinke, champignon, rejer & paprika", MenuType.PIZZESPECIALI),
            new MenuItem("Marinara", 97, "Tomat, ost, rejer, muslinger & hvidløg", MenuType.PIZZESPECIALI),
            new MenuItem("Vegetariana", 98, "Tomat, ost & grønsager", MenuType.PASTAALFORNO),
            new MenuItem("Italiana", 97, "Tomat, ost, løg & kødsauce", MenuType.TILBEHØR)
            };

        private static List<Country> _countryData =
            new List<Country>()
            {
                new Country("Sweden", "swe"),
                new Country("Germany", "ger"),
                new Country("England", "eng"),
                new Country("Netherlands", "net")
            };
        #endregion

        #region Properties
        public static Dictionary<string, Customer> CustomerData
        {
            get { return _customerData; }
        }


        public static List<MenuItem> MenuItemData
        {
            get { return _menuItemData; }
        }
        #endregion
    }
}