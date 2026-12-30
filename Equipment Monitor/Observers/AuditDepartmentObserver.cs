namespace EquipWatch.Observers
{
    public class AuditDepartmentObserver : IEquipmentObserver
    {
        private readonly List<EquipmentStatusNotification> auditHistory =
            new List<EquipmentStatusNotification>();

        public string ObserverName => "Audit Department";

        public void Update(EquipmentStatusNotification notification)
        {
            auditHistory.Add(notification);

            Console.WriteLine(
                "[AUDIT] Status change recorded successfully.");
        }

        public void DisplayAuditHistory()
        {
            Console.WriteLine("\n========== AUDIT HISTORY ==========");

            if (auditHistory.Count == 0)
            {
                Console.WriteLine("No audit records available.");
                return;
            }

            foreach (var record in auditHistory)
            {
                Console.WriteLine("----------------------------------");
                Console.WriteLine($"Equipment ID: {record.EquipmentId}");
                Console.WriteLine($"Equipment Name: {record.EquipmentName}");
                Console.WriteLine($"Previous Status: {record.PreviousStatus}");
                Console.WriteLine($"New Status: {record.NewStatus}");
                Console.WriteLine($"Timestamp: {record.EventTimestamp}");
            }

            Console.WriteLine("----------------------------------");
        }
    }
}