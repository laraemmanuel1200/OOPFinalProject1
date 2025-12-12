using Final_Project_Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeClass;

namespace AdminClass
{
    public class Admin : Users_Info
    {
        public Admin(string name, string username, string password, string contact)
            : base(name, username, password, contact)
        {
        }

        public static char Login()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n=== ADMIN LOGIN ===");
            Console.ResetColor();

            Console.Write("\nEnter Username: ");
            string username = Console.ReadLine();

            Console.Write("Enter Password: ");
            string password = Functions.GetHiddenPassword();

            if (!File.Exists(FilePaths.AdminPath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nNo admin accounts found.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return 'b';
            }

            var lines = File.ReadAllLines(FilePaths.AdminPath);
            foreach (var line in lines)
            {
                var data = line.Split(',');
                if (data.Length >= 3 &&
                    data[1].Equals(username, StringComparison.OrdinalIgnoreCase) &&
                    data[2] == password)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nLogin successful!");
                    Console.ResetColor();
                    Thread.Sleep(1000);
                    return 'a';
                }
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nInvalid credentials.");
            Console.ResetColor();
            Thread.Sleep(1500);
            return 'b';
        }

        // ======================= FORGOT PASSWORD (ADMIN) =======================
        public static void ForgotPassword()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n--- ADMIN PASSWORD RECOVERY ---\n");

            if (!File.Exists(FilePaths.AdminPath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No admin accounts found!");
                Console.ResetColor();
                Thread.Sleep(1500);
                Console.Clear();
                return;
            }

            Console.Write("Enter your username: ");
            string username = Console.ReadLine();

            string[] lines = File.ReadAllLines(FilePaths.AdminPath);
            int foundIndex = -1;
            string[] userData = null;

            // Find username
            for (int i = 0; i < lines.Length; i++)
            {
                string[] data = lines[i].Split(',');
                if (data.Length >= 4 &&
                    data[1].Equals(username, StringComparison.OrdinalIgnoreCase))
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
                Thread.Sleep(1500);
                Console.Clear();
                return;
            }

            // Verify contact number
            Console.Write("\nEnter your registered contact number: ");
            string contactInput = Console.ReadLine();

            if (contactInput != userData[3])
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nContact number does not match our records!");
                Console.ResetColor();
                Thread.Sleep(1500);
                Console.Clear();
                return;
            }

            // INPUT NEW PASSWORD (HIDDEN)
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

            // SAVE NEW PASSWORD
            userData[2] = newPassword;
            lines[foundIndex] = string.Join(",", userData);
            File.WriteAllLines(FilePaths.AdminPath, lines);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nPassword successfully reset!");
            Console.ResetColor();
            Thread.Sleep(1500);
        }




        // ======================= BRANCH MANAGEMENT =======================
        public static void AddBranch()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n=== ADD NEW BRANCH ===");

            Console.Write("Branch Name: ");
            string name = Console.ReadLine();

            Console.Write("Location: ");
            string location = Console.ReadLine();

            string path = FilePaths.BranchesFile;

            // Ensure the base directory exists
            Directory.CreateDirectory(FilePaths.BaseDir);

            // Check if branch already exists
            if (File.Exists(path))
            {
                if (File.ReadAllLines(path).Any(line =>
                    line.Split(',')[0].Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Branch already exists!");
                    Console.ResetColor();
                    Thread.Sleep(1500);
                    return;
                }
            }

            using (StreamWriter sw = new StreamWriter(path, true))
            {
                sw.WriteLine($"{name},{location},0"); // 0 = initial sales
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Branch '{name}' added successfully!");
            Console.ResetColor();
            Thread.Sleep(1500);
        }

        public static void ViewBranches()
        {
            Console.Clear();
            Console.WriteLine("=== BRANCHES LIST ===");

            string path = FilePaths.BranchesFile;
            if (!File.Exists(path))
            {
                Console.WriteLine("No branches found.");
                return;
            }

            string[] lines = File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(',');
                if (parts.Length >= 3)
                {
                    Console.WriteLine($"[{i + 1}] Branch: {parts[0]} | Location: {parts[1]} | Total Sales: ₱{parts[2]}");
                }
            }
        }

