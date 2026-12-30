
namespace EquipWatch.Models
{
    public class Equipment
    {
        public string EquipmentId { get; set; }

        public string EquipmentName { get; set; }

        public EquipmentStatus Status { get; set; }

        public Equipment(
            string equipmentId,
            string equipmentName,
            EquipmentStatus status)
        {
            EquipmentId = equipmentId;
            EquipmentName = equipmentName;
            Status = status;
        }
    }
}
