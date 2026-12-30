
namespace FacilityCare.Configuration
{
    public sealed class FacilityConfiguration
    {
        // Single shared instance with thread-safe initialization
        private static readonly Lazy<FacilityConfiguration> _instance =
            new Lazy<FacilityConfiguration>(() => new FacilityConfiguration());

        // Public access to the shared instance
        public static FacilityConfiguration Instance
        {
            get { return _instance.Value; }
        }

        // Private constructor prevents external object creation
        private FacilityConfiguration()
        {
            FacilityName = "Harmony Business Park";
            MaximumVisitorCapacity = 150;
            MaintenanceMode = false;
            SecurityDeskExtension = 101;
        }

        // Configuration properties
        public string FacilityName { get; private set; }

        public int MaximumVisitorCapacity { get; private set; }

        public bool MaintenanceMode { get; private set; }

        public int SecurityDeskExtension { get; private set; }

        // Update visitor capacity with validation
        public bool TryUpdateVisitorCapacity(int capacity, out string message)
        {
            if (capacity < 1 || capacity > 500)
            {
                message = "Invalid capacity! Enter a value between 1 and 500.";
                return false;
            }

            MaximumVisitorCapacity = capacity;

            message = "Visitor capacity updated successfully.";
            return true;
        }

        // Update maintenance mode
        public void SetMaintenanceMode(bool enabled)
        {
            MaintenanceMode = enabled;
        }

        // Display current configuration
        public void DisplayConfiguration()
        {
            Console.WriteLine("\n========== FACILITY CONFIGURATION ==========");
            Console.WriteLine($"Facility Name: {FacilityName}");
            Console.WriteLine($"Maximum Visitor Capacity: {MaximumVisitorCapacity}");
            Console.WriteLine($"Maintenance Mode: {(MaintenanceMode ? "Enabled" : "Disabled")}");
            Console.WriteLine($"Security Desk Extension: {SecurityDeskExtension}");
            Console.WriteLine("============================================");
        }
    }
}
