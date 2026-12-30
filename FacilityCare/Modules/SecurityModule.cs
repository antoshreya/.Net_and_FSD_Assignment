
using FacilityCare.Configuration;

namespace FacilityCare.Modules
{
    public class SecurityModule
    {
        private readonly FacilityConfiguration _configuration;

        public SecurityModule()
        {
            _configuration = FacilityConfiguration.Instance;
        }

        public FacilityConfiguration ConfigurationReference
        {
            get { return _configuration; }
        }

        public void DisplayStatus()
        {
            Console.WriteLine("\n============== SECURITY MODULE ==============");

            Console.WriteLine(
                $"Facility Name: {_configuration.FacilityName}");

            Console.WriteLine(
                $"Security Desk Extension: {_configuration.SecurityDeskExtension}");

            Console.WriteLine(
                $"Maintenance Mode: {(_configuration.MaintenanceMode ? "Enabled" : "Disabled")}");

            Console.WriteLine("=============================================");
        }
    }
}
