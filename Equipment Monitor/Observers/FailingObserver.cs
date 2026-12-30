namespace EquipWatch.Observers
{
    public class FailingObserver : IEquipmentObserver
    {
        public string ObserverName => "Failing Observer";

        public void Update(EquipmentStatusNotification notification)
        {
            throw new Exception(
                "Simulated failure while processing equipment notification.");
        }
    }
}