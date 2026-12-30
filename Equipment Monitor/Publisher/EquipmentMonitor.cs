using EquipWatch.Models;
using EquipWatch.Observers;

namespace EquipWatch.Publisher
{
    public class EquipmentMonitor
    {
        private readonly Dictionary<string, Equipment> equipmentList =
            new Dictionary<string, Equipment>();

        private readonly Dictionary<string, List<IEquipmentObserver>> subscriptions =
            new Dictionary<string, List<IEquipmentObserver>>();

        public EquipmentMonitor()
        {
            AddEquipment(
                new Equipment("EQ101", "Hydraulic Press",
                              EquipmentStatus.Running));

            AddEquipment(
                new Equipment("EQ102", "Packaging Conveyor",
                              EquipmentStatus.Running));
        }

        private void AddEquipment(Equipment equipment)
        {
            equipmentList.Add(equipment.EquipmentId, equipment);

            subscriptions.Add(
                equipment.EquipmentId,
                new List<IEquipmentObserver>());
        }

        public void DisplayEquipment()
        {
            Console.WriteLine("\n========== EQUIPMENT STATUS ==========");

            foreach (var equipment in equipmentList.Values)
            {
                Console.WriteLine(
                    $"{equipment.EquipmentId} | " +
                    $"{equipment.EquipmentName} | " +
                    $"{equipment.Status}");
            }
        }

        public bool EquipmentExists(string equipmentId)
        {
            return equipmentList.ContainsKey(equipmentId);
        }

        public bool RegisterObserver(
            string equipmentId,
            IEquipmentObserver observer)
        {
            if (!equipmentList.ContainsKey(equipmentId))
            {
                Console.WriteLine("Equipment ID not found.");
                return false;
            }

            List<IEquipmentObserver> observers =
                subscriptions[equipmentId];

            if (observers.Contains(observer))
            {
                Console.WriteLine(
                    $"{observer.ObserverName} is already subscribed to {equipmentId}.");

                return false;
            }

            observers.Add(observer);

            Console.WriteLine(
                $"{observer.ObserverName} subscribed to {equipmentId}.");

            return true;
        }

        public bool UnregisterObserver(
            string equipmentId,
            IEquipmentObserver observer)
        {
            if (!equipmentList.ContainsKey(equipmentId))
            {
                Console.WriteLine("Equipment ID not found.");
                return false;
            }

            List<IEquipmentObserver> observers =
                subscriptions[equipmentId];

            if (!observers.Contains(observer))
            {
                Console.WriteLine(
                    $"{observer.ObserverName} is not subscribed to {equipmentId}.");

                return false;
            }

            observers.Remove(observer);

            Console.WriteLine(
                $"{observer.ObserverName} unsubscribed from {equipmentId}.");

            return true;
        }

        public void ChangeEquipmentStatus(
            string equipmentId,
            EquipmentStatus newStatus)
        {
            if (!equipmentList.ContainsKey(equipmentId))
            {
                Console.WriteLine("Invalid equipment ID.");
                return;
            }

            Equipment equipment = equipmentList[equipmentId];

            EquipmentStatus previousStatus = equipment.Status;

            if (previousStatus == newStatus)
            {
                Console.WriteLine(
                    "Equipment already has this status. No notification sent.");

                return;
            }

            equipment.Status = newStatus;

            EquipmentStatusNotification notification =
                new EquipmentStatusNotification(
                    equipment.EquipmentId,
                    equipment.EquipmentName,
                    previousStatus,
                    newStatus,
                    DateTime.Now);

            Console.WriteLine("\nEquipment status updated successfully.");

            NotifyObservers(equipmentId, notification);
        }

        private void NotifyObservers(
            string equipmentId,
            EquipmentStatusNotification notification)
        {
            List<IEquipmentObserver> observers =
                subscriptions[equipmentId];

            Console.WriteLine("\n========== NOTIFICATIONS ==========");

            if (observers.Count == 0)
            {
                Console.WriteLine("No observers subscribed to this equipment.");
                return;
            }

            foreach (IEquipmentObserver observer in observers.ToList())
            {
                try
                {
                    observer.Update(notification);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"\n[NOTIFICATION FAILURE] {observer.ObserverName}");

                    Console.WriteLine($"Reason: {ex.Message}");
                }
            }
        }

        public void DisplaySubscriptions()
        {
            Console.WriteLine("\n========== SUBSCRIPTIONS ==========");

            foreach (var equipment in equipmentList.Values)
            {
                Console.WriteLine($"\n{equipment.EquipmentId} - {equipment.EquipmentName}");

                List<IEquipmentObserver> observers =
                    subscriptions[equipment.EquipmentId];

                if (observers.Count == 0)
                {
                    Console.WriteLine("No observers subscribed.");
                    continue;
                }

                foreach (var observer in observers)
                {
                    Console.WriteLine($"- {observer.ObserverName}");
                }
            }
        }
    }
}