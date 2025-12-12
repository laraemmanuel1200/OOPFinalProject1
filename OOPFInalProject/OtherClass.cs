using System;
using System.IO;
using System.Threading;
using System.Linq; // ✅ added so .All(), .Any(), etc. work properly
using System.Collections.Generic; // ✅ added for List<Employee> and List<Order>
using CustomerClass;
using EmployeeClass;

namespace Final_Project_Classes
{

    public  class Users_Info
    {
        public string name;
        private string username;
        private string password;
        public string contactnum;

        public string Username
        {
            get { return username; }
            set { username = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public Users_Info(string name, string username, string password, string contact)
        {
            this.name = name;
            this.username = username;
            this.password = password;
            this.contactnum = contact;
        }
    }


    public class Water
    {
        public string Brand { get; set; }
        public string Volume { get; set; }
        public double PricePerUnit { get; set; }
        public int AvailableStock { get; set; }

        public Water(string brand, string volume, double price, int stock)
        {
            Brand = brand;
            Volume = volume;
            PricePerUnit = price;
            AvailableStock = stock;
        }
    }

    public class Order
    {
        public int OrderNo { get; set; }
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public Water ItemType { get; set; }
        public int NoOfItems { get; set; }
        public double TotalPrice { get; set; }
        public string Status { get; set; } // Pending or for delivery

        public Order(int id, string customerName, string address, Water Type, int gallons)
        {
            OrderNo = id;
            CustomerName = customerName;
            Address = address;
            ItemType = Type;
            NoOfItems = gallons;
            TotalPrice = Type.PricePerUnit * gallons;
            Status = "Pending"; 
        }
    }

    public class Branch
    {
        public string BranchName { get; set; }
        public string BranchAddress { get; set; }
        public List<Employee> Employees { get; set; }
        public List<Order> Orders { get; set; }
        public double TotalSales { get; set; }
        public List<Water> Stock { get; set; }
        public Branch(string name, string address)
        {
            BranchName = name;
            BranchAddress = address;
            Employees = new List<Employee>();
            Orders = new List<Order>();
            TotalSales = 0;
        }
    }


    //FUNCTIONS

    public static class Functions
    {

        public static void WelcomeMessage()
        {

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\t\t\t\t\t╔═══════════════════════════════════════════╗");
            Console.WriteLine("\t\t\t\t\t║       LARA'S WATER REFILLING STATION      ║");   
            Console.WriteLine("\t\t\t\t\t╚═══════════════════════════════════════════╝");
            Console.ResetColor();
        }

        public static char WhoisUser()
        {
            char dec;
            ConsoleColor originalColor = Console.ForegroundColor;
            while (true)
            {
                try
                {
                    Functions.WelcomeMessage();
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n=== Main Menu ==="); Console.WriteLine();
                    Console.WriteLine("[ a ] - Are you a Customer? ");
                    Console.WriteLine();
                    Console.WriteLine("[ b ] - Are you an Admin? ");
                    Console.Write("\n[ c ] - Are you an Employee? ");
                    Console.ResetColor();
                    char UserDecision = Decisions();
                    if (UserDecision == 'a') return 'a';
                    else if (UserDecision == 'b') return 'b';
                    else if (UserDecision == 'c') return 'c';
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine();
                        Console.WriteLine();
                        Console.WriteLine("Invalid choice. Please press | a, b, or c | only.");
                        Console.ResetColor();
                        Thread.Sleep(2000);
                        Console.Clear();
                        Console.ForegroundColor = originalColor;
                        continue;
                    }
                }
                catch (InvalidOperationException)
                {
                    Console.WriteLine("\nError occured");
                    continue;
                }
            }
        }

        public static char Decisions()
        {
            char dec;
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            dec = char.ToLower(keyInfo.KeyChar);
            return dec;
        }

        public static void DeleteConsoleLines(int lines)
        {
            int currentLineCursor = Console.CursorTop;

            for (int i = 0; i < lines; i++)
            {
                if (currentLineCursor == 0) break; // stop if at the top

                currentLineCursor--; // move to the previous line
                Console.SetCursorPosition(0, currentLineCursor); // move cursor to start of line
                Console.Write(new string(' ', Console.WindowWidth)); // overwrite line with spaces
                Console.SetCursorPosition(0, currentLineCursor); // move cursor back to start
            }
        }

        public static string GetHiddenPassword()
        {
            var password = new System.Text.StringBuilder();
            bool showPassword = false;

            ConsoleKeyInfo key;

            // Get cursor position after "Enter password: "
            int startLeft = Console.CursorLeft;
            int startTop = Console.CursorTop;

            void Redraw()
            {
                Console.SetCursorPosition(startLeft, startTop);
                string display = showPassword ? password.ToString() : new string('*', password.Length);

                Console.Write(display);

                // clear trailing chars from previous display
                Console.Write(new string(' ', Console.BufferWidth - Console.CursorLeft));

                // reset cursor to end of password text
                Console.SetCursorPosition(startLeft + display.Length, startTop);
            }

            while (true)
            {
                key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }

                // TAB TOGGLE SHOW/HIDE PASSWORD
                if (key.Key == ConsoleKey.Tab)
                {
                    showPassword = !showPassword;
                    Redraw();
                    continue;
                }

                // BACKSPACE
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password.Remove(password.Length - 1, 1);
                        Redraw();
                    }
                    continue;
                }

