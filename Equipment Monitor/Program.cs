using EquipWatch.Models;
using EquipWatch.Observers;
using EquipWatch.Publisher;

namespace EquipWatch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EquipmentMonitor monitor = new EquipmentMonitor();

            MaintenanceObserver maintenance =
                new MaintenanceObserver();

            ProductionDashboardObserver dashboard =
                new ProductionDashboardObserver();

            AuditDepartmentObserver audit =
                new AuditDepartmentObserver();

            SafetyObserver safety =
                new SafetyObserver();

            FailingObserver failing =
                new FailingObserver();

            while (true)
            {
                Console.WriteLine("\n======================================");
                Console.WriteLine("       EQUIPWATCH MONITORING SYSTEM");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Display equipment statuses");
                Console.WriteLine("2. Subscribe observer to equipment");
                Console.WriteLine("3. Unsubscribe observer");
                Console.WriteLine("4. Change equipment status");
                Console.WriteLine("5. Display subscriptions");
                Console.WriteLine("6. Display audit history");
                Console.WriteLine("7. Demonstrate observer failure handling");
                Console.WriteLine("8. Exit");
                Console.WriteLine("======================================");

                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        monitor.DisplayEquipment();
                        break;

                    case "2":
                        SubscribeObserver(
                            monitor,
                            maintenance,
                            dashboard,
                            audit,
                            safety,
                            failing);
                        break;

                    case "3":
                        UnsubscribeObserver(
                            monitor,
                            maintenance,
                            dashboard,
                            audit,
                            safety,
                            failing);
                        break;

                    case "4":
                        ChangeStatus(monitor);
                        break;

                    case "5":
                        monitor.DisplaySubscriptions();
                        break;

                    case "6":
                        audit.DisplayAuditHistory();
                        break;

                    case "7":
                        DemonstrateFailure(
                            monitor,
                            dashboard,
                            failing);
                        break;

                    case "8":
                        Console.WriteLine("Exiting EquipWatch...");
                        return;

                    default:
                        Console.WriteLine("Invalid menu choice.");
                        break;
                }
            }
        }

        static IEquipmentObserver? GetObserver(
            string observerChoice,
            MaintenanceObserver maintenance,
            ProductionDashboardObserver dashboard,
            AuditDepartmentObserver audit,
            SafetyObserver safety,
            FailingObserver failing)
        {
            switch (observerChoice)
            {
                case "1":
                    return maintenance;

                case "2":
                    return dashboard;

                case "3":
                    return audit;

                case "4":
                    return safety;

                case "5":
                    return failing;

                default:
                    return null;
            }
        }

        static void DisplayObserverOptions()
        {
            Console.WriteLine("\nSelect Observer:");
            Console.WriteLine("1. Maintenance Team");
            Console.WriteLine("2. Production Dashboard");
            Console.WriteLine("3. Audit Department");
            Console.WriteLine("4. Safety Department");
            Console.WriteLine("5. Failing Observer");
        }

        static void SubscribeObserver(
            EquipmentMonitor monitor,
            MaintenanceObserver maintenance,
            ProductionDashboardObserver dashboard,
            AuditDepartmentObserver audit,
            SafetyObserver safety,
            FailingObserver failing)
        {
            Console.Write("Enter Equipment ID: ");

            string equipmentId =
                (Console.ReadLine() ?? "").Trim().ToUpper();

            DisplayObserverOptions();

            Console.Write("Enter observer choice: ");

            string observerChoice = Console.ReadLine() ?? "";

            IEquipmentObserver? observer = GetObserver(
                observerChoice,
                maintenance,
                dashboard,
                audit,
                safety,
                failing);

            if (observer == null)
            {
                Console.WriteLine("Invalid observer choice.");
                return;
            }

            monitor.RegisterObserver(equipmentId, observer);
        }

        static void UnsubscribeObserver(
            EquipmentMonitor monitor,
            MaintenanceObserver maintenance,
            ProductionDashboardObserver dashboard,
            AuditDepartmentObserver audit,
            SafetyObserver safety,
            FailingObserver failing)
        {
            Console.Write("Enter Equipment ID: ");

            string equipmentId =
                (Console.ReadLine() ?? "").Trim().ToUpper();

            DisplayObserverOptions();

            Console.Write("Enter observer choice: ");

            string observerChoice = Console.ReadLine() ?? "";

            IEquipmentObserver? observer = GetObserver(
                observerChoice,
                maintenance,
                dashboard,
                audit,
                safety,
                failing);

            if (observer == null)
            {
                Console.WriteLine("Invalid observer choice.");
                return;
            }

            monitor.UnregisterObserver(equipmentId, observer);
        }

        static void ChangeStatus(EquipmentMonitor monitor)
        {
            Console.Write("Enter Equipment ID: ");

            string equipmentId =
                (Console.ReadLine() ?? "").Trim().ToUpper();

            Console.WriteLine("\nSelect New Status:");
            Console.WriteLine("1. Running");
            Console.WriteLine("2. Warning");
            Console.WriteLine("3. Stopped");
            Console.WriteLine("4. Under Maintenance");

            Console.Write("Enter status choice: ");

            string statusChoice = Console.ReadLine() ?? "";

            EquipmentStatus? newStatus = statusChoice switch
            {
                "1" => EquipmentStatus.Running,
                "2" => EquipmentStatus.Warning,
                "3" => EquipmentStatus.Stopped,
                "4" => EquipmentStatus.UnderMaintenance,
                _ => null
            };

            if (newStatus == null)
            {
                Console.WriteLine("Invalid status choice.");
                return;
            }

            monitor.ChangeEquipmentStatus(equipmentId, newStatus.Value);
        }

        static void DemonstrateFailure(
            EquipmentMonitor monitor,
            ProductionDashboardObserver dashboard,
            FailingObserver failing)
        {
            string equipmentId = "EQ101";

            Console.WriteLine(
                "\nDemonstrating observer failure handling...");

            monitor.RegisterObserver(equipmentId, failing);
            monitor.RegisterObserver(equipmentId, dashboard);

            Console.WriteLine(
                "\nChanging EQ101 status to demonstrate notifications.");

            monitor.ChangeEquipmentStatus(
                equipmentId,
                EquipmentStatus.Stopped);

            monitor.UnregisterObserver(equipmentId, failing);
        }
    }
}