
using FacilityCare.Configuration;
using FacilityCare.Modules;
using System.Runtime.CompilerServices;

namespace FacilityCare
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Fresh-process concurrency test must happen before
            // any other access to the Singleton instance.
            if (args.Length > 0 &&
                args[0].Equals("--concurrency-test",
                StringComparison.OrdinalIgnoreCase))
            {
                RunFreshProcessConcurrencyTest();
                return;
            }

            // Create the three independent modules
            VisitorManagement visitorModule = new VisitorManagement();

            MaintenanceModule maintenanceModule = new MaintenanceModule();

            SecurityModule securityModule = new SecurityModule();

            // Display menu
            RunMenu(visitorModule, maintenanceModule, securityModule);
        }

        static void RunMenu(
            VisitorManagement visitorModule,
            MaintenanceModule maintenanceModule,
            SecurityModule securityModule)
        {
            while (true)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("     FACILITYCARE CONFIGURATION SYSTEM");
                Console.WriteLine("==========================================");

                Console.WriteLine("1. Display facility configuration");
                Console.WriteLine("2. Change maximum visitor capacity");
                Console.WriteLine("3. Enable or disable maintenance mode");
                Console.WriteLine("4. Display visitor management status");
                Console.WriteLine("5. Display security status");
                Console.WriteLine("6. Verify shared instance identity");
                Console.WriteLine("7. Exit");

                Console.Write("\nEnter your choice: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        FacilityConfiguration.Instance.DisplayConfiguration();
                        break;

                    case "2":
                        ChangeCapacity();
                        break;

                    case "3":
                        ChangeMaintenanceMode(maintenanceModule);
                        break;

                    case "4":
                        visitorModule.DisplayStatus();
                        break;

                    case "5":
                        securityModule.DisplayStatus();
                        break;

                    case "6":
                        VerifySharedInstance(
                            visitorModule,
                            maintenanceModule,
                            securityModule);

                        RunConcurrentAccessCheck();

                        Console.WriteLine(
                            "\nFor a fresh-process first-initialization test, run:");
                        Console.WriteLine(
                            "dotnet run --no-build -- --concurrency-test");
                        break;

                    case "7":
                        Console.WriteLine("Thank you for using FacilityCare!");
                        return;

                    default:
                        Console.WriteLine(
                            "Invalid option! Please enter a number between 1 and 7.");
                        break;
                }
            }
        }

        // Change visitor capacity
        static void ChangeCapacity()
        {
            Console.Write("\nEnter new visitor capacity (1-500): ");

            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int capacity))
            {
                Console.WriteLine("Please enter a valid whole number.");
                return;
            }

            bool result =
                FacilityConfiguration.Instance.TryUpdateVisitorCapacity(
                    capacity, out string message);

            Console.WriteLine(message);

            if (!result)
            {
                Console.WriteLine(
                    $"Existing capacity: {FacilityConfiguration.Instance.MaximumVisitorCapacity}");
            }
        }

        // Change maintenance mode
        static void ChangeMaintenanceMode(
            MaintenanceModule maintenanceModule)
        {
            Console.WriteLine("\n1. Enable maintenance mode");
            Console.WriteLine("2. Disable maintenance mode");

            Console.Write("Choose an option: ");

            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    maintenanceModule.UpdateMaintenanceMode(true);
                    break;

                case "2":
                    maintenanceModule.UpdateMaintenanceMode(false);
                    break;

                default:
                    Console.WriteLine("Invalid maintenance option!");
                    break;
            }
        }

        // Verify that all modules use the same object
        static void VerifySharedInstance(
            VisitorManagement visitorModule,
            MaintenanceModule maintenanceModule,
            SecurityModule securityModule)
        {
            bool firstCheck = ReferenceEquals(
                visitorModule.ConfigurationReference,
                maintenanceModule.ConfigurationReference);

            bool secondCheck = ReferenceEquals(
                visitorModule.ConfigurationReference,
                securityModule.ConfigurationReference);

            Console.WriteLine("\n========== INSTANCE IDENTITY ==========");

            Console.WriteLine(
                $"Visitor and Maintenance: {firstCheck}");

            Console.WriteLine(
                $"Visitor and Security: {secondCheck}");

            Console.WriteLine(
                $"All modules share same instance: {firstCheck && secondCheck}");

            Console.WriteLine(
                $"Object identity hash: {RuntimeHelpers.GetHashCode(visitorModule.ConfigurationReference)}");

            Console.WriteLine("=======================================");
        }

        // Concurrent access test after normal application initialization
        static void RunConcurrentAccessCheck()
        {
            const int taskCount = 20;

            using ManualResetEventSlim startGate =
                new ManualResetEventSlim(false);

            Task<FacilityConfiguration>[] tasks =
                Enumerable.Range(0, taskCount)
                .Select(_ => Task.Run(() =>
                {
                    startGate.Wait();

                    return FacilityConfiguration.Instance;
                }))
                .ToArray();

            startGate.Set();

            Task.WaitAll(tasks);

            FacilityConfiguration first = tasks[0].Result;

            bool allSame = tasks.All(
                task => ReferenceEquals(first, task.Result));

            Console.WriteLine("\n========== CONCURRENT ACCESS ==========");

            Console.WriteLine($"Number of tasks: {taskCount}");

            Console.WriteLine($"All references identical: {allSame}");

            Console.WriteLine("=======================================");
        }

        // Fresh-process concurrent initialization test
        static void RunFreshProcessConcurrencyTest()
        {
            const int taskCount = 20;

            using ManualResetEventSlim startGate =
                new ManualResetEventSlim(false);

            Task<FacilityConfiguration>[] tasks =
                Enumerable.Range(0, taskCount)
                .Select(_ => Task.Run(() =>
                {
                    startGate.Wait();

                    return FacilityConfiguration.Instance;
                }))
                .ToArray();

            startGate.Set();

            Task.WaitAll(tasks);

            FacilityConfiguration first = tasks[0].Result;

            bool allSame = tasks.All(
                task => ReferenceEquals(first, task.Result));

            Console.WriteLine(
                "FRESH-PROCESS CONCURRENT INITIALIZATION TEST");

            Console.WriteLine($"Concurrent requests: {taskCount}");

            Console.WriteLine($"All references identical: {allSame}");

            Console.WriteLine(
                $"Object identity hash: {RuntimeHelpers.GetHashCode(first)}");

            Console.WriteLine(
                allSame
                ? "PASS: All tasks received the same Singleton instance."
                : "FAIL: Different instances were returned.");
        }
    }
}