                // Normal characters
                if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Redraw();
                }
            }

            return password.ToString();
        }


        public static bool IsStrongPassword(string password)
        {
            return password.Any(char.IsUpper) && password.Any(char.IsDigit);
        }

        public static string CurrentCustomerUsername = "";
        public static string CurrentEmployeeUsername = "";
        public static string CurrentEmployeeRole = "";
        public static string CurrentEmployeeBranch = "";

        public static char CustomerDashboard()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n=== CUSTOMER DASHBOARD ===");
            Console.ResetColor();
            Console.WriteLine("\n[ a ] - Place Order");
            Console.WriteLine("[ b ] - View Orders");
            Console.WriteLine("[ c ] - Add Balance");
            Console.WriteLine("[ d ] - Check Account Info");
            Console.WriteLine("[ e ] - Cancel Order");
            Console.WriteLine("[ f ] - Pay Orders");
            Console.WriteLine("[ g ] - View Order Receipts");
            Console.WriteLine("[ h ] - Change Password");
            Console.WriteLine("[ i ] - Log-out");

            Console.Write("\nEnter your choice: ");
            return Functions.Decisions();
        }


        // ===================== ADMIN SECTION =====================
        public static char AdminSection()
        {
            Functions.WelcomeMessage();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[ a ] - Create Admin Account");
            Console.WriteLine("\n[ b ] - Log-in");
            Console.WriteLine("\n[ c ] - Forgot Password");
            Console.WriteLine("\n[ d ] - Back to Main Menu");
            Console.ResetColor();

            char choice = Functions.Decisions();

            // This time we just RETURN the choice — not process it here
            return choice;
        }




        // ===================== ADMIN DASHBOARD =====================
        public static char AdminDashboard()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n=== ADMIN DASHBOARD ===");
            Console.ResetColor();
            Console.WriteLine("\n[ a ] - Add Branch");
            Console.WriteLine("[ b ] - Add Employee");
            Console.WriteLine("[ c ] - Transfer Employee");      
            Console.WriteLine("[ d ] - Change Password");  
            Console.WriteLine("[ e ] - Remove Employee");
            Console.WriteLine("[ f ] - View Branches");
            Console.WriteLine("[ g ] - View Branch Sales");
            Console.WriteLine("[ h ] - Logout");

            return Functions.Decisions();
        }


        public static char EmployeeSection()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n[ a ] - Log-in ");
            Console.WriteLine("\n[ b ] - Forgot Password ");
            Console.Write("\n[ c ] - Back to Main Menu ");
            Console.ResetColor();

            char empChoice = Functions.Decisions();

            if (empChoice == 'a' || empChoice == 'b' || empChoice == 'c')
            {
                return empChoice;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid choice. Please select 'a' or 'b' only.");
                Console.ResetColor();
                Thread.Sleep(2000);
                Console.Clear();
                return EmployeeSection(); // re-display the menu
            }
        }
    }
}

//FILEPATHS

public static class FilePaths
{
    // Base directory where all text files are stored
    public static string BaseDir = @"C:\Users\Emmanuel\source\repos\OOPFinalProject\OOPFInalProject\For File Handling";

    // Individual files
    public static string CustomersFile = Path.Combine(BaseDir, "customers.txt");
    public static string EmployeesFile = Path.Combine(BaseDir, "employees.txt");
    public static string OrdersFile = Path.Combine(BaseDir, "orders.txt");
    public static string AdminPath = Path.Combine(BaseDir, "Admins.txt");
    public static string EmployeePath = Path.Combine(BaseDir, "Employees.txt");
    public static string WaterItemsFile = Path.Combine(BaseDir, "WaterItems.txt");
    public static string BranchesFile = Path.Combine(BaseDir, "branches.txt");
    public static string BaseInventoryFolder = Path.Combine(BaseDir, "BranchInventories");

}



