
# FacilityCare Class Diagram

```mermaid
classDiagram

    class FacilityConfiguration {
        -static Lazy~FacilityConfiguration~ _instance
        -FacilityConfiguration()
        +static Instance
        +FacilityName
        +MaximumVisitorCapacity
        +MaintenanceMode
        +SecurityDeskExtension
        +TryUpdateVisitorCapacity()
        +SetMaintenanceMode()
        +DisplayConfiguration()
    }

    class VisitorManagement {
        -FacilityConfiguration _configuration
        +DisplayStatus()
    }

    class MaintenanceModule {
        -FacilityConfiguration _configuration
        +DisplayStatus()
        +UpdateMaintenanceMode()
    }

    class SecurityModule {
        -FacilityConfiguration _configuration
        +DisplayStatus()
    }

    VisitorManagement --> FacilityConfiguration : uses Instance
    MaintenanceModule --> FacilityConfiguration : uses Instance
    SecurityModule --> FacilityConfiguration : uses Instance
```