        // ======================= EMPLOYEE MANAGEMENT =======================
        public static void AddEmployee()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n=== ADD NEW EMPLOYEE ===");

            // ====== Employee Basic Info ======
            Console.Write("Enter Employee Name: ");
            string name = Console.ReadLine();

            // ====== Username Validation ======
            string username;
            while (true)
            {
                Console.Write("Enter Employee Username: ");
                username = Console.ReadLine();

                if (File.Exists(FilePaths.EmployeePath))
                {
                    bool usernameExists = File.ReadAllLines(FilePaths.EmployeePath)
                        .Select(line => line.Split(','))
                        .Any(parts => parts.Length > 1 && parts[1].Equals(username, StringComparison.OrdinalIgnoreCase));

                    if (usernameExists)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Username already exists. Try another one.");
                        Console.ResetColor();
                        Thread.Sleep(1500);
                        Functions.DeleteConsoleLines(3);
                        continue;
                    }
                }
                break;
            }

            // ====== Password Validation ======
            string password;
            while (true)
            {
                Console.Write("Enter Password: ");
                password = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(password) || !Functions.IsStrongPassword(password))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Weak password! Must include at least 1 uppercase letter and 1 number.");
                    Console.ResetColor();
                    Thread.Sleep(1500);
                    Functions.DeleteConsoleLines(3);
                    continue;
                }
                break;
            }

            // ====== Contact Validation ======
            string contact;
            while (true)
            {
                Console.Write("Enter Contact Number (11 digits): ");
                contact = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(contact) || contact.Length != 11 || !contact.All(char.IsDigit))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid contact number. Try again.");
                    Console.ResetColor();
                    Thread.Sleep(1500);
                    Functions.DeleteConsoleLines(3);
                    continue;
                }
                break;
            }

            // ====== Role Selection ======
            Console.WriteLine("\nSelect Employee Role:");
            Console.WriteLine("[1] Branch Manager");
            Console.WriteLine("[2] Take Orders / Payment");
            Console.WriteLine("[3] Inventory");
            Console.WriteLine("[4] Delivery");

            string role = "";
            while (true)
            {
                Console.Write("Enter choice (1-4): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": role = "Branch Manager"; break;
                    case "2": role = "Take Orders / Payment"; break;
                    case "3": role = "Inventory"; break;
                    case "4": role = "Delivery"; break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice! Try again.");
                        Console.ResetColor();
                        continue;
                }
                break;
            }

            // ====== Branch Selection ======
            string branchPath = FilePaths.BranchesFile;
            if (!File.Exists(branchPath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No branches found. Please add a branch first.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            string[] branchLines = File.ReadAllLines(branchPath);
            if (branchLines.Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No branches available. Add one first.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            Console.WriteLine("\nAvailable Branches:");
            for (int i = 0; i < branchLines.Length; i++)
            {
                string branchName = branchLines[i].Split(',')[0];
                Console.WriteLine($"[{i + 1}] {branchName}");
            }

            string branchAssigned = "";
            while (true)
            {
                Console.Write("Enter branch number: ");
                if (int.TryParse(Console.ReadLine(), out int branchIndex) &&
                    branchIndex > 0 && branchIndex <= branchLines.Length)
                {
                    branchAssigned = branchLines[branchIndex - 1].Split(',')[0];
                    break;
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid branch selection! Try again.");
                Console.ResetColor();
            }

            // ====== Save Employee ======
            Directory.CreateDirectory(Path.GetDirectoryName(FilePaths.EmployeePath));
            using (StreamWriter sw = new StreamWriter(FilePaths.EmployeePath, true))
            {
                sw.WriteLine($"{name},{username},{password},{contact},{role},{branchAssigned}");
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ Employee '{name}' ({role}) added successfully to branch '{branchAssigned}'!");
            Console.ResetColor();
            Thread.Sleep(2000);
        }

        // ======================= TRANSFER EMPLOYEE =======================
        public static void TransferEmployee()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n=== TRANSFER EMPLOYEE ===");

            // ====== Load branches ======
            if (!File.Exists(FilePaths.BranchesFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No branches found.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            string[] branches = File.ReadAllLines(FilePaths.BranchesFile);
            if (branches.Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No branches available.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            // ====== Select branch to view employees ======
            Console.WriteLine("\nSelect a branch to view employees:");
            for (int i = 0; i < branches.Length; i++)
            {
                Console.WriteLine($"[{i + 1}] {branches[i].Split(',')[0]}");
            }

            string selectedBranch = "";
            while (true)
            {
                Console.Write("\nEnter branch number: ");
                if (int.TryParse(Console.ReadLine(), out int branchIndex) &&
                    branchIndex > 0 && branchIndex <= branches.Length)
                {
                    selectedBranch = branches[branchIndex - 1].Split(',')[0];
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid branch selection! Try again.");
                Console.ResetColor();
            }

            // ====== Load employees ======
            if (!File.Exists(FilePaths.EmployeePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No employee records found.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            var employees = File.ReadAllLines(FilePaths.EmployeePath).ToList();
            var branchEmployees = employees
                .Select(line => line.Split(','))
                .Where(parts => parts.Length >= 6 && parts[5] == selectedBranch)
                .ToList();

            if (branchEmployees.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nNo employees found in '{selectedBranch}'.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            // ====== List employees ======
            Console.WriteLine($"\nEmployees in '{selectedBranch}':");
            for (int i = 0; i < branchEmployees.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {branchEmployees[i][0]} - {branchEmployees[i][4]}");
            }

            // ====== Select employee ======
            Console.Write("\nEnter employee number to transfer: ");
            if (!int.TryParse(Console.ReadLine(), out int empIndex) ||
                empIndex < 1 || empIndex > branchEmployees.Count)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid selection.");
                Console.ResetColor();
                return;
            }

            var selectedEmployee = branchEmployees[empIndex - 1];
            string selectedEmployeeFull = string.Join(",", selectedEmployee);

            // ====== Choose destination branch ======
            Console.WriteLine("\nSelect destination branch:");
            for (int i = 0; i < branches.Length; i++)
            {
                Console.WriteLine($"[{i + 1}] {branches[i].Split(',')[0]}");
            }

            string newBranch = "";
            while (true)
            {
                Console.Write("\nEnter new branch number: ");
                if (int.TryParse(Console.ReadLine(), out int newIndex) &&
                    newIndex > 0 && newIndex <= branches.Length)
                {
                    newBranch = branches[newIndex - 1].Split(',')[0];
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid branch selection! Try again.");
                Console.ResetColor();
            }

            // ====== Change role or retain? ======
            Console.Write("\nDo you want to change the employee's role? (y/n): ");
            string ans = Console.ReadLine().Trim().ToLower();

            string newRole = selectedEmployee[4]; // default keep same role

            if (ans == "y")
            {
                Console.WriteLine("\nSelect New Role:");
                Console.WriteLine("[1] Branch Manager");
                Console.WriteLine("[2] Take Orders / Payment");
                Console.WriteLine("[3] Inventory");
                Console.WriteLine("[4] Delivery");

                while (true)
                {
                    Console.Write("Enter choice (1-4): ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1": newRole = "Branch Manager"; break;
                        case "2": newRole = "Take Orders / Payment"; break;
                        case "3": newRole = "Inventory"; break;
                        case "4": newRole = "Delivery"; break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid role. Try again.");
                            Console.ResetColor();
                            continue;
                    }
                    break;
                }
            }

            // ====== Update Employee Info ======
            selectedEmployee[4] = newRole;
            selectedEmployee[5] = newBranch;

            string updated = string.Join(",", selectedEmployee);

            // Replace old line
            employees[employees.FindIndex(line => line == selectedEmployeeFull)] = updated;

            File.WriteAllLines(FilePaths.EmployeePath, employees);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ Employee transferred successfully!");
            Console.WriteLine($"➡ New Branch: {newBranch}");
            Console.WriteLine($"➡ Role: {newRole}");
            Console.ResetColor();

            Thread.Sleep(2000);
        }

        // ======================= CHANGE PASSWORD (ADMIN) =======================
        public static void ChangePass()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n=== CHANGE ADMIN PASSWORD ===\n");

            if (!File.Exists(FilePaths.AdminPath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No admin accounts found!");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            string[] lines = File.ReadAllLines(FilePaths.AdminPath);
            int adminIndex = -1;
            string[] adminData = null;

            // Ask for current password (hidden)
            Console.Write("Enter your current password: ");
            string oldPass = Functions.GetHiddenPassword();

            // Find admin by password
            for (int i = 0; i < lines.Length; i++)
            {
                string[] data = lines[i].Split(',');

                if (data.Length >= 4 && data[2] == oldPass)
                {
                    adminIndex = i;
                    adminData = data;
                    break;
                }
            }

            if (adminIndex == -1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nIncorrect password!");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            // Enter new password (hidden)
            string newPass;
            while (true)
            {
                Console.Write("\nEnter new password: ");
                newPass = Functions.GetHiddenPassword();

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
                    Console.WriteLine("Passwords do not match! Try again.\n");
                    Console.ResetColor();
                    Thread.Sleep(1500); 
                    Functions.DeleteConsoleLines(5);
                    continue;
                }

                break;
            }

            // Save new password
            adminData[2] = newPass;
            lines[adminIndex] = string.Join(",", adminData);
            File.WriteAllLines(FilePaths.AdminPath, lines);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nPassword changed successfully!");
            Console.ResetColor();
            Thread.Sleep(1500);
        }



        // ======================= CREATE ADMIN ACCOUNT =======================
        public static Admin CreateAdminAccount()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n=== CREATE ADMIN ACCOUNT ===");

            Console.Write("\nEnter Name: ");
            string name = Console.ReadLine();

            // Username validation
            string username;
            do
            {
                Console.Write("\nEnter Username: ");
                username = Console.ReadLine();

            } while (AdminUsernameExists(FilePaths.AdminPath, username));

            // Password validation
            string password;
            while (true)
            {
                Console.Write("\nEnter Password: ");
                password = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(password) || !Functions.IsStrongPassword(password))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Weak password! Must contain at least 1 uppercase and 1 number.");
                    Console.ResetColor();
                    Thread.Sleep(1500);
                    Functions.DeleteConsoleLines(4);
                    continue;
                }
                break;
            }

            // Contact number validation
            string contact;
            while (true)
            {
                Console.Write("\nEnter Contact Number (11 digits): ");
                contact = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(contact) || contact.Length != 11 || !contact.All(char.IsDigit))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid contact number! Try again.");
                    Console.ResetColor();
                    Thread.Sleep(1500);
                    Functions.DeleteConsoleLines(4);
                    continue;
                }
                break;
            }

            Admin newAdmin = new Admin(name, username, password, contact);

            using (StreamWriter sw = new StreamWriter(FilePaths.AdminPath, true))
            {
                sw.WriteLine($"{newAdmin.name},{newAdmin.Username},{newAdmin.Password},{newAdmin.contactnum}");
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nAdmin account created successfully!");
            Console.ResetColor();
            Thread.Sleep(2000);
            Console.Clear();

            return newAdmin;
        }

        // ======================= REMOVE EMPLOYEE =======================
        public static void RemoveEmployee()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n=== REMOVE EMPLOYEE ===");

            string branchPath = FilePaths.BranchesFile;
            if (!File.Exists(branchPath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No branches found. Please add one first.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            string[] branches = File.ReadAllLines(branchPath);
            if (branches.Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No branches available.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            Console.WriteLine("\nSelect a branch:");
            for (int i = 0; i < branches.Length; i++)
            {
                string branchName = branches[i].Split(',')[0];
                Console.WriteLine($"[{i + 1}] {branchName}");
            }

            string branchSelected = "";
            while (true)
            {
                Console.Write("Enter branch number: ");
                if (int.TryParse(Console.ReadLine(), out int branchIndex) &&
                    branchIndex > 0 && branchIndex <= branches.Length)
                {
                    branchSelected = branches[branchIndex - 1].Split(',')[0];
                    break;
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid selection! Try again.");
                Console.ResetColor();
            }

            if (!File.Exists(FilePaths.EmployeePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No employee records found.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            var employees = File.ReadAllLines(FilePaths.EmployeePath).ToList();
            var branchEmployees = employees
                .Select(line => line.Split(','))
                .Where(parts => parts.Length >= 6 && parts[5] == branchSelected)
                .ToList();

            if (branchEmployees.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nNo employees found in branch '{branchSelected}'.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            Console.WriteLine($"\nEmployees in branch '{branchSelected}':");
            for (int i = 0; i < branchEmployees.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {branchEmployees[i][0]} - {branchEmployees[i][4]}");
            }

            Console.Write("\nEnter employee number to remove: ");
            if (int.TryParse(Console.ReadLine(), out int empIndex) &&
                empIndex > 0 && empIndex <= branchEmployees.Count)
            {
                string targetEmployee = string.Join(",", branchEmployees[empIndex - 1]);
                employees.RemoveAll(line => line == targetEmployee);

                File.WriteAllLines(FilePaths.EmployeePath, employees);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✅ Employee removed successfully!");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid selection. Operation cancelled.");
                Console.ResetColor();
            }

            Thread.Sleep(1500);
        }


        // ======================= VIEW SALES OF BRANCH =======================
        public static void ViewSalesOfBranches()
        {
            Console.Clear();
            Functions.WelcomeMessage();
            Console.WriteLine("\n=== ALL BRANCH SALES SUMMARY ===\n");

            if (!File.Exists(FilePaths.OrdersFile))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("No orders found.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            var lines = File.ReadAllLines(FilePaths.OrdersFile);
            var branchSales = new Dictionary<string, (double totalSales, int totalOrders)>();

            foreach (var line in lines)
            {
                // FIX: Split using '|' instead of ','
                var parts = line.Split('|');
                if (parts.Length >= 10)
                {
                    string branch = parts[2];
                    string status = parts[8];

                    // Include only Paid or Delivered orders
                    if (status.Equals("Paid", StringComparison.OrdinalIgnoreCase) ||
                        status.Equals("Delivered", StringComparison.OrdinalIgnoreCase))
                    {
                        if (double.TryParse(parts[6], out double price))
                        {
                            if (!branchSales.ContainsKey(branch))
                                branchSales[branch] = (0, 0);

                            var current = branchSales[branch];
                            branchSales[branch] = (current.totalSales + price, current.totalOrders + 1);
                        }
                    }
                }
            }

            if (branchSales.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No completed (Paid/Delivered) sales yet.");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Branch\t\tTotal Orders\tTotal Sales (₱)");
                Console.WriteLine("------------------------------------------------");

                foreach (var branch in branchSales)
                {
                    Console.WriteLine($"{branch.Key,-15}{branch.Value.totalOrders,-15}{branch.Value.totalSales:N2}");
                }
                Console.ResetColor();
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }


        // ======================= HELPER FUNCTIONS =======================
        private static bool AdminUsernameExists(string filePath, string username)
        {
            if (!File.Exists(filePath)) return false;
            return File.ReadAllLines(filePath)
                       .Any(line => line.Split(',')[1].Equals(username, StringComparison.OrdinalIgnoreCase));
        }

    }

}
