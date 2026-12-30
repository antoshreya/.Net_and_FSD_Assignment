namespace EquipWatch.Observers
{
    public interface IEquipmentObserver
    {
        string ObserverName { get; }

        void Update(EquipmentStatusNotification notification);
    }
}