
using FacilityCare.Configuration;

namespace FacilityCare.Modules
{
    public class MaintenanceModule
    {
        private readonly FacilityConfiguration _configuration;

        public MaintenanceModule()
        {
            _configuration = FacilityConfiguration.Instance;
        }

        public FacilityConfiguration ConfigurationReference
        {
            get { return _configuration; }
        }

        public void DisplayStatus()
        {
            Console.WriteLine("\n========== MAINTENANCE MODULE ==========");

            Console.WriteLine(
                $"Maintenance Mode: {(_configuration.MaintenanceMode ? "Enabled" : "Disabled")}");

            Console.WriteLine("========================================");
        }

        public void UpdateMaintenanceMode(bool enabled)
        {
            _configuration.SetMaintenanceMode(enabled);

            Console.WriteLine(
                $"Maintenance mode is now {(enabled ? "Enabled" : "Disabled")}.");
        }
    }
}
