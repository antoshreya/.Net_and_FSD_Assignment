using System;
using EquipWatch.Models;

namespace EquipWatch.Observers
{
    public class EquipmentStatusNotification
    {
        public string EquipmentId { get; set; }
        public string EquipmentName { get; set; }
        public EquipmentStatus PreviousStatus { get; set; }
        public EquipmentStatus NewStatus { get; set; }
        public DateTime EventTimestamp { get; set; }

        public EquipmentStatusNotification(
            string equipmentId,
            string equipmentName,
            EquipmentStatus previousStatus,
            EquipmentStatus newStatus,
            DateTime eventTimestamp)
        {
            EquipmentId = equipmentId;
            EquipmentName = equipmentName;
            PreviousStatus = previousStatus;
            NewStatus = newStatus;
            EventTimestamp = eventTimestamp;
        }
    }
}