using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using Final_Project_Classes;
namespace EmployeeClass
{
    public class Employee : Users_Info
    {
        public string Role { get; set; }  // Inventory, Payment, Delivery
        public string Branch { get; set; }

        public Employee(string name, string username, string password, string contact, string role, string branch)
            : base(name, username, password, contact)
        {
            Role = role;
            Branch = branch;
        }

        // ------------------ LOGIN ------------------
        public static char Login()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n=== EMPLOYEE LOGIN ===");
            Console.ResetColor();

            Console.Write("\nEnter Username: ");
            string username = Console.ReadLine();

            Console.Write("Enter Password: ");
            string password = Functions.GetHiddenPassword(); // uses your function for hidden password

            string path = FilePaths.EmployeePath;
            if (!File.Exists(path))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nNo employee records found!");
                Console.ResetColor();
                Thread.Sleep(1200);
                return 'b';
            }

            string[] lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 6)
                {
                    string fileUsername = parts[1];
                    string filePassword = parts[2];
                    string role = parts[4];
                    string branch = parts[5];

                    if (fileUsername.Equals(username, StringComparison.OrdinalIgnoreCase) && filePassword == password)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nLogin successful!");
                        Console.ResetColor();
                        Thread.Sleep(800);

                        // Save logged-in employee info globally
                        Functions.CurrentEmployeeUsername = fileUsername;
                        Functions.CurrentEmployeeRole = role;
                        Functions.CurrentEmployeeBranch = branch;

                        return 'a';
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid username or password.");
            Console.ResetColor();
            Thread.Sleep(1200);
            return 'b';
        }

        public static void ForgotPassword()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n=== EMPLOYEE PASSWORD RECOVERY ===\n");

            if (!File.Exists(FilePaths.EmployeePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No employee records found!");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }

            // ========== Step 1: Enter Username ==========
            Console.Write("Enter your username: ");
            string username = Console.ReadLine();

            var lines = File.ReadAllLines(FilePaths.EmployeePath).ToList();
            int foundIndex = -1;
            string[] userData = null;

            // FORMAT: name,username,password,contact,role,branch
            for (int i = 0; i < lines.Count; i++)
            {
                string[] parts = lines[i].Split(',');
                if (parts.Length >= 6 &&
                    parts[1].Equals(username, StringComparison.OrdinalIgnoreCase))
                {
                    foundIndex = i;
                    userData = parts;
                    break;
                }
            }

            if (foundIndex == -1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nUsername not found!");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }

            // ========== Step 2: Confirm Assigned Branch ==========
            string assignedBranch = userData[5];
            Console.WriteLine($"\nYour assigned branch: {assignedBranch}");
            Console.Write("Is this correct? (y/n): ");
            char branchConfirm = char.ToLower(Console.ReadKey(true).KeyChar);

            if (branchConfirm != 'y')
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nBranch confirmation failed. Cannot reset password.");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }
            // ========== Step 3: Verify Contact Number ==========
            Functions.DeleteConsoleLines(1);
            Console.Write("\nEnter your registered contact number: ");
            string contactInput = Console.ReadLine();
            if (contactInput != userData[3])
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nContact number does not match our records!");
                Console.ResetColor();
                Thread.Sleep(1200);
                return;
            }

            // ========== Step 4: Create New Password ==========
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

            // ========== Step 5: Save New Password ==========
            userData[2] = newPassword; // update password in array
            lines[foundIndex] = string.Join(",", userData);
            File.WriteAllLines(FilePaths.EmployeePath, lines);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nPassword updated successfully!");
            Console.ResetColor();
            Thread.Sleep(1500);
        }




        // ------------------ MENUS ------------------
        // these are static so Program can call them without instances
        public static void PaymentMenu()
        {
            while (true)
            {
                Console.Clear();
                Functions.WelcomeMessage();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n=== TAKE ORDERS / PAYMENT MENU ===");
                Console.ResetColor();

                Console.WriteLine("[1] View All Customer Orders");
                Console.WriteLine("[2] Process Payment (Generate Receipt)");
                Console.WriteLine("[3] Back / Log Out");

                Console.Write("\nEnter choice: ");
                char choice = char.ToLower(Console.ReadKey(true).KeyChar);

                switch (choice)
                {
         
                    case '1': 
                        Console.Clear();
                        ViewAllOrders();
                        break;
                    case '2':
                        Console.Clear();
                        ProcessPayment();
                        break;
                    case '3':
                    case 'q':
                        Console.Clear();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid choice!");
                        Console.ResetColor();
                        Thread.Sleep(800);
                        break;
                }
            }
        }

        public static void DeliveryMenu()
        {
            string employeeBranch = Functions.CurrentEmployeeBranch;

            while (true)
            {
                Console.Clear();
                Functions.WelcomeMessage();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n=== DELIVERY MENU ({employeeBranch.ToUpper()} BRANCH) ===");
                Console.ResetColor();

                Console.WriteLine("[1] View Ready-to-Deliver Orders");
                Console.WriteLine("[2] Mark Order(s) as Delivered");
                Console.WriteLine("[3] Back / Log Out");

                Console.Write("\nEnter choice: ");
                char choice = char.ToLower(Console.ReadKey(true).KeyChar);

                switch (choice)
                {
                    case '1':
                        Console.Clear();
                        ViewReadytoDeliverOrders(employeeBranch);
                        break;
                    case '2':
                        Console.Clear();
                        MarkAsDelivered(employeeBranch);
                        break;
                    case '3':
                    case 'q':
                        Console.Clear();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid choice!");
                        Console.ResetColor();
                        Thread.Sleep(800);
                        break;
                }
            }
        }


        public static void InventoryMenu()
        {
            string branch = Functions.CurrentEmployeeBranch;

            while (true)
            {
                Console.Clear();
                Functions.WelcomeMessage();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n=== INVENTORY MENU ({branch.ToUpper()} BRANCH) ===");
                Console.ResetColor();

                Console.WriteLine("[1] Add Stock");
                Console.WriteLine("[2] View Current Stock");
                Console.WriteLine("[3] Back / Log Out");

                Console.Write("\nEnter choice: ");
                char choice = char.ToLower(Console.ReadKey(true).KeyChar);

                switch (choice)
                {
                    case '1':
                        AddStockByBranch();
                        break;
                    case '2':
                        ViewBranchStock();
                        break;
                    case '3':
                    case 'q':
                        Console.Clear();
                        return;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid choice!");
                        Console.ResetColor();
                        Thread.Sleep(800);
                        break;
                }
            }
        }

        public static void BranchManagerMenu()
        {
            string branch = Functions.CurrentEmployeeBranch;

            while (true)
            {
                Console.Clear();
                Functions.WelcomeMessage();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n=== BRANCH MANAGER MENU ({branch.ToUpper()} BRANCH) ===");
                Console.ResetColor();

                Console.WriteLine("[1] Add Item");
                Console.WriteLine("[2] Remove Item");
                Console.WriteLine("[3] View Items");
                Console.WriteLine("[4] View Employees");
                Console.WriteLine("[5] View Total Sales");
                Console.WriteLine("[6] Logout");

                Console.Write("\nEnter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddItem(branch);
                        break;

                    case "2":
                        RemoveItem(branch);
                        break;

                    case "3":
                        ViewItems(branch);
                        break;

                    case "4":
                        ViewEmployeesInBranch();
                        break;

                    case "5":
                        ViewBranchSales();
                        break;

                    case "6":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nLogging out...");
                        Console.ResetColor();
                        Thread.Sleep(1000);
                        return;

                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice. Try again.");
                        Console.ResetColor();
                        Thread.Sleep(1000);
                        break;
                }
            }
        }



        private static void AddStockByBranch()
        {   
            string branch = Functions.CurrentEmployeeBranch;
            string path = GetBranchInventoryPath(branch);

            if (!File.Exists(path))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllText(path, "");
            }

            Console.Clear();
            Functions.WelcomeMessage();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n--- ADD STOCK ({branch.ToUpper()} BRANCH) ---\n");
            Console.ResetColor();

            var lines = File.Exists(path) ? File.ReadAllLines(path).ToList() : new List<string>();

            if (lines.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"No existing items found for {branch} branch.");
                Console.Write("Would you like to add a new item? (y/n): ");
                char opt = char.ToLower(Console.ReadKey(true).KeyChar);
                if (opt != 'y') return;

                Console.Write("\nEnter Brand name: ");
                string brand = Console.ReadLine();

                Console.Write("Enter Volume (e.g. 5L): ");
                string volume = Console.ReadLine();

                Console.Write("Enter Price per unit: ");
                if (!double.TryParse(Console.ReadLine(), out double price))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid price.");
                    Console.ResetColor();
                    Thread.Sleep(1000);
                    return;
                }

                Console.Write("Enter quantity to add: ");
                if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid quantity.");
                    Console.ResetColor();
                    Thread.Sleep(1000);
                    return;
                }

                lines.Add($"{brand},{volume},{price:F2},{qty}");
                File.WriteAllLines(path, lines);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nItem added successfully!");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            Console.WriteLine("Available Items:");
            for (int i = 0; i < lines.Count; i++)
            {
                string[] data = lines[i].Split(',');
                Console.WriteLine($"[{i + 1}] {data[0]} ({data[1]}) - ₱{data[2]} | Stock: {data[3]}");
            }

            Console.Write("\nEnter item number to add stock: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= lines.Count)
            {
                string[] data = lines[choice - 1].Split(',');

                Console.Write($"Enter number of stocks to add for {data[0]} ({data[1]}): ");
                if (int.TryParse(Console.ReadLine(), out int addStock) && addStock > 0)
                {
                    data[3] = (int.Parse(data[3]) + addStock).ToString();
                    lines[choice - 1] = string.Join(",", data);
                    File.WriteAllLines(path, lines);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\nSuccessfully added {addStock} stocks to {data[0]} ({data[1]}).");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid stock amount!");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid item number!");
                Console.ResetColor();
            }

            Thread.Sleep(2000);
        }

        private static void ViewBranchStock()
        {
            string branch = Functions.CurrentEmployeeBranch;
            string path = GetBranchInventoryPath(branch);

            Console.Clear();
            Functions.WelcomeMessage();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n--- STOCK INVENTORY ({branch.ToUpper()} BRANCH) ---\n");
            Console.ResetColor();

            if (!File.Exists(path) || File.ReadAllLines(path).Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"No items found for {branch} branch.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            var lines = File.ReadAllLines(path);
            foreach (string line in lines)
            {
                string[] data = line.Split(',');
                if (data.Length == 4)
                    Console.WriteLine($"Brand: {data[0]} | Volume: {data[1]} | Price: ₱{data[2]} | Stock: {data[3]}");
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey(true);
        }


        // ------------------ PAYMENT & DELIVERY HELPERS ------------------
        private static void ViewAllOrders()
        {
            if (!File.Exists(FilePaths.OrdersFile))
            {
                Console.WriteLine("No orders found.");
                Thread.Sleep(1000);
                return;
            }

            string employeeBranch = Functions.CurrentEmployeeBranch;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n--- ALL ORDERS FROM {employeeBranch.ToUpper()} BRANCH ---\n");
            Console.ResetColor();

            var lines = File.ReadAllLines(FilePaths.OrdersFile);
            bool any = false;
            for (int i = 0; i < lines.Length; i++)
            {
                var parts = lines[i].Split('|');
                if (parts.Length >= 10 && parts[2].Equals(employeeBranch, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"[{i + 1}] OrderID: {parts[0]} | Customer: {parts[1]} | Product: {parts[3]} | Qty: {parts[4]} | Total: ₱{parts[6]} | Status: {parts[8]}");
                    any = true;
                }
            }

            if (!any)
            {
                Console.WriteLine("No orders found for your branch.");
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey(true);
        }



        // Process payment: previously deducted balance and marked Paid.
        // Now it will take already-PAID orders, generate a receipt with a small animation,
        // and mark the order as "Ready to Deliver".
        private static void ProcessPayment()
        {
            if (!File.Exists(FilePaths.OrdersFile))
            {
                Console.WriteLine("No orders found to process.");
                Thread.Sleep(1000);
                return;
            }

            string employeeBranch = Functions.CurrentEmployeeBranch;
            var orders = File.ReadAllLines(FilePaths.OrdersFile).ToList();
            var paidOrders = orders
                .Select((line, index) => new { line, index })
                .Where(o =>
                {
                    var p = o.line.Split('|');
                    return p.Length >= 10 && p[2].Equals(employeeBranch, StringComparison.OrdinalIgnoreCase) &&
                           p[8].Equals("Paid", StringComparison.OrdinalIgnoreCase);
                })
                .ToList();

            if (paidOrders.Count == 0)
            {
                Console.WriteLine($"No paid orders found for branch {employeeBranch}.");
                Thread.Sleep(1000);
                return;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\nPaid Orders for {employeeBranch} Branch:\n");
            Console.ResetColor();

            for (int i = 0; i < paidOrders.Count; i++)
            {
                var parts = paidOrders[i].line.Split('|');
                Console.WriteLine($"[{i + 1}] {parts[1]} - {parts[3]} x{parts[4]} - ₱{parts[6]} (Status: {parts[8]})");
            }

            Console.Write("\nEnter order number to process (or 'a' to process all): ");
            string choice = Console.ReadLine();

            List<int> toProcess = new List<int>();
            if (choice.Trim().ToLower() == "a")
            {
                toProcess = Enumerable.Range(0, paidOrders.Count).ToList();
            }
            else
            {
                if (!int.TryParse(choice, out int sel) || sel < 1 || sel > paidOrders.Count)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid order number.");
                    Console.ResetColor();
                    Thread.Sleep(1000);
                    return;
                }
                toProcess.Add(sel - 1);
            }

            foreach (var idx in toProcess)
            {
                var selOrder = paidOrders[idx];
                var parts = selOrder.line.Split('|');

                // Receipt animation
                Console.Clear();
                Functions.WelcomeMessage();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nProcessing Order and Generating Receipt...");
                Console.ResetColor();

                // simple loading animation
                for (int i = 0; i < 3; i++)
                {
                    Console.Write(".");
                    Thread.Sleep(400);
                }
                Console.WriteLine("\n");

                // Print a stylized receipt with slight typing animation
                string[] receiptLines = new string[]
                {
                    "╔════════════════ RECEIPT ════════════════╗",
                    $" Order ID: {parts[0]}",
                    $" Customer : {parts[1]}",
                    $" Branch   : {parts[2]}",
                    $" Product  : {parts[3]}",
                    $" Quantity : {parts[4]}",
                    $" Total    : ₱{parts[6]}",
                    $" Address  : {parts[7]}",
                    $" Date     : {parts[9]}",
                    "╚════════════════════════════════════════╝"
                };

                foreach (var line in receiptLines)
                {
                    foreach (char ch in line)
                    {
                        Console.Write(ch);
                        Thread.Sleep(6);
                    }
                    Console.WriteLine();
                    Thread.Sleep(120);
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey(true);

                // Update status to Ready to Deliver
                parts[8] = "Ready to Deliver";
                orders[selOrder.index] = string.Join("|", parts);
                File.WriteAllLines(FilePaths.OrdersFile, orders);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✅ Order marked as READY TO DELIVER.");
                Console.ResetColor();
                Thread.Sleep(1200);
            }
        }

        private static void ViewReadytoDeliverOrders(string employeeBranch)
        {
            if (!File.Exists(FilePaths.OrdersFile))
            {
                Console.WriteLine("No orders found.");
                Thread.Sleep(1000);
                return;
            }

            var lines = File.ReadAllLines(FilePaths.OrdersFile);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n--- READY TO DELIVER ORDERS ({employeeBranch.ToUpper()} BRANCH) ---\n");
            Console.ResetColor();

            bool any = false;
            for (int i = 0; i < lines.Length; i++)
            {
                var parts = lines[i].Split('|');
                if (parts.Length >= 10 &&
                    parts[2].Equals(employeeBranch, StringComparison.OrdinalIgnoreCase) &&
                    parts[8].Equals("Ready to Deliver", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"[{i + 1}] OrderID: {parts[0]} | Customer: {parts[1]} | Product: {parts[3]} | Qty: {parts[4]} | Total: ₱{parts[6]} | Status: {parts[8]}");
                    any = true;
                }
            }

            if (!any)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No ready-to-deliver orders found for your branch.");
                Console.ResetColor();
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey(true);
        }

        private static void MarkAsDelivered(string employeeBranch)
        {
            if (!File.Exists(FilePaths.OrdersFile))
            {
                Console.WriteLine("No orders found.");
                Thread.Sleep(1000);
                return;
            }

            var orders = File.ReadAllLines(FilePaths.OrdersFile).ToList();
            var readyOrders = orders
                .Select((line, index) => new { line, index })
                .Where(o =>
                {
                    var p = o.line.Split('|');
                    return p.Length >= 10 && p[2].Equals(employeeBranch, StringComparison.OrdinalIgnoreCase) &&
                           p[8].Equals("Ready to Deliver", StringComparison.OrdinalIgnoreCase);
                })
                .ToList();

            if (readyOrders.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\nNo ready-to-deliver orders found for {employeeBranch} branch.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n--- READY TO DELIVER ORDERS ({employeeBranch.ToUpper()} BRANCH) ---\n");
            Console.ResetColor();

            for (int i = 0; i < readyOrders.Count; i++)
            {
                var p = readyOrders[i].line.Split('|');
                Console.WriteLine($"[{i + 1}] OrderID: {p[0]} | Customer: {p[1]} | Product: {p[3]} | Qty: {p[4]} | Total: ₱{p[6]} | Status: {p[8]}");
            }

            Console.Write("\nEnter the numbers of the orders to mark as delivered (comma-separated), or 'a' to mark all: ");
            string input = Console.ReadLine()?.Trim().ToLower();

            List<int> selectedIndices = new List<int>();

            if (input == "a")
            {
                selectedIndices = Enumerable.Range(0, readyOrders.Count).ToList();
            }
            else
            {
                var parts = input.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in parts)
                {
                    if (int.TryParse(part, out int idx) && idx >= 1 && idx <= readyOrders.Count)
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
                Console.WriteLine("\nNo valid orders selected.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return;
            }

            foreach (var si in selectedIndices)
            {
                var sel = readyOrders[si];
                var parts = sel.line.Split('|');
                parts[8] = "Delivered";
                orders[sel.index] = string.Join("|", parts);
            }

            File.WriteAllLines(FilePaths.OrdersFile, orders);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✅ Selected orders marked as Delivered.");
            Console.ResetColor();
            Thread.Sleep(1200);
        }


        private static void AddItem(string branch)
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine($"\n=== ADD NEW WATER ITEM ({branch.ToUpper()} BRANCH) ===");

            string path = GetBranchInventoryPath(branch);

            Console.Write("\nEnter Brand Name: ");
            string brand = Console.ReadLine();

            Console.Write("Enter Volume (e.g. 350ml, 1L, 5 Gallons): ");
            string volume = Console.ReadLine();

            double price;
            while (true)
            {
                Console.Write("Enter Price (₱): ");
                if (double.TryParse(Console.ReadLine(), out price) && price > 0)
                    break;

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid price. Please enter a valid number.");
                Console.ResetColor();
                Thread.Sleep(1500);
                Functions.DeleteConsoleLines(3);
            }

            int stock;
            while (true)
            {
                Console.Write("Enter Available Stock: ");
                if (int.TryParse(Console.ReadLine(), out stock) && stock >= 0)
                    break;

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid stock. Please enter a whole number.");
                Console.ResetColor();
                Thread.Sleep(1500);
                Functions.DeleteConsoleLines(3);
            }

            using (StreamWriter sw = new StreamWriter(path, true))
            {
                sw.WriteLine($"{brand},{volume},{price},{stock}");
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nWater item '{brand} ({volume})' added successfully to branch '{branch}'!");
            Console.ResetColor();
            Thread.Sleep(2000);
        }

        public static void ViewEmployeesInBranch()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n=== EMPLOYEES IN THIS BRANCH ===\n");

            string branch = Functions.CurrentEmployeeBranch;
            if (!File.Exists(FilePaths.EmployeePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No employee records found.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            var lines = File.ReadAllLines(FilePaths.EmployeePath);
            bool found = false;

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length < 6) continue;

                string empName = parts[0];
                string empUser = parts[1];
                string empRole = parts[4];
                string empBranch = parts[5];

                if (empBranch.Equals(branch, StringComparison.OrdinalIgnoreCase))
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"👤 {empName} ({empRole}) - @{empUser}");
                    Console.ResetColor();
                    found = true;
                }
            }

            if (!found)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"No employees found in branch '{branch}'.");
                Console.ResetColor();
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        public static void ViewBranchSales()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n=== BRANCH SALES SUMMARY ===\n");

            string branch = Functions.CurrentEmployeeBranch;
            if (!File.Exists(FilePaths.OrdersFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No orders found.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            var lines = File.ReadAllLines(FilePaths.OrdersFile);
            double totalSales = 0;
            int totalOrders = 0;

            foreach (var line in lines)
            {
                // FIX: Split by | instead of ,
                var parts = line.Split('|');
                if (parts.Length >= 10)
                {
                    string orderBranch = parts[2];
                    string status = parts[8];

                    // Count Paid or Delivered orders as sales
                    if (orderBranch.Equals(branch, StringComparison.OrdinalIgnoreCase) &&
                        (status.Equals("Paid", StringComparison.OrdinalIgnoreCase) ||
                         status.Equals("Delivered", StringComparison.OrdinalIgnoreCase)))
                    {
                        if (double.TryParse(parts[6], out double price))
                        {
                            totalSales += price;
                            totalOrders++;
                        }
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Branch: {branch}");
            Console.WriteLine($"Total Completed Orders: {totalOrders}");
            Console.WriteLine($"Total Sales: ₱{totalSales:N2}");
            Console.ResetColor();

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }



        private static void ViewItems(string branch)
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine($"\n=== VIEW WATER ITEMS ({branch.ToUpper()} BRANCH) ===");

            string path = GetBranchInventoryPath(branch);

            if (!File.Exists(path) || File.ReadAllLines(path).Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nNo items found for branch '{branch}'.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            string[] lines = File.ReadAllLines(path);
            Console.ForegroundColor = ConsoleColor.Cyan;
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(',');
                if (parts.Length >= 4)
                {
                    Console.WriteLine($"[{i + 1}] Brand: {parts[0]} | Volume: {parts[1]} | Price: ₱{parts[2]} | Stock: {parts[3]}");
                }
            }
            Console.ResetColor();
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        private static void RemoveItem(string branch)
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine($"\n--- REMOVE WATER ITEM ({branch.ToUpper()} BRANCH) ---");

            string path = GetBranchInventoryPath(branch);

            if (!File.Exists(path) || File.ReadAllLines(path).Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nNo items exist for branch '{branch}'.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            string[] lines = File.ReadAllLines(path);

            Console.WriteLine("Available Items:");
            for (int i = 0; i < lines.Length; i++)
            {
                string[] data = lines[i].Split(',');
                Console.WriteLine($"[{i + 1}] {data[0]} ({data[1]}) - ₱{data[2]} | Stock: {data[3]}");
            }

            Console.Write("\nEnter the number of the item to remove: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= lines.Length)
            {
                string removedItem = lines[choice - 1];
                var updatedLines = new List<string>(lines);
                updatedLines.RemoveAt(choice - 1);
                File.WriteAllLines(path, updatedLines);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nRemoved '{removedItem.Split(',')[0]} ({removedItem.Split(',')[1]})' from branch '{branch}'.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInvalid selection!");
            }

            Console.ResetColor();
            Thread.Sleep(2000);
        }

        private static string GetBranchInventoryPath(string branch)
        {
            // Ensure the main branch inventory folder exists
            Directory.CreateDirectory(FilePaths.BaseInventoryFolder);

            // Each branch has its own inventory file, named like "MainBranch_Inventory.txt"
            string branchFile = $"{branch}_Inventory.txt";

            // Combine into full path
            string fullPath = Path.Combine(FilePaths.BaseInventoryFolder, branchFile);

            return fullPath;
        }


    } // class
} // namespace