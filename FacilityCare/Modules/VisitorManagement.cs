
using FacilityCare.Configuration;

namespace FacilityCare.Modules
{
    public class VisitorManagement
    {
        private readonly FacilityConfiguration _configuration;

        public VisitorManagement()
        {
            _configuration = FacilityConfiguration.Instance;
        }

        // Expose reference for identity verification
        public FacilityConfiguration ConfigurationReference
        {
            get { return _configuration; }
        }

        public void DisplayStatus()
        {
            Console.WriteLine("\n========== VISITOR MANAGEMENT ==========");

            Console.WriteLine(
                $"Maximum Visitor Capacity: {_configuration.MaximumVisitorCapacity}");

            if (_configuration.MaintenanceMode)
            {
                Console.WriteLine(
                    "New Visitor Registration: UNAVAILABLE");
            }
            else
            {
                Console.WriteLine(
                    "New Visitor Registration: AVAILABLE");
            }

            Console.WriteLine("========================================");
        }
    }
}
