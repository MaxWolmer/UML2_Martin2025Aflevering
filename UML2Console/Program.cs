using PizzaLibrary.Exceptions;
using PizzaLibrary.Models;
using PizzaLibrary.Services;

CustomerRepo cRepo = new CustomerRepo();

List<Customer> allCustomers = cRepo.GetAll();
foreach (Customer c in allCustomers)
{
    Console.WriteLine(c.ToString());
}

Customer c1 = new Customer("Kani", "60682902", "Legway29");
cRepo.AddCustomer(c1);


//Console.WriteLine(c1);


//Console.WriteLine("Number of customers in the carthotec " + cRepo.Count);



//Console.WriteLine();
//Console.WriteLine("GetCustomerByMobile\n" + cRepo.GetCustomerByMobile("60682902"));

//Console.WriteLine(cRepo.Count);
//Console.WriteLine("Removing customer");
//cRepo.RemoveCustomer("12121212");
//Console.WriteLine("Customers left");
//Console.WriteLine(cRepo.Count);

//Console.WriteLine("PrintAllCustomers test");
//cRepo.PrintAllCustomers();


cRepo.AddToClub("12121212");
cRepo.AddToClub("13131313");



//opgave 11 del 2
int antal = cRepo.GetAllCustomersRos();
Console.WriteLine($"We have {antal} customers from Roskilde\n");



Console.WriteLine("Print out all Menutypes");
MenuItemRepo mRepo = new MenuItemRepo();

foreach (MenuItem brian in mRepo.FindAllMenuTypes(MenuType.PIZZESPECIALI))
{
    Console.WriteLine(brian);
}


Console.WriteLine($"{mRepo.FindMostExpensiveMenuItem(MenuType.BRUCHETTA_CROSTINO)}");

Console.WriteLine(mRepo.FindMostExpensivePizza());


Console.WriteLine("Print out menucard");
Console.WriteLine();
mRepo.PrintMenuCard();


//mRepo.FindAllMenuTypes(MenuType.Pizza)


//Console.WriteLine("GetAll test");
//List<MenuItem> allMenuItems = mRepo.GetAll();
//foreach (MenuItem m in allMenuItems)
//    Console.WriteLine(m.ToString());


//Console.WriteLine($"number of menu items in total " + mRepo.Count);
//MenuItem mi1 = new MenuItem("Kompan", 200, "Bacon and kebab", MenuType.PIZZECLASSSICHE);
//mRepo.AddMenuItem(mi1);
//Console.WriteLine( $"number of menu items in total " + mRepo.Count);

//Console.WriteLine();
//Console.WriteLine("PrintAllMenuItems test");
//mRepo.PrintAllMenuItems();

//Console.WriteLine();
//Console.WriteLine();
//Console.WriteLine("We delete menu item");
//Console.WriteLine();
//mRepo.RemoveMenuItem(5);
//Console.WriteLine("Item deleted");
//mRepo.PrintAllMenuItems();

Country denmark = new Country("denmark", "den");




Beverage beer = new Beverage("Beer", 34, "Tuborg Classic", MenuType.BEER, true);
Console.WriteLine(beer);



//CompanyInfo test

CompanyInfo ci1 = CompanyInfo.Instance;
ci1.Name = "Big Mamma\n";


//CompanyInfo ci2 = new CompanyInfo();

CompanyInfo ci2 = CompanyInfo.Instance;
Console.WriteLine(ci2.Name);


Console.WriteLine("Exception test");
try
{
    VIPCustomer vipC = new VIPCustomer("Max", "10203040", "Solvej", 25);
    vipC.Discount = 26;
}
catch (InvalidDiscountException ide)
{
    Console.WriteLine(ide.Message);
}
catch (Exception exp)
{
    Console.WriteLine(exp.Message);
}


Console.WriteLine("CustomerMobileAlreadyExistsException test");
try
{
    CustomerRepo repo = new CustomerRepo();

    Customer c = new Customer("Martin", "60682902", "Kilevej 25");
    repo.AddCustomer(c1);

    Customer c2 = new Customer("Carsten", "60682902", "Kilevej 25");
    repo.AddCustomer(c2);
}
catch (CustomerMobileNumberExist cme)
{
    Console.WriteLine(cme.Message);
}
catch (Exception exp)
{
    Console.WriteLine(exp.Message);
}