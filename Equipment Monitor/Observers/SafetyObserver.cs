using EquipWatch.Models;

namespace EquipWatch.Observers
{
    public class SafetyObserver : IEquipmentObserver
    {
        public string ObserverName => "Safety Department";

        public void Update(EquipmentStatusNotification notification)
        {
            if (notification.NewStatus == EquipmentStatus.Stopped ||
                notification.NewStatus == EquipmentStatus.UnderMaintenance)
            {
                Console.WriteLine("\n[SAFETY DEPARTMENT]");
                Console.WriteLine(
                    $"Safety review required for {notification.EquipmentName}.");
                Console.WriteLine($"Current Status: {notification.NewStatus}");
            }
        }
    }
}