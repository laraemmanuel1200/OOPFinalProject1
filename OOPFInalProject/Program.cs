using System;
using System.IO;
using Final_Project_Classes;
using CustomerClass;
using AdminClass;
using EmployeeClass;
namespace Final_Project
{
    class FINALPROJECT_IN_OOP1
    {
        static void Main(string[] args)
        {
            while (true)
            {
                char WhostheUser = Functions.WhoisUser();

                // ================= CUSTOMER SECTION =================
                if (WhostheUser == 'a')
                {
                    Console.Clear();
                    Functions.WelcomeMessage();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n[ a ] - Log-in ");
                    Console.WriteLine("\n[ b ] - Forgot Password ");
                    Console.WriteLine("\n[ c ] - Don't have an account? ");
                    Console.Write("\n[ d ] - Go Back to Main Menu ");
                    Console.ResetColor();

                    char logdec = Functions.Decisions();

                    if (logdec == 'a') // LOGIN
                    {
                        char logResult = Customer.Login();

                        if (logResult == 'a') // successful login
                        {
                            bool logout = false;
                            while (!logout)
                            {
                                char choice = Functions.CustomerDashboard();

                                switch (choice)
                                {
                                    case 'a':
                                        Customer.PlaceOrder();
                                        break;

                                    case 'b':
                                        Customer.ViewOrders();
                                        break;

                                    case 'c':
                                        Customer.AddBalance();
                                        break;

                                    case 'd':
                                        Customer.CheckAccount_Info();
                                        break;

                                    case 'e':
                                        Customer.CancelOrder();
                                        break;

                                    case 'f':
                                        Customer.PayOrders();
                                        break;

                                    case 'g':
                                        Customer.ViewReceipt();
                                        break;

                                    case 'h':
                                        Customer.ChangeCustomerPassword();
                                        break;

                                    case 'i':
                                        logout = true;
                                        Console.WriteLine("\nLogging out...");
                                        Thread.Sleep(1000);
                                        Console.Clear();
                                        Functions.CurrentCustomerUsername = "";
                                        break;

                                    default:
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine("\nInvalid choice.");
                                        Console.ResetColor();
                                        Thread.Sleep(1500);
                                        break;
                                }
                            }
                        }
                        else
                        {
                            continue; // login failed
                        }
                    }
                    else if (logdec == 'b')
                    {
                        Customer.ForgotPassword();
                        Console.Clear();
                        continue;
                    }
                    else if (logdec == 'c')
                    {
                        Customer.CreateAccount();
                        Console.Clear();
                        continue;
                    }
                    else if (logdec == 'd') // GO BACK
                    {
                        Console.Clear();
                        continue;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid choice. Please press | a , b , c , or d | only.");
                        Console.ResetColor();
                        Thread.Sleep(2000);
                        Console.Clear();
                        continue;
                    }
                }






                // ================= ADMIN SECTION =================
                else if (WhostheUser == 'b')
                {
                    Console.Clear();
                    char adminChoice = Functions.AdminSection();

                    if (adminChoice == 'a') // Create Admin Account
                    {
                        Admin newAdmin = Admin.CreateAdminAccount();
                        Console.Clear();
                        continue;
                    }
                    else if (adminChoice == 'b') // Admin Login
                    {
                        char logResult = Admin.Login();

                        if (logResult == 'a')
                        {
                            bool logout = false;
                            while (!logout)
                            {
                                char dashboardChoice = Functions.AdminDashboard();

                                switch (dashboardChoice)
                                {
                                    case 'a':
                                        Admin.AddBranch();
                                        Console.Clear();
                                        break;

                                    case 'b':
                                        Admin.AddEmployee();
                                        Console.Clear();
                                        break;

                                    case 'c':
                                        Admin.TransferEmployee();   // NEW
                                        Console.Clear();
                                        break;

                                    case 'd':
                                        Admin.ChangePass();         // NEW
                                        Console.Clear();
                                        break;

                                    case 'e':
                                        Admin.RemoveEmployee();
                                        Console.Clear();
                                        break;

                                    case 'f':
                                        Admin.ViewBranches();
                                        Console.WriteLine("\nPress any key to return...");
                                        Console.ReadKey();
                                        Console.Clear();
                                        break;

                                    case 'g':
                                        Admin.ViewSalesOfBranches();
                                        Console.Clear();
                                        break;

                                    case 'h':
                                        logout = true;
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        Console.WriteLine("\nLogging out...");
                                        Console.ResetColor();
                                        Thread.Sleep(1500);
                                        Console.Clear();
                                        break;

                                    default:
                                        Console.ForegroundColor = ConsoleColor.Red;
                                        Console.WriteLine("Invalid choice. Try again.");
                                        Console.ResetColor();
                                        Console.Clear();
                                        Thread.Sleep(1000);
                                        break;
                                }
                            }
                        }
                        else
                        {
                            Console.Clear();
                            continue;
                        }
                    }
                    else if (adminChoice == 'c')
                    {
                        Admin.ForgotPassword();
                        Console.Clear();
                        continue;
                    }
                    else if (adminChoice == 'd')
                    {
                        Console.Clear();
                        continue;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid choice. Try again...");
                        Console.ResetColor();
                        Console.Clear();
                        Thread.Sleep(1000);
                        continue;
                    }
                }


                // ================= EMPLOYEE SECTION =================
                else if (WhostheUser == 'c')
                {
                    Console.Clear();
                    char empChoice = Functions.EmployeeSection();

                    if (empChoice == 'a') // Login
                    {
                        char result = Employee.Login();

                        if (result == 'a')
                        {
                            Console.Clear();
                            Functions.WelcomeMessage();

                            string username = Functions.CurrentEmployeeUsername;
                            string role = Functions.CurrentEmployeeRole ?? "Unknown";
                            string branch = Functions.CurrentEmployeeBranch ?? "N/A";

                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine($"\nWelcome, {username}!");
                            Console.WriteLine($"Role: {role}");
                            Console.WriteLine($"Branch: {branch}");
                            Console.ResetColor();

                            // Route to correct menu based on role
                            if (role.Contains("manager", StringComparison.OrdinalIgnoreCase))
                            {
                                Employee.BranchManagerMenu();
                            }
                            else if (role.Contains("payment", StringComparison.OrdinalIgnoreCase) ||
                                     role.Contains("order", StringComparison.OrdinalIgnoreCase) ||
                                     role.Contains("take", StringComparison.OrdinalIgnoreCase))
                            {
                                Employee.PaymentMenu();
                            }
                            else if (role.Contains("inventory", StringComparison.OrdinalIgnoreCase))
                            {
                                Employee.InventoryMenu();
                            }
                            else if (role.Contains("delivery", StringComparison.OrdinalIgnoreCase))
                            {
                                Employee.DeliveryMenu();
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("\nUnknown role. Contact admin for help.");
                                Console.ResetColor();
                                Thread.Sleep(2000);
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nReturning to main menu...");
                            Thread.Sleep(800);
                            continue;
                        }
                    }
                    else if (empChoice == 'b') // Back to main menu
                    {
                        Employee.ForgotPassword();
                        Console.Clear();
                        continue;
                    }
                    else if (empChoice == 'c') // Back to main menu
                    {
                        Console.Clear();
                        continue;
                    }
                }
            }
        }
    }
}
