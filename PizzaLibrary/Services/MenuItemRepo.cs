using PizzaLibrary.Data;
using PizzaLibrary.Interfaces;
using PizzaLibrary.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibrary.Services
{
    public class MenuItemRepo : IMenuItemRepository
    {

        private List<MenuItem> _menuItemList;


        public int Count
        {
            get { return _menuItemList.Count; }
        }



        public MenuItemRepo()
        {
            _menuItemList = MockData.MenuItemData;
        }



        public void AddMenuItem(MenuItem menuItem)
        {
            if (menuItem != null)
            {
                _menuItemList.Add(menuItem);
            }
        }

        public List<MenuItem> GetAll()
        {
            List<MenuItem> returnList = new List<MenuItem>();
            foreach (MenuItem m in _menuItemList)
            {
                returnList.Add(m);
            }
            return returnList;
        }

        public MenuItem? GetMenuItemByNo(int no)
        {
            foreach (MenuItem m in _menuItemList)
            {
                if (m.No == no)
                {
                    Console.WriteLine(m.ToString());
                }
            }
            return null;
        }

        public void PrintAllMenuItems()
        {
            foreach (MenuItem m in _menuItemList)
            {
                Console.WriteLine(m.ToString());
            }
        }

        public void RemoveMenuItem(int no)
        {
            //Fjerner alle med duplikeret no
            //List<MenuItem> menuItemToRemove = new List<MenuItem>();
            //foreach (MenuItem menuItem in _menuItemList)
            //{
            //    if (menuItem.No == no)
            //    {
            //        _menuItemList.Remove(menuItem);
            //        break;
            //    }
            //}

            //rigtig version
            //for (int i = 0; i < _menuItemList.Count; i++)
            //{
            //    if (_menuItemList[i].No == no)
            //    {
            //        _menuItemList.RemoveAt(i);
            //    }
            //}

            //Alternativt
            MenuItem mToBeRemoved = GetMenuItemByNo(no);
            if (mToBeRemoved != null)
            {
                _menuItemList.Remove(mToBeRemoved);
            }
        }

        public List<MenuItem> FindAllMenuTypes(MenuType menuType)
        {
            List<MenuItem> itemsOfType = new List<MenuItem>();

            foreach (MenuItem menuItem in _menuItemList)
            {
                if (menuItem.TheMenuType == menuType)
                {
                    itemsOfType.Add(menuItem);
                }
            }
            return itemsOfType;
        }

        public MenuItem? FindMostExpensiveMenuItem(MenuType mt)
        {
            List<MenuItem> list = FindAllMenuTypes(mt);
            if (list != null && list.Count > 0)
            {
                MenuItem mostExpensive = list[0];
                foreach (MenuItem mi in list)
                {
                    if (mi.Price > mostExpensive.Price)
                    {
                        mostExpensive = mi;
                    }
                }
                return mostExpensive;
            }
            return null;
        }


        public MenuItem? FindMostExpensivePizza()
        {
            MenuItem? mostExpensive = null;
            double highestPrice = 0;

            foreach (MenuItem mi in _menuItemList)
            {
                if (mi.TheMenuType.ToString().StartsWith("PIZZE"))
                {
                    if (mi.Price > highestPrice)
                    {
                        highestPrice = mi.Price;
                        mostExpensive = mi;
                    }

                }
            }
            return mostExpensive;

            //Alternativ
            //MenuItem menuItem = null;
            //foreach (MenuItem m in _menuItemList) 
            //{ 
            //if (m.TheMenuType == MenuType.PIZZECLASSSICHE || m.TheMenuType == MenuItem)
            //    {
            //        if (menuItem == null || m.Price > menuItem.Price)
            //        {
            //            menuItem = m;
            //        }
            //    }
            //}
            //return menuItem;

        }


        public Dictionary<MenuType, List<MenuItem>> PrintMenuCard()
        {
            var menuCard = new Dictionary<MenuType, List<MenuItem>>();
            foreach (var item in _menuItemList)
            {
                if (!menuCard.ContainsKey(item.TheMenuType))
                {
                    menuCard[item.TheMenuType] = new List<MenuItem>();
                }
                menuCard[item.TheMenuType].Add(item);
            }
            foreach (var group in menuCard)
            {
                Console.WriteLine($"---{group.Key}---");
                foreach (var menuItem in group.Value)
                {
                    Console.WriteLine($"Navn {menuItem.Name}\nIngredients: {menuItem.Description}\nPris: {menuItem.Price} kr.-\n");
                }
                Console.WriteLine();
            }
            return menuCard;

            ////alternativ
            //foreach (MenuType mtype in Enum.GetValues(typeof(MenuType)))
            //{
            //    Console.WriteLine($"--- {mtype} ---");
            //}
        }
    }
}