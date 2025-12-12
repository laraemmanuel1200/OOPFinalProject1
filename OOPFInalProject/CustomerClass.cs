using Final_Project_Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace CustomerClass
{
    public class Customer : Users_Info
    {
        private int numoforder;
        private string address = "";
        private double balance;

        public int NumOfOrder
        {
            get { return numoforder; }
            set { numoforder = value; }
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public double Balance
        {
            get { return balance; }
            set { balance = value; }
        }

        public Customer(string name, string username, string password, string contact, int numoforder, string address, double balance)
            : base(name, username, password, contact)
        {
            this.numoforder = numoforder;
            this.address = address;
            this.balance = balance;
        }

        public static string LoggedInUsername = ""; // optional, kept for backward-compat

        public static char Login()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n=== CUSTOMER LOGIN ===");
            Console.ResetColor();

            Console.Write("\nEnter username: ");
            string username = Console.ReadLine();

            Console.Write("Enter password: ");
            string password = Functions.GetHiddenPassword();

            if (!File.Exists(FilePaths.CustomersFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nNo customer accounts found. Create an account first.");
                Console.ResetColor();
                Thread.Sleep(1200);
                return 'b';
            }

            string[] lines = File.ReadAllLines(FilePaths.CustomersFile);

            foreach (string line in lines)
            {
                string[] parts = line.Split('|');

                if (parts.Length >= 3)
                {
                    string storedUsername = parts[1];
                    string storedPassword = parts[2];

                    if (username.Equals(storedUsername, StringComparison.OrdinalIgnoreCase) && password == storedPassword)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nLogin successful!");
                        Console.ResetColor();

                        // IMPORTANT: keep both variables in sync so other code works
                        LoggedInUsername = storedUsername;
                        Functions.CurrentCustomerUsername = storedUsername;

                        Thread.Sleep(800);
                        return 'a'; // success
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid username or password. Please try again.");
            Console.ResetColor();
            Thread.Sleep(1000);
            return 'b'; // fail
        }

        // CreateAccount, ForgotPassword etc. (unchanged -- kept as you had them)
        public static Customer CreateAccount()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n--- CREATE A NEW CUSTOMER ACCOUNT ---\n");

            string name, username, password, contact, address;

            Console.Write("Enter your full name: ");
            name = Console.ReadLine();

            // USERNAME VALIDATION
            while (true)
            {
                Console.Write("Enter username: ");
                username = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(username))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Username cannot be empty!");
                    Thread.Sleep(2000);
                    Functions.DeleteConsoleLines(2);
                    Console.ResetColor();
                    continue;
                }

                if (File.Exists(FilePaths.CustomersFile) && File.ReadAllLines(FilePaths.CustomersFile).Any(line => line.Split('|')[1] == username))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("That username already exists. Try another one.");
                    Thread.Sleep(2000);
                    Functions.DeleteConsoleLines(2);
                    Console.ResetColor();
                    continue;
                }

                break;
            }

            // PASSWORD VALIDATION
            while (true)
            {
                Console.Write("Enter password: ");
                password = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(password))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Password cannot be empty!");
                    Console.ResetColor();
                    continue;
                }

                if (!Functions.IsStrongPassword(password))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Weak password! Must contain at least one uppercase letter and one number.");
                    Thread.Sleep(2000);
                    Functions.DeleteConsoleLines(2);
                    Console.ResetColor();
                    continue;
                }

                break;
            }

            // CONTACT VALIDATION
            while (true)
            {
                Console.Write("Enter contact number (11 digits): ");
                contact = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(contact) || contact.Length != 11 || !contact.All(char.IsDigit))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid contact number! It must contain exactly 11 digits.");
                    Thread.Sleep(2000);
                    Functions.DeleteConsoleLines(2);
                    Console.ResetColor();
                    continue;
                }
                break;
            }

            Console.Write("Enter address: ");
            address = Console.ReadLine();

            int numOfOrder = 0;
            double balance = 0;

            // Create Customer object
            Customer newCustomer = new Customer(name, username, password, contact, numOfOrder, address, balance);

            // Save to file
            Directory.CreateDirectory(Path.GetDirectoryName(FilePaths.CustomersFile));
            using (StreamWriter sw = new StreamWriter(FilePaths.CustomersFile, true))
            {
                sw.WriteLine($"{name}|{username}|{password}|{contact}|{numOfOrder}|{address}|{balance}");
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nAccount created successfully!");
            Thread.Sleep(1200);
            Console.ResetColor();

            return newCustomer;
        }

        public static void ForgotPassword()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n--- CUSTOMER PASSWORD RECOVERY ---\n");

            if (!File.Exists(FilePaths.CustomersFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No customer accounts found!");
                Console.ResetColor();
                Thread.Sleep(1200);
                Console.Clear();
                return;
            }

            Console.Write("Enter your username: ");
            string username = Console.ReadLine();

            string[] lines = File.ReadAllLines(FilePaths.CustomersFile);
            int foundIndex = -1;
            string[] userData = null;

            for (int i = 0; i < lines.Length; i++)
            {
                string[] data = lines[i].Split('|');
                if (data.Length >= 4 && data[1].Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    foundIndex = i;
                    userData = data;
                    break;
                }
            }

            if (foundIndex == -1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nUsername not found!");
                Console.ResetColor();
                Thread.Sleep(1200);
                Console.Clear();
                return;
            }

            // Verify contact number before allowing password change
            Console.Write("\nEnter your registered contact number: ");
            string contactInput = Console.ReadLine();

            if (contactInput != userData[3])
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nContact number does not match our records!");
                Console.ResetColor();
                Thread.Sleep(1200);
                Console.Clear();
                return;
            }

            // Get and validate new password
            string newPassword;
            while (true)
            {
                Console.Write("\nEnter your new password: ");
                newPassword = Functions.GetHiddenPassword(); // ← Hidden password

                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Password cannot be empty!");
                    Console.ResetColor();
                    Thread.Sleep(1200);
                    Functions.DeleteConsoleLines(3);
                    continue;
                }

                if (!Functions.IsStrongPassword(newPassword))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Weak password! Must contain at least 1 uppercase letter and 1 number.");
                    Console.ResetColor();
                    Thread.Sleep(1500);
                    Functions.DeleteConsoleLines(3);
                    continue;
                }

                Console.Write("Re-enter new password for confirmation: ");
                string confirm = Functions.GetHiddenPassword(); // ← Hidden confirm password

                if (newPassword != confirm)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Passwords do not match! Try again.");
                    Console.ResetColor();
                    Thread.Sleep(1500);
                    Functions.DeleteConsoleLines(4);
                    continue;
                }

                break;
            }

            // Update the password in the file
            userData[2] = newPassword;
            lines[foundIndex] = string.Join("|", userData);
            File.WriteAllLines(FilePaths.CustomersFile, lines);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nPassword updated successfully!");
            Console.ResetColor();
            Thread.Sleep(1200);
            Console.Clear();
        }

        /// <summary>
        /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /// </summary>
        public static void AddBalance()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n--- ADD BALANCE ---\n");

            if (!File.Exists(FilePaths.CustomersFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No customer data found!");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }

            string[] lines = File.ReadAllLines(FilePaths.CustomersFile);
            bool found = false;

            for (int i = 0; i < lines.Length; i++)
            {
                string[] data = lines[i].Split('|');

                if (data.Length >= 7 && data[1].Equals(Functions.CurrentCustomerUsername, StringComparison.OrdinalIgnoreCase))
                {
                    found = true;

                    Console.Write("Enter amount to add: ");
                    if (double.TryParse(Console.ReadLine(), out double amount) && amount > 0)
                    {
                        double currentBalance = 0;
                        double.TryParse(data[6], out currentBalance);
                        currentBalance += amount;
                        data[6] = currentBalance.ToString("F2");

                        lines[i] = string.Join("|", data);
                        File.WriteAllLines(FilePaths.CustomersFile, lines);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\nBalance successfully added! New Balance: ₱{currentBalance:F2}");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid amount!");
                    }
                    Console.ResetColor();
                    Thread.Sleep(1200);
                    break;
                }
            }

            if (!found)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nUser not found in file!");
                Console.ResetColor();
                Thread.Sleep(1200);
            }
        }

        /// <summary>
        /// ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /// </summary>

        public static void PlaceOrder()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n--- PLACE ORDER ---\n");

            if (string.IsNullOrEmpty(Functions.CurrentCustomerUsername))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You must be logged in to place an order.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            // ✅ Use centralized branch file
            string branchFile = FilePaths.BranchesFile;
            if (!File.Exists(branchFile) || File.ReadAllLines(branchFile).Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No branches available to place an order.");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }

            // ✅ Select Branch (formerly Functions.SelectBranch)
            Console.WriteLine("=== SELECT BRANCH ===");
            var branches = File.ReadAllLines(branchFile);
            for (int i = 0; i < branches.Length; i++)
            {
                var parts = branches[i].Split(',');
                if (parts.Length >= 2)
                    Console.WriteLine($"[{i + 1}] {parts[0]} - {parts[1]}");
            }

            Console.Write("\nEnter branch number: ");
            if (!int.TryParse(Console.ReadLine(), out int branchChoice) || branchChoice < 1 || branchChoice > branches.Length)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid branch choice.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            string branch = branches[branchChoice - 1].Split(',')[0];

            // ✅ Inventory path per branch
            string path = GetBranchInventoryPath(branch);
            if (!File.Exists(path))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"No available items in branch '{branch}'.");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }

            var inventoryLines = File.ReadAllLines(path).ToList();
            if (inventoryLines.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No available items to order.\n");
                Console.ResetColor();
                return;
            }

            // --- Display Table ---
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nAvailable Items in {branch} branch:\n");
            Console.ResetColor();

            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine($" {"No",-3} | {"Brand",-15} | {"Volume",-10} | {"Price",-8} | {"Stock",-5}");
            Console.WriteLine("--------------------------------------------------------------");

            for (int i = 0; i < inventoryLines.Count; i++)
            {
                var data = inventoryLines[i].Split(',');
                if (data.Length >= 4)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($" [{i + 1,-2}] | {data[0],-15} | {data[1],-10} | ₱{data[2],-7} | {data[3],-5}");
                    Console.ResetColor();
                }
            }

            Console.WriteLine("--------------------------------------------------------------");

            // --- Order Selection ---
            Console.Write("\nEnter item number to order: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > inventoryLines.Count)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid choice.\n");
                Console.ResetColor();
                return;
            }

            var selected = inventoryLines[choice - 1].Split(',');
            string brand = selected[0];
            string volume = selected[1];

            if (!double.TryParse(selected[2], out double price) || !int.TryParse(selected[3], out int stock))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid data in inventory.\n");
                Console.ResetColor();
                return;
            }

            Console.Write($"Enter quantity of {brand} {volume}: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid quantity.\n");
                Console.ResetColor();
                return;
            }

            if (quantity > stock)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Not enough stock available.\n");
                Console.ResetColor();
                return;
            }

            Console.Write("Enter delivery address: ");
            string deliveryAddress = Console.ReadLine();

            double totalPrice = price * quantity;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nYou ordered {quantity}x {brand} {volume}.");
            Console.WriteLine($"Total price: ₱{totalPrice:F2}");
            Console.ResetColor();

            Console.Write("\nConfirm order? (y/n): ");
            char confirm = char.ToLower(Console.ReadKey().KeyChar);
            Console.WriteLine();

            if (confirm != 'y')
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nOrder cancelled.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            // ✅ Update inventory stock
            int newStock = stock - quantity;
            selected[3] = newStock.ToString();
            inventoryLines[choice - 1] = string.Join(",", selected);
            File.WriteAllLines(path, inventoryLines);

            // ✅ Save order with branch info
            string orderID = Guid.NewGuid().ToString().Substring(0, 8);
            string orderDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string product = $"{brand} {volume}";
            string orderLine = $"{orderID}|{Functions.CurrentCustomerUsername}|{branch}|{product}|{quantity}|{price:F2}|{totalPrice:F2}|{deliveryAddress}|Pending|{orderDate}";
            File.AppendAllText(FilePaths.OrdersFile, orderLine + Environment.NewLine);

            // ✅ Increment customer order count
            if (File.Exists(FilePaths.CustomersFile))
            {
                var customers = File.ReadAllLines(FilePaths.CustomersFile).ToList();
                for (int i = 0; i < customers.Count; i++)
                {
                    var cd = customers[i].Split('|');
                    if (cd.Length >= 7 && cd[1].Equals(Functions.CurrentCustomerUsername, StringComparison.OrdinalIgnoreCase))
                    {
                        if (!int.TryParse(cd[4], out int n)) n = 0;
                        n++;
                        cd[4] = n.ToString();
                        customers[i] = string.Join("|", cd);
                        break;
                    }
                }
                File.WriteAllLines(FilePaths.CustomersFile, customers);
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✅ Order placed successfully! Status: PENDING");
            Console.ResetColor();
            Thread.Sleep(1400);
        }

        public static void PayOrders()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n--- PAY ORDERS ---\n");

            if (string.IsNullOrEmpty(Functions.CurrentCustomerUsername))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You must be logged in to pay orders.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            if (!File.Exists(FilePaths.OrdersFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No orders found.\n");
                Console.ResetColor();
                return;
            }

            // Load all orders and filter pending orders for current user
            var allOrders = File.ReadAllLines(FilePaths.OrdersFile).ToList();
            var pendingOrders = allOrders
                .Select(o => o.Split('|'))
                .Where(parts => parts.Length >= 10
                                && parts[1].Equals(Functions.CurrentCustomerUsername, StringComparison.OrdinalIgnoreCase)
                                && parts[8].Equals("Pending", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (pendingOrders.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("You have no pending orders to pay.\n");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }

            // Get current balance
            double currentBalance = 0;
            if (File.Exists(FilePaths.CustomersFile))
            {
                var customers = File.ReadAllLines(FilePaths.CustomersFile);
                foreach (var line in customers)
                {
                    var cd = line.Split('|');
                    if (cd.Length >= 7 && cd[1].Equals(Functions.CurrentCustomerUsername, StringComparison.OrdinalIgnoreCase))
                    {
                        double.TryParse(cd[6], out currentBalance);
                        break;
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Current Balance: ₱{currentBalance:F2}\n");
            Console.ResetColor();

            // Display pending orders
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("-------------------------------------------------------------------------------------------");
            Console.WriteLine($" {"No",-3} | {"Order ID",-10} | {"Branch",-10} | {"Product",-25} | {"Qty",-5} | {"Total",-10} | {"Date",-20}");
            Console.WriteLine("-------------------------------------------------------------------------------------------");
            Console.ResetColor();

            for (int i = 0; i < pendingOrders.Count; i++)
            {
                var p = pendingOrders[i];
                Console.WriteLine($" [{i + 1,-2}] | {p[0],-10} | {p[2],-10} | {p[3],-25} | {p[4],-5} | ₱{p[6],-9} | {p[9],-20}");
            }

            Console.WriteLine("-------------------------------------------------------------------------------------------");

            Console.Write("\nEnter the numbers of the orders to pay (comma-separated), or 'a' to pay all: ");
            string input = Console.ReadLine()?.Trim().ToLower();

            List<int> selectedIndices = new List<int>();

            if (input == "a")
            {
                selectedIndices = Enumerable.Range(0, pendingOrders.Count).ToList();
            }
            else
            {
                var parts = input.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in parts)
                {
                    if (int.TryParse(part, out int idx) && idx >= 1 && idx <= pendingOrders.Count)
                    {
                        int zeroBased = idx - 1;
                        if (!selectedIndices.Contains(zeroBased))
                            selectedIndices.Add(zeroBased);
                    }
                }
            }

            if (selectedIndices.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nNo valid orders selected.\n");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            // Calculate total due and also accumulate totals per branch to update branch sales
            double totalDue = 0;
            var branchTotals = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

            foreach (var si in selectedIndices)
            {
                var arr = pendingOrders[si];
                if (arr.Length >= 7 && double.TryParse(arr[6], out double t))
                {
                    totalDue += t;

                    string branch = arr[2];
                    if (!branchTotals.ContainsKey(branch)) branchTotals[branch] = 0;
                    branchTotals[branch] += t;
                }
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nTotal amount to pay: ₱{totalDue:F2}");
            Console.WriteLine($"Available balance: ₱{currentBalance:F2}");
            Console.ResetColor();

            if (totalDue > currentBalance)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInsufficient balance to complete the payment.");
                Console.ResetColor();
                Console.Write("\nWould you like to add balance now? (y/n): ");
                char add = char.ToLower(Console.ReadKey().KeyChar);
                Console.WriteLine();
                if (add == 'y')
                {
                    AddBalance();
                    // re-read balance
                    currentBalance = 0;
                    var customers = File.ReadAllLines(FilePaths.CustomersFile);
                    foreach (var line in customers)
                    {
                        var cd = line.Split('|');
                        if (cd.Length >= 7 && cd[1].Equals(Functions.CurrentCustomerUsername, StringComparison.OrdinalIgnoreCase))
                        {
                            double.TryParse(cd[6], out currentBalance);
                            break;
                        }
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\nUpdated Balance: ₱{currentBalance:F2}");
                    Console.ResetColor();

                    if (totalDue > currentBalance)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nStill insufficient balance. Payment cancelled.");
                        Console.ResetColor();
                        Thread.Sleep(1200);
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("\nPayment cancelled.");
                    Thread.Sleep(1000);
                    return;
                }
            }

            Console.Write("\nConfirm payment? (y/n): ");
            char confirmPay = char.ToLower(Console.ReadKey().KeyChar);
            Console.WriteLine();
            if (confirmPay != 'y')
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nPayment cancelled.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            // Deduct balance and update customer file
            var customerLines = File.ReadAllLines(FilePaths.CustomersFile).ToList();
            for (int i = 0; i < customerLines.Count; i++)
            {
                var cd = customerLines[i].Split('|');
                if (cd.Length >= 7 && cd[1].Equals(Functions.CurrentCustomerUsername, StringComparison.OrdinalIgnoreCase))
                {
                    if (!double.TryParse(cd[6], out double cb)) cb = 0;
                    cb -= totalDue;
                    if (cb < 0) cb = 0; // safeguard
                    cd[6] = cb.ToString("F2");
                    customerLines[i] = string.Join("|", cd);
                    break;
                }
            }
            File.WriteAllLines(FilePaths.CustomersFile, customerLines);

            // Update orders status to Paid in the orders file
            for (int i = 0; i < selectedIndices.Count; i++)
            {
                var arr = pendingOrders[selectedIndices[i]];
                string orderId = arr[0];
                // find order line in allOrders by orderId (index 0)
                for (int j = 0; j < allOrders.Count; j++)
                {
                    var od = allOrders[j].Split('|');
                    if (od.Length >= 1 && od[0] == orderId)
                    {
                        if (od.Length >= 9)
                        {
                            od[8] = "Paid";
                            allOrders[j] = string.Join("|", od);
                        }
                        break;
                    }
                }
            }

            File.WriteAllLines(FilePaths.OrdersFile, allOrders);

            // Update branch total sales for each affected branch
            if (branchTotals.Count > 0 && File.Exists(FilePaths.BranchesFile))
            {
                var branchLines = File.ReadAllLines(FilePaths.BranchesFile).ToList();
                for (int i = 0; i < branchLines.Count; i++)
                {
                    var parts = branchLines[i].Split(',');
                    if (parts.Length >= 3)
                    {
                        string branchName = parts[0].Trim();
                        if (branchTotals.TryGetValue(branchName, out double addAmount))
                        {
                            if (!double.TryParse(parts[2], out double currentSales)) currentSales = 0;
                            currentSales += addAmount;
                            parts[2] = currentSales.ToString("F2");
                            branchLines[i] = string.Join(",", parts);
                        }
                    }
                }
                File.WriteAllLines(FilePaths.BranchesFile, branchLines);
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✅ Payment successful. Selected orders marked as PAID.");
            // show updated balance
            double updatedBalance = 0;
            var custs = File.ReadAllLines(FilePaths.CustomersFile);
            foreach (var line in custs)
            {
                var cd = line.Split('|');
                if (cd.Length >= 7 && cd[1].Equals(Functions.CurrentCustomerUsername, StringComparison.OrdinalIgnoreCase))
                {
                    double.TryParse(cd[6], out updatedBalance);
                    break;
                }
            }
            Console.WriteLine($"New Balance: ₱{updatedBalance:F2}");
            Console.ResetColor();
            Thread.Sleep(1400);
        }

        public static void ViewOrders()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n--- YOUR ORDERS ---\n");

            if (string.IsNullOrEmpty(Functions.CurrentCustomerUsername))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You must be logged in to view your orders.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            if (!File.Exists(FilePaths.OrdersFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No orders found.\n");
                Console.ResetColor();
                return;
            }

            var orders = File.ReadAllLines(FilePaths.OrdersFile)
                             .Where(o => o.Contains(Functions.CurrentCustomerUsername))
                             .ToList();

            if (orders.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("You have no active orders.\n");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------");
            Console.WriteLine($" {"Order ID",-10} | {"Branch",-10} | {"Product",-25} | {"Qty",-5} | {"Price",-10} | {"Total",-10} | {"Status",-10} | {"Date",-20}");
            Console.WriteLine("--------------------------------------------------------------------------------------------------------------");
            Console.ResetColor();

            foreach (var order in orders)
            {
                var data = order.Split('|');
                if (data.Length >= 10)
                {
                    Console.WriteLine($" {data[0],-10} | {data[2],-10} | {data[3],-25} | {data[4],-5} | ₱{data[5],-9} | ₱{data[6],-9} | {data[8],-10} | {data[9],-20}");
                }
            }

            Console.WriteLine("--------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }



        public static void CheckAccount_Info()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n--- ACCOUNT INFORMATION ---\n");

            if (string.IsNullOrEmpty(Functions.CurrentCustomerUsername))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You must be logged in to view account information.\n");
                Console.ResetColor();
                return;
            }

            if (!File.Exists(FilePaths.CustomersFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Customer records not found.\n");
                Console.ResetColor();
                return;
            }

            string[] customers = File.ReadAllLines(FilePaths.CustomersFile);
            bool found = false;

            foreach (string line in customers)
            {
                string[] data = line.Split('|');
                if (data.Length >= 7 && data[1].Equals(Functions.CurrentCustomerUsername, StringComparison.OrdinalIgnoreCase))
                {
                    found = true;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"Name: {data[0]}");
                    Console.WriteLine($"Username: {data[1]}");
                    Console.WriteLine($"Contact Number: {data[3]}");
                    Console.WriteLine($"Number of Orders: {data[4]}");
                    Console.WriteLine($"Address: {data[5]}");
                    Console.WriteLine($"Balance: ₱{data[6]}");
                    Console.ResetColor();
                    break;
                }
            }

            if (!found)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Account not found.\n");
                Console.ResetColor();
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
            Console.Clear();
        }

       

        public static void CancelOrder()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n--- CANCEL ORDER ---\n");

            if (string.IsNullOrEmpty(Functions.CurrentCustomerUsername))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You must be logged in to cancel an order.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            if (!File.Exists(FilePaths.OrdersFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No orders found.\n");
                Console.ResetColor();
                return;
            }

            var allOrders = File.ReadAllLines(FilePaths.OrdersFile).ToList();
            var userOrders = allOrders.Where(o => o.Contains(Functions.CurrentCustomerUsername)).ToList();

            if (userOrders.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("You have no active orders to cancel.\n");
                Console.ResetColor();
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("--------------------------------------------------------------------------------------------------");
            Console.WriteLine($" {"No",-3} | {"Order ID",-10} | {"Branch",-10} | {"Product",-25} | {"Qty",-5} | {"Total",-10} | {"Status",-10}");
            Console.WriteLine("--------------------------------------------------------------------------------------------------");
            Console.ResetColor();

            for (int i = 0; i < userOrders.Count; i++)
            {
                var data = userOrders[i].Split('|');
                if (data.Length >= 10)
                {
                    Console.WriteLine($" [{i + 1,-2}] | {data[0],-10} | {data[2],-10} | {data[3],-25} | {data[4],-5} | ₱{data[6],-9} | {data[8],-10}");
                }
            }

            Console.WriteLine("--------------------------------------------------------------------------------------------------");
            Console.Write("\nEnter the number of the order to cancel: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > userOrders.Count)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid choice.\n");
                Console.ResetColor();
                return;
            }

            string orderToRemove = userOrders[choice - 1];
            var orderData = orderToRemove.Split('|');

            // Restore stock in the correct branch
            string branchPath = GetBranchInventoryPath(orderData[2]);
            if (File.Exists(branchPath))
            {
                var inventory = File.ReadAllLines(branchPath).ToList();
                for (int i = 0; i < inventory.Count; i++)
                {
                    var item = inventory[i].Split(',');
                    if (orderData[3].Contains(item[0])) // brand name match
                    {
                        if (int.TryParse(item[3], out int currentStock) && int.TryParse(orderData[4], out int orderedQty))
                        {
                            item[3] = (currentStock + orderedQty).ToString();
                            inventory[i] = string.Join(",", item);
                            break;
                        }
                    }
                }
                File.WriteAllLines(branchPath, inventory);
            }

            // Remove order from file
            allOrders.Remove(orderToRemove);
            File.WriteAllLines(FilePaths.OrdersFile, allOrders);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✅ Order successfully cancelled and removed.");
            Console.ResetColor();
            Thread.Sleep(1500);
        }


        private static string GetBranchInventoryPath(string branchName)
        {
            string branchDir = Path.Combine(FilePaths.BaseDir, "BranchInventories");
            Directory.CreateDirectory(branchDir);
            return Path.Combine(branchDir, $"{branchName}_inventory.txt");
        }

        public static void ViewReceipt()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n--- VIEW RECEIPT ---\n");

            if (string.IsNullOrEmpty(Functions.CurrentCustomerUsername))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You must be logged in to view receipts.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            if (!File.Exists(FilePaths.OrdersFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No orders found.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            var eligibleOrders = File.ReadAllLines(FilePaths.OrdersFile)
                .Select(o => o.Split('|'))
                .Where(p => p.Length >= 10 && p[1].Equals(Functions.CurrentCustomerUsername, StringComparison.OrdinalIgnoreCase)
                            && (p[8].Equals("Ready to Deliver", StringComparison.OrdinalIgnoreCase) || p[8].Equals("Delivered", StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (eligibleOrders.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("You have no receipts yet. Only orders with status 'Ready to Deliver' or 'Delivered' have receipts.");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }

            // Display a neat list of eligible orders
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine($" {"No.",-4} | {"Order ID",-10} | {"Branch",-10} | {"Product",-25} | {"Qty",-5} | {"Total",-10} | {"Status",-15} | {"Date",-20}");
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------------------------");
            Console.ResetColor();

            for (int i = 0; i < eligibleOrders.Count; i++)
            {
                var p = eligibleOrders[i];
                Console.WriteLine($" [{i + 1,-3}] | {p[0],-10} | {p[2],-10} | {p[3],-25} | {p[4],-5} | ₱{p[6],-9} | {p[8],-15} | {p[9],-20}");
            }

            Console.WriteLine("-------------------------------------------------------------------------------------------------------------------------------");

            Console.Write("\nEnter the number of the order to view receipt (or 'q' to cancel): ");
            string input = Console.ReadLine()?.Trim().ToLower();
            if (input == "q") return;

            if (!int.TryParse(input, out int choice) || choice < 1 || choice > eligibleOrders.Count)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid selection.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            var order = eligibleOrders[choice - 1];

            // Print receipt with animation
            Console.Clear();
            Functions.WelcomeMessage();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n===== RECEIPT =====\n");
            Console.ResetColor();

            Console.WriteLine($"Order ID  : {order[0]}");
            Console.WriteLine($"Customer  : {order[1]}");
            Console.WriteLine($"Branch    : {order[2]}");
            Console.WriteLine($"Product   : {order[3]}");
            Console.WriteLine($"Quantity  : {order[4]}");
            Console.WriteLine($"Price/unit: ₱{order[5]}");
            Console.WriteLine($"Total     : ₱{order[6]}");
            Console.WriteLine($"Address   : {order[7]}");
            Console.WriteLine($"Status    : {order[8]}");
            Console.WriteLine($"Date      : {order[9]}");

            // Animated thank you message
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nThank you for your order! We appreciate your business.");
            Console.ResetColor();

            Console.WriteLine("\nPress any key to return to main menu...");
            Console.ReadKey(true);
        }

        // ======================= CHANGE CUSTOMER PASSWORD =======================
        public static void ChangeCustomerPassword()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n=== CHANGE CUSTOMER PASSWORD ===\n");

            if (string.IsNullOrEmpty(Functions.CurrentCustomerUsername))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You must be logged in to change your password.");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }

            if (!File.Exists(FilePaths.CustomersFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No customer accounts found!");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }

            var lines = File.ReadAllLines(FilePaths.CustomersFile).ToList();
            int foundIndex = -1;
            string[] userData = null;

            for (int i = 0; i < lines.Count; i++)
            {
                var parts = lines[i].Split('|');
                if (parts.Length >= 3 && parts[1].Equals(Functions.CurrentCustomerUsername, StringComparison.OrdinalIgnoreCase))
                {
                    foundIndex = i;
                    userData = parts;
                    break;
                }
            }

            if (foundIndex == -1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Customer record not found!");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }

            // Ask for current password
            Console.Write("Enter your current password: ");
            string current = Functions.GetHiddenPassword();
            // Compare trimmed values to avoid accidental whitespace mismatches
            if (!string.Equals(userData[2]?.Trim(), current?.Trim(), StringComparison.Ordinal))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nIncorrect password!");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }

            // Enter new password
            string newPass;
            while (true)
            {
                Console.Write("\nEnter new password: ");
                newPass = Functions.GetHiddenPassword();

                if (string.IsNullOrWhiteSpace(newPass))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Password cannot be empty!");
                    Console.ResetColor();
                    Thread.Sleep(1200);
                    Functions.DeleteConsoleLines(3);
                    continue;
                }

                if (!Functions.IsStrongPassword(newPass))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Weak password! Must contain at least 1 uppercase letter and 1 number.");
                    Console.ResetColor();
                    Thread.Sleep(1500);
                    Functions.DeleteConsoleLines(3);
                    continue;
                }

                Console.Write("Re-enter new password for confirmation: ");
                string confirm = Functions.GetHiddenPassword();

                if (newPass != confirm)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Passwords do not match! Try again.");
                    Console.ResetColor();
                    Thread.Sleep(1500);
                    Functions.DeleteConsoleLines(4);
                    continue;
                }

                break;
            }

            // Save new password
            userData[2] = newPass;
            lines[foundIndex] = string.Join("|", userData);
            File.WriteAllLines(FilePaths.CustomersFile, lines);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nPassword changed successfully!");
            Console.ResetColor();
            Thread.Sleep(1500);
        }

    }
}