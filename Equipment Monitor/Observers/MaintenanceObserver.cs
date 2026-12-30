using EquipWatch.Models;

namespace EquipWatch.Observers
{
    public class MaintenanceObserver : IEquipmentObserver
    {
        public string ObserverName => "Maintenance Team";

        public void Update(EquipmentStatusNotification notification)
        {
            if (notification.NewStatus == EquipmentStatus.Warning ||
                notification.NewStatus == EquipmentStatus.Stopped)
            {
                Console.WriteLine("\n[MAINTENANCE ALERT]");
                Console.WriteLine($"Equipment ID: {notification.EquipmentId}");
                Console.WriteLine($"Equipment Name: {notification.EquipmentName}");
                Console.WriteLine($"Previous Status: {notification.PreviousStatus}");
                Console.WriteLine($"New Status: {notification.NewStatus}");
                Console.WriteLine($"Time: {notification.EventTimestamp}");
            }
        }
    }
}