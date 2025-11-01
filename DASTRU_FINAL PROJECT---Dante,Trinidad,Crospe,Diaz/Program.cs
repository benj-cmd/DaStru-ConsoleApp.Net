using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DASTRU_FINAL_PROJECT___Dante_Trinidad_Crospe_Diaz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Title
            Console.Title = "POS System";

            //Variables, Arrays Declarations
            string[] welcome = { "\n\n\n\t\t\t\t██╗    ██╗███████╗██╗      ██████╗ ██████╗ ███╗   ███╗███████╗", "\t\t\t\t██║    ██║██╔════╝██║     ██╔════╝██╔═══██╗████╗ ████║██╔════╝", "\t\t\t\t██║ █╗ ██║█████╗  ██║     ██║     ██║   ██║██╔████╔██║█████╗ ", "\t\t\t\t██║███╗██║██╔══╝  ██║     ██║     ██║   ██║██║╚██╔╝██║██╔══╝  ", "\t\t\t\t╚███╔███╔╝███████╗███████╗╚██████╗╚██████╔╝██║ ╚═╝ ██║███████╗", "\t\t\t\t ╚══╝╚══╝ ╚══════╝╚══════╝ ╚═════╝ ╚═════╝ ╚═╝     ╚═╝╚══════╝\n\n" };
            string[] PUI = { "\n\n\n\t\t\t██████╗  ██████╗ ███████╗    ███████╗██╗   ██╗███████╗████████╗███████╗███╗   ███╗", "\t\t\t██╔══██╗██╔═══██╗██╔════╝    ██╔════╝╚██╗ ██╔╝██╔════╝╚══██╔══╝██╔════╝████╗ ████║", "\t\t\t██████╔╝██║   ██║███████╗    ███████╗ ╚████╔╝ ███████╗   ██║   █████╗  ██╔████╔██║", "\t\t\t██╔═══╝ ██║   ██║╚════██║    ╚════██║  ╚██╔╝  ╚════██║   ██║   ██╔══╝  ██║╚██╔╝██║", "\t\t\t██║     ╚██████╔╝███████║    ███████║   ██║   ███████║   ██║   ███████╗██║ ╚═╝ ██║", "\t\t\t╚═╝      ╚═════╝ ╚══════╝    ╚══════╝   ╚═╝   ╚══════╝   ╚═╝   ╚══════╝╚═╝     ╚═╝\n\n" };
            string[] PLI = { "\t\t\t\t\t╔═══════════════════════════════════════════════╗", "\t\t\t\t\t║           Please log in to continue.          ║", "\t\t\t\t\t╚═══════════════════════════════════════════════╝\n" };
            List<string> menuOptions = new List<string> { "Admin", "Cashier" };


            //List para sa items, price, ordered items, og order quantity
            List<string> menuItems = new List<string> { "Sheriff", "Vandal", "Operator", "Oden" };
            List<double> menuPrices = new List<double> { 800.00, 2900.00, 4700.00, 3200.00 };
            List<string> orderItems = new List<string>();
            List<int> orderQuantities = new List<int>();

            //sales information 
            Dictionary<string, int> itemSales = new Dictionary<string, int>();

            // History stacks
            Stack<string> transactionHistory = new Stack<string>();
            Stack<string> menuHistory = new Stack<string>();

            double total = 0;
            double overAllTotal = 0;

            string name;
            string displayN = "";

            //Effects Varibales
            int delay = 15; // Adjust the delay duration to control the typing speed
            int selectedOptionIndex = 0;

            //Welcome, POS System , Please Log In
            UI_Texts.Welcome(welcome);
            Text_Effects.PressAnyKey();


        //Log In Starts here
        Loginpage:
            Console.Clear();
            UI_Texts.Pui(PUI);
            UI_Texts.PleaseLogIn(PLI);
            string A = "Who is using the system?\n".PadLeft(75);
            Text_Effects.PrintWithTypingEffect(A, delay);

            //Navigation: Admin or Cashier
            while (true)
            {
                Console.Clear(); // Clearing the console to keep only the current menu
                UI_Texts.Pui(PUI);
                UI_Texts.PleaseLogIn(PLI);
                Console.ResetColor();
                Console.WriteLine("Who is using the system?\n".PadLeft(75));
                Text_Effects.Navigation(menuOptions, selectedOptionIndex);//Choose if admin or cashier

                ConsoleKeyInfo key = Console.ReadKey();
                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                        selectedOptionIndex = (selectedOptionIndex - 1 + menuOptions.Count) % menuOptions.Count;
                        break;

                    case ConsoleKey.DownArrow:
                        selectedOptionIndex = (selectedOptionIndex + 1) % menuOptions.Count;
                        break;

                    case ConsoleKey.Enter:
                        Console.WriteLine(); // Move to the next line
                        goto Login;
                }
            }
            
        Login:
            //Log in as ADMIN
            if (selectedOptionIndex == 0)
            {
                Console.Clear(); // Clearing the console to keep only the current menu
                UI_Texts.Pui(PUI);
                UI_Texts.PleaseLogIn(PLI);
                Console.ResetColor();

                Console.Write("Password: ".PadLeft(64));
                string password = Text_Effects.GetHiddenConsoleInput();
        
                if (password == "123")//admin
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Text_Effects.Login(menuOptions[selectedOptionIndex]);
                    Console.ReadLine(); Console.ResetColor(); // Wait for a key press
                    Console.Clear();

                adminpage:
                    Console.Clear();

                    string[] adminMenu = new string[] { "View Products", "Add New products", "Remove Prodcut", "Change Product price" ,
                                                      "Search for Product", "View Total Earnings", "View Item sales","Transcation History"
                                                      ,"Menu history" , "Logout"};
                    Console.WriteLine("\n  Menu Code\t" + " Admin Menu:");
                    Console.WriteLine("-------------------------------------------------------");
                    for (int i = 0; i < adminMenu.Length; i++)//loop ni sa menu sa admin goys
                    {
                        Console.WriteLine($" {i + 1}.\t\t {adminMenu[i]}");
                    }
                    Console.WriteLine("-------------------------------------------------------");
                    Console.Write("Enter menu code: ");

                    if (!int.TryParse(Console.ReadLine(), out int adminChoice))// error pag dili number ang input
                    {
                        Console.WriteLine("Invalid input. Pls try again!.");
                        Console.ReadLine();
                        goto adminpage;
                    }

                    switch (adminChoice)//mao ni siya ang choices sa menu
                    {
                        case 1://Display product lists
                            Console.Clear();
                            Console.WriteLine("\nProduct List &" + "  Price");
                            Console.WriteLine("-------------------------------------------------------");
                            for (int i = 0; i < menuItems.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {menuItems[i],-10} - {menuPrices[i],-6:F2}");
                            }
                            Console.ReadLine();
                            Console.Clear();
                            goto adminpage;

                        case 2:
                        // Add New Item option
                        add:
                            
                            Console.Write("Enter the name of the new item: ");
                            string newItemName = Console.ReadLine();

                            Console.Write("Enter the price of the new item: ");
                            if (!double.TryParse(Console.ReadLine(), out double newItemPrice))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid number.");
                                Console.ReadLine();
                                Console.Clear();
                                goto add;
                            }
                            menuItems.Add(newItemName);
                            menuPrices.Add(newItemPrice);

                            Console.WriteLine($"New item '{newItemName}' added to the menu.");
                            Console.ReadLine();
                            Console.Clear();
                            goto adminpage;

                        case 3:
                            //remove item from admin menu
                            remove:
                            Console.Clear();
                            Console.WriteLine("\nProduct List");
                            Console.WriteLine("-------------------------------------------------------");
                            for (int i = 0; i < menuItems.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {menuItems[i],-10} - {menuPrices[i],-6:F2}");
                            }

                            Console.Write("Enter the number of the item you want to remove from the menu: ");
                            if (!int.TryParse(Console.ReadLine(), out int removeMenuChoice))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid number.");
                                Console.ReadLine();
                                Console.Clear();
                                goto remove;
                            }

                            if (removeMenuChoice > 0 && removeMenuChoice <= menuItems.Count)
                            {
                                string removedItem = menuItems[removeMenuChoice - 1];

                                // Remove the item from the menu
                                menuItems.RemoveAt(removeMenuChoice - 1);
                                menuPrices.RemoveAt(removeMenuChoice - 1);

                                menuHistory.Push($"Removed item '{removedItem}' from the menu");

                                Console.WriteLine($"Item '{removedItem}' removed from the menu and any existing orders.");
                                Console.ReadLine();

                                Console.Clear();
                            }
                            else
                            {
                                Console.WriteLine("Invalid item number. No item removed from the menu.");
                                Console.ReadLine();
                            }
                            Console.Clear();
                            goto adminpage;

                        case 4:
                            // Change Menu Item Price
                            Console.Clear();
                            Console.WriteLine("\nProduct List &" + "  Price");
                            Console.WriteLine("-------------------------------------------------------");
                            for (int i = 0; i < menuItems.Count; i++)//loop ni sa menu para mo pili ug asay e change
                            {
                                Console.WriteLine($"{i + 1}. {menuItems[i],-10} - {menuPrices[i],-6:F2}");
                            }
                            Console.Write("\nEnter the number of the item you want to change the price for: ");
                            if (!int.TryParse(Console.ReadLine(), out int changePriceChoice))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid number.");
                                Console.ReadLine();
                                goto adminpage;
                            }

                            if (changePriceChoice > 0 && changePriceChoice <= menuItems.Count)
                            {
                                Console.Write($"Enter the new price for {menuItems[changePriceChoice - 1]}: ");
                                if (!double.TryParse(Console.ReadLine(), out double newPrice))
                                {
                                    Console.WriteLine("Invalid input. Please enter a valid number.");
                                    Console.ReadLine();
                                    goto adminpage;
                                }

                                menuPrices[changePriceChoice - 1] = newPrice;

                                menuHistory.Push($"Changed price for {menuItems[changePriceChoice - 1]} to {newPrice:F2}");

                                Console.WriteLine($"Price for {menuItems[changePriceChoice - 1]} changed to {newPrice:F2}");
                                Console.ReadLine();
                                goto adminpage;
                            }
                            else
                            {
                                Console.WriteLine("Invalid item number. No price changed.");
                                Console.ReadLine();
                            }
                            Console.Clear();
                            goto adminpage;
                        case 5:
                            // Search for Product
                            Console.Write("\nEnter the name of the product to search: ");
                            string searchProduct = Console.ReadLine();
                            int index = menuItems.IndexOf(searchProduct);
                            if (index != -1)
                            {
                                Console.WriteLine($"{searchProduct} found in the menu. Price: {menuPrices[index]:F2}");
                                Console.ReadLine();
                                goto adminpage;
                            }

                            else
                            {
                                Console.WriteLine($"{searchProduct} not found in the menu.");
                                Console.ReadLine();
                                Console.Clear();
                                goto adminpage;
                            }


                        case 6:
                            // View Total Earnings
                            Console.WriteLine($"\nTotal Earnings:  {overAllTotal:F2}");
                            Console.ReadLine();
                            Console.Clear();
                            goto adminpage;


                        case 7:
                            // View Item Sales
                            Console.Clear();
                            Console.WriteLine("\nItem Sales Report:\n");
                            foreach (var itemSale in itemSales)
                            {
                                Console.WriteLine($"  {itemSale.Key.PadRight(10)} {itemSale.Value} items sold");
                            }
                            Console.ReadLine();
                            Console.Clear();
                            goto adminpage;

                        case 8:
                            // View Transaction History
                            Console.Clear();
                            Console.WriteLine("\nTransaction History:\n");
                            foreach (string transaction in transactionHistory)
                            {
                                Console.WriteLine(transaction);
                            }
                            Console.ReadLine();
                            goto adminpage;

                        case 9:
                            //view menu history
                            Console.Clear();
                            Console.WriteLine("\nMenu History:\n");
                            foreach (string menuEvent in menuHistory)
                            {
                                Console.WriteLine(menuEvent);
                            }
                            Console.ReadLine();
                            goto adminpage;
                        case 10:
                            goto Loginpage;


                        default:
                            Console.WriteLine("Invalid choice. Exiting admin mode.");
                            Console.ReadLine();
                            break;
                    }

                }

                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("Incorrect Password! Please try again.");
                    Console.ReadLine();
                    goto Login;
                }
            }

            //Log in as CASHIER
            else if (selectedOptionIndex == 1)
            {
                Console.Clear(); // Clearing the console to keep only the current menu
                UI_Texts.Pui(PUI);
                UI_Texts.PleaseLogIn(PLI);
                Console.ResetColor();
                Console.Write("User Name: ".PadLeft(64));
                name = Console.ReadLine();
                Console.Write("Password: ".PadLeft(64));
                string password = Text_Effects.GetHiddenConsoleInput();
                if (password == "1234")//CASHIER
                {
                    Console.Clear();

                mainpage:
                    bool ordering = true;//Pag wala pa na pindot and "0" padayun ra gihapon ang user sa iya gibati

                    do
                    {
                        // Display the menu
                        Console.Clear();
                        Console.WriteLine("\t\tWelcome to the Ordering System!\n");
                        Console.WriteLine(" ");
                        Console.WriteLine(" Menu Code" + "\t Items:".PadRight(33) + "Price:");
                        Console.WriteLine("===================================================================");
                        for (int i = 0; i < menuItems.Count; i++)
                        {
                            Console.WriteLine($" {i + 1}.\t\t {menuItems[i].PadRight(30)} {menuPrices[i]:F2}");
                        }
                        Console.WriteLine("===================================================================");//hugaw kaayo bahala nana
                        Console.WriteLine("\t\t Options:\n");
                        Console.WriteLine($" {menuItems.Count + 1}.\t\t Add New Item");
                        Console.WriteLine($" {menuItems.Count + 2}.\t\t Remove Item");
                        Console.WriteLine($" {menuItems.Count + 3}.\t\t Remove Item from the order");
                        Console.WriteLine($" {menuItems.Count + 4}.\t\t Show Current Order");
                        Console.WriteLine($" {menuItems.Count + 5}.\t\t Logout");
                        Console.WriteLine("==================================================================");
                        Console.Write("\nEnter menu code (0 to finish ordering): ");


                        if (!int.TryParse(Console.ReadLine(), out int choice))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid number.");
                            Console.ReadLine();
                            continue;
                        }

                        if (choice == 0)//Pag ma pindot na ang zero proceed na sa payment either e cancel niya or e confirm bahala siya sa iya kinabuhi
                        {
                            ordering = false;
                            break;
                        }

                        if (choice == menuItems.Count + 1)
                        {
                            // Add New Item option
                            Console.Write("Enter the name of the new item: ");
                            string newItemName = Console.ReadLine();

                            Console.Write("Enter the price of the new item: ");
                            if (!double.TryParse(Console.ReadLine(), out double newItemPrice))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid number.");
                                Console.ReadLine();
                                continue;
                            }

                            menuItems.Add(newItemName);
                            menuPrices.Add(newItemPrice);

                            menuHistory.Push($"Added new item '{newItemName}' to the menu");

                            Console.WriteLine($"New item '{newItemName}' added to the menu.");
                            Console.ReadLine();
                            Console.Clear();
                            continue;
                        }

                        if (choice == menuItems.Count + 2)
                        {
                            // Remove Item from Menu option
                            Console.Write("Enter the number of the item you want to remove from the menu: ");
                            if (!int.TryParse(Console.ReadLine(), out int removeMenuChoice))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid number.");
                                Console.ReadLine();
                                continue;
                            }

                            if (removeMenuChoice > 0 && removeMenuChoice <= menuItems.Count)
                            {
                                string removedItem = menuItems[removeMenuChoice - 1];

                                // Remove the item from the menu
                                menuItems.RemoveAt(removeMenuChoice - 1);
                                menuPrices.RemoveAt(removeMenuChoice - 1);

                                // Remove the item from any existing orders
                                for (int i = orderItems.Count - 1; i >= 0; i--)
                                {
                                    if (orderItems[i] == removedItem)
                                    {
                                        orderItems.RemoveAt(i);
                                        orderQuantities.RemoveAt(i);
                                    }
                                }

                                menuHistory.Push($"Removed item '{removedItem}' from the menu");

                                Console.WriteLine($"Item '{removedItem}' removed from the menu and any existing orders.");
                                Console.ReadLine();

                                Console.Clear();
                            }
                            else
                            {
                                Console.WriteLine("Invalid item number. No item removed from the menu.");
                                Console.ReadLine();
                            }
                            Console.Clear();

                            continue;
                        }

                        if (choice == menuItems.Count + 3)
                        {
                            // Display current order
                            Console.WriteLine("\nCurrent Order:");
                            for (int i = 0; i < orderItems.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {orderQuantities[i]} x {orderItems[i]} - {orderQuantities[i] * menuPrices[menuItems.IndexOf(orderItems[i])]:F2}");
                            }
                            // Remove Item from Order option
                            Console.Write("Enter the number of the item you want to remove from the order: ");
                            if (!int.TryParse(Console.ReadLine(), out int removeOrderChoice))
                            {
                                Console.WriteLine("Invalid input. Please enter a valid number.");
                                Console.ReadLine();
                                continue;
                            }

                            if (removeOrderChoice > 0 && removeOrderChoice <= orderItems.Count)
                            {
                                string removedItem = orderItems[removeOrderChoice - 1];
                                int removedQuantity = orderQuantities[removeOrderChoice - 1];

                                orderItems.RemoveAt(removeOrderChoice - 1);
                                orderQuantities.RemoveAt(removeOrderChoice - 1);

                                if (removedItem != "Canceled order")
                                {
                                    itemSales[removedItem] -= removedQuantity; // Exclude canceled orders from item sales
                                }

                                transactionHistory.Push($"Removed {removedQuantity} x {removedItem} from the order");

                                Console.WriteLine($"Item '{removedItem}' (Quantity: {removedQuantity}) removed from the order.");
                                Console.ReadLine();

                                Console.Clear(); // Clear the console
                            }
                            else
                            {
                                Console.WriteLine("Invalid item number. No item removed from the order.");
                                Console.ReadLine();
                            }

                            continue;
                        }

                        if (choice == menuItems.Count + 4)
                        {
                            // Display current order
                            Console.WriteLine("\nCurrent Order:");
                            for (int i = 0; i < orderItems.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {orderQuantities[i]} x {orderItems[i]} - {orderQuantities[i] * menuPrices[menuItems.IndexOf(orderItems[i])]:F2}");
                            }
                            Console.ReadLine();
                            Console.Clear();
                            continue;
                        }

                        if (choice == menuItems.Count + 5)//cashier logout
                        {
                            //clear all the pending orders
                            // Record canceled order in transaction history
                            if (orderItems.Count <= 0)
                            {
                                total = 0;
                                orderItems.Clear();
                                orderQuantities.Clear();
                                name = " ";
                                goto Loginpage;
                            }
                            else
                            {
                                transactionHistory.Push("\nCanceled order - " + "Cashier: " + displayN);
                                // Update item sales for completed orders
                                foreach (var item in orderItems)
                                {
                                    if (item != "Canceled order")
                                    {
                                        itemSales[item] -= orderQuantities[orderItems.IndexOf(item)];
                                    }
                                }
                                total = 0;
                                orderItems.Clear();
                                orderQuantities.Clear();
                                name = " ";
                                goto Loginpage;
                            }

                        }

                        if (choice > 0 && choice <= menuItems.Count)
                        {
                            Console.Write($"Enter quantity for {menuItems[choice - 1]}: ");
                            int quantity = int.Parse(Console.ReadLine());

                            if (quantity > 0)
                            {
                                // Update sales information
                                if (itemSales.ContainsKey(menuItems[choice - 1]))
                                {
                                    itemSales[menuItems[choice - 1]] += quantity;
                                }
                                else
                                {
                                    itemSales[menuItems[choice - 1]] = quantity;
                                }


                                transactionHistory.Push($"Added {quantity} x {menuItems[choice - 1]} to the order");

                                orderItems.Add(menuItems[choice - 1]);
                                orderQuantities.Add(quantity);
                            }
                            else
                            {
                                Console.WriteLine("Quantity must be greater than 0. Item not added.");
                                Console.ReadLine();
                            }
                            Console.Clear();
                        }
                        else
                        {
                            Console.WriteLine("Invalid option. Please choose a valid item number.");
                            Console.ReadLine();
                        }




                    } while (ordering);

                    //Payment proccess nani siya dri
                    // Calculate the total
                    for (int i = 0; i < orderItems.Count; i++)
                    {
                        total += orderQuantities[i] * menuPrices[menuItems.IndexOf(orderItems[i])];
                    }



                    // Display the final order
                    Console.Clear();
                    Console.WriteLine("\nFinal Order:\n");
                    for (int i = 0; i < orderItems.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {orderQuantities[i]} x {orderItems[i]} - {orderQuantities[i] * menuPrices[menuItems.IndexOf(orderItems[i])]:F2}");

                    }
                    Console.WriteLine($"\nTotal: {total:F2}");
                    if (total == 0)
                    {
                        Console.WriteLine("No Orderd Item!");
                        Console.ReadLine();
                        goto mainpage;
                    }

                askMoney:
                    // Ask for the amount of money
                    Console.Write("Enter the amount of money you have: ");
                    if (!double.TryParse(Console.ReadLine(), out double amountPaid))
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");
                        Console.ReadLine();
                        goto askMoney;

                    }

                    // Calculate and display the change
                    double change = amountPaid - total;
                    if (change >= 0)
                    {
                        // Confirm order and pay
                        Console.Write("\nDo you want to confirm the order and pay? (y/n): \n");
                        if (Console.ReadLine().ToLower() == "y")
                        {
                            Console.WriteLine($"Change: {change:F2}");
                            Console.WriteLine("Payment successful. Thank you for your order!");
                            // Record canceled order in transaction history
                            transactionHistory.Push("\nSuccessful Order  -  Cashier: " + displayN);

                            overAllTotal += amountPaid - change;

                            displayN += name;

                            orderQuantities.Clear();
                            total = 0;
                            orderItems.Clear();
                            Console.ReadLine();
                            goto mainpage;
                        }
                        else
                        {
                            Console.WriteLine("Order canceled. No payment made.");
                            // Record canceled order in transaction history
                            transactionHistory.Push("\nCanceled order - " + "Cashier: " + displayN);
                            // Update item sales for completed orders
                            foreach (var item in orderItems)
                            {
                                if (item != "Canceled order")
                                {
                                    itemSales[item] -= orderQuantities[orderItems.IndexOf(item)];
                                }
                            }
                            orderQuantities.Clear();
                            total = 0;
                            orderItems.Clear();
                            Console.ReadLine();
                            goto mainpage;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Insufficient funds. Order canceled.");
                        // Record canceled order in transaction history
                        transactionHistory.Push("\nCanceled order - " + "Cashier: " + displayN);
                        // Update item sales for completed orders
                        foreach (var item in orderItems)
                        {
                            if (item != "Canceled order")
                            {
                                itemSales[item] -= orderQuantities[orderItems.IndexOf(item)];
                            }
                        }
                        orderQuantities.Clear();
                        total = 0;
                        orderItems.Clear();
                        Console.ReadLine();
                        Console.Clear();
                        goto mainpage;
                    }

                }

                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("\n\t\t\t\t\t  Incorrect Password! Please try again.");
                    Console.ReadKey();
                    goto Login;
                }
            }
        }       
    }
}
