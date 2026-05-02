using G_NET_42_EF_4;
using G_NET_42_EF_4.Entities;
using G_NET_42_EF_4.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new BankDbContext();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("       National Bank - Management         ");
                Console.WriteLine("==========================================");
                Console.WriteLine("  1) Add a new Customer");
                Console.WriteLine("  2) Open a new Account for a Customer");
                Console.WriteLine("  3) Update Account Status (Active / Closed)");
                Console.WriteLine("  4) Remove an Account from a Customer");
                Console.WriteLine("  5) List all Customers (with accounts)");
                Console.WriteLine("  0) Exit");
                Console.WriteLine("------------------------------------------");
                Console.Write("  Enter choice: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1": AddCustomer(context); break;
                    case "2": OpenAccount(context); break;
                    case "3": UpdateAccountStatus(context); break;
                    case "4": RemoveAccount(context); break;
                    case "5": ListCustomers(context); break;
                    case "0": return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                Console.WriteLine("\nPress any key to return to the menu...");
                Console.ReadKey();
            }
        }

        // Option 1 - Add Customer
        static void AddCustomer(BankDbContext context)
        {
            Console.WriteLine("\n--- Add New Customer ---");

            Console.Write("Full Name : ");
            string fullName = Console.ReadLine();

            Console.Write("National ID : ");
            string nationalId = Console.ReadLine();

            Console.Write("Date of Birth (yyyy-MM-dd) : ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime dob))
            {
                Console.WriteLine("Invalid date format.");
                return;
            }

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Phone : ");
            string phone = Console.ReadLine();

            Console.Write("Address : ");
            string address = Console.ReadLine();

            Console.WriteLine("Customer Type:");
            Console.WriteLine(" 1) Individual");
            Console.WriteLine(" 2) Business");
            Console.Write("  Choice: ");
            string typeChoice = Console.ReadLine();

            CustomerType customerType;
            if (typeChoice == "1") customerType = CustomerType.Individual;
            else if (typeChoice == "2") customerType = CustomerType.Business;
            else
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = customerType
            };

            context.Customers.Add(customer);
            context.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nCustomer created successfully. CustomerId = {customer.Id}");
            Console.ResetColor();
        }

        // Option 2 - Open Account

        static void OpenAccount(BankDbContext context)
        {
            Console.WriteLine("\n--- Open New Account ---");

            Console.Write("Account Number : ");
            string accountNumber = Console.ReadLine();

            Console.WriteLine("Account Type:");
            Console.WriteLine(" 1) Savings");
            Console.WriteLine(" 2) Current");
            Console.WriteLine(" 3) Business");
            Console.Write("  Choice: ");
            string typeChoice = Console.ReadLine();

            AccountType accountType;
            if (typeChoice == "1") accountType = AccountType.Savings;
            else if (typeChoice == "2") accountType = AccountType.Current;
            else if (typeChoice == "3") accountType = AccountType.Business;
            else
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            Console.Write("Branch Code : ");
            string branchCode = Console.ReadLine();

            Console.Write("Customer Id : ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Invalid Customer Id.");
                return;
            }

            Console.WriteLine("Ownership Role:");
            Console.WriteLine(" 1) Primary");
            Console.WriteLine(" 2) CoHolder");
            Console.Write("  Choice: ");
            string roleChoice = Console.ReadLine();

            OwnershipType ownershipType;
            if (roleChoice == "1") ownershipType = OwnershipType.Primary;
            else if (roleChoice == "2") ownershipType = OwnershipType.CoHolder;
            else
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\nValidating branch '{branchCode}' and customer #{customerId}...");
            Console.ResetColor();

            var branch = context.Branches.Find(branchCode);
            if (branch == null)
            {
                Console.WriteLine("Branch not found.");
                return;
            }

            var customer = context.Customers.Find(customerId);
            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            var account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                OpeningDate = DateTime.Now,
                CurrentBalance = 0,
                BranchCode = branchCode
            };

            context.Accounts.Add(account);

            var customerAccount = new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = ownershipType,
                OwnershipStartDate = DateTime.Now,
                AccountStatus = AccountStatus.Active
            };

            context.CustomerAccounts.Add(customerAccount);
            context.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Account '{accountNumber}' created and linked to customer {customerId} as {ownershipType} owner.");
            Console.ResetColor();
        }

        // Option 3 - Update Account Status

        static void UpdateAccountStatus(BankDbContext context)
        {
            Console.WriteLine("\n--- Update Account Status ---");

            Console.Write("Account Number : ");
            string accountNumber = Console.ReadLine();

            Console.Write("Customer Id : ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Invalid Customer Id.");
                return;
            }

            var customerAccount = context.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountNumber == accountNumber
                                   && ca.CustomerId == customerId);

            if (customerAccount == null)
            {
                Console.WriteLine("Account not found for this customer.");
                return;
            }

            Console.WriteLine("New Status:");
            Console.WriteLine(" 1) Active");
            Console.WriteLine(" 2) Closed");
            Console.Write("  Choice: ");
            string choice = Console.ReadLine();

            if (choice == "1") customerAccount.AccountStatus = AccountStatus.Active;
            else if (choice == "2") customerAccount.AccountStatus = AccountStatus.Closed;
            else
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            context.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Status updated to {customerAccount.AccountStatus}.");
            Console.ResetColor();
        }

        // Option 4 - Remove Account from Customer
        static void RemoveAccount(BankDbContext context)
        {
            Console.WriteLine("\n--- Remove Account From Customer ---");

            Console.Write("Account Number : ");
            string accountNumber = Console.ReadLine();

            Console.Write("Customer Id : ");
            if (!int.TryParse(Console.ReadLine(), out int customerId))
            {
                Console.WriteLine("Invalid Customer Id.");
                return;
            }

            var customerAccount = context.CustomerAccounts
                .FirstOrDefault(ca => ca.AccountNumber == accountNumber
                                   && ca.CustomerId == customerId);

            if (customerAccount == null)
            {
                Console.WriteLine("Account not found for this customer.");
                return;
            }

            context.CustomerAccounts.Remove(customerAccount);
            context.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Ownership link deleted.");
            Console.ResetColor();

            int remainingOwners = context.CustomerAccounts
                .Count(ca => ca.AccountNumber == accountNumber);

            if (remainingOwners == 0)
            {
                var account = context.Accounts.Find(accountNumber);
                if (account != null)
                {
                    context.Accounts.Remove(account);
                    context.SaveChanges();

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"     That was the last owner — account '{accountNumber}' was also removed.");
                    Console.ResetColor();
                }
            }
        }

        // Option 5 - List Customers

        static void ListCustomers(BankDbContext context)
        {
            Console.WriteLine("\n--- All Customers ---");

            var customers = context.Customers
                .Include(c => c.CustomerAccounts)
                    .ThenInclude(ca => ca.Account)
                        .ThenInclude(a => a.Branch)
                .ToList();

            int i = 1;
            foreach (var customer in customers)
            {
                Console.WriteLine($"\n  #{i} {customer.FullName} ({customer.CustomerType})");

                if (customer.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine(" (no accounts)");
                }
                else
                {
                    foreach (var ca in customer.CustomerAccounts)
                    {
                        var acc = ca.Account;
                        Console.WriteLine($" {acc.AccountNumber,-10} {acc.AccountType,-10} Balance: {acc.CurrentBalance,12:F2}   {ca.OwnershipType,-10} {ca.AccountStatus,-8} @ {acc.Branch.Name}");
                    }
                }
                i++;

            }
        }

    }
}