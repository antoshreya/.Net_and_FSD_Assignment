namespace EquipWatch.Observers
{
    public class ProductionDashboardObserver : IEquipmentObserver
    {
        public string ObserverName => "Production Dashboard";

        public void Update(EquipmentStatusNotification notification)
        {
            Console.WriteLine("\n[PRODUCTION DASHBOARD]");
            Console.WriteLine($"Equipment: {notification.EquipmentName}");
            Console.WriteLine($"ID: {notification.EquipmentId}");
            Console.WriteLine(
                $"Status changed: {notification.PreviousStatus} -> {notification.NewStatus}");
            Console.WriteLine($"Time: {notification.EventTimestamp}");
        }
    }
}