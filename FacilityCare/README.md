
# FacilityCare - Singleton Design Pattern

## Project Overview

FacilityCare is a .NET 10 console application that demonstrates
the Singleton creational design pattern.

The application manages centralized facility configuration
settings shared by three independent modules:

1. Visitor Management
2. Maintenance
3. Security

## Initial Configuration

| Setting | Initial Value |
|---|---|
| Facility Name | Harmony Business Park |
| Maximum Visitor Capacity | 150 |
| Maintenance Mode | Disabled |
| Security Desk Extension | 101 |

## Technologies Used

- C#
- .NET 10
- Visual Studio 2026
- Singleton Design Pattern
- Lazy<T>
- Task Parallel Library

## Design Implementation

FacilityConfiguration is implemented as a Singleton class.

The constructor is private, preventing external object creation.

The Lazy<T> class provides thread-safe initialization.

All three modules independently access the same
FacilityConfiguration.Instance.

ReferenceEquals is used to verify that the modules
share the exact same object.

## Functional Features

1. Display facility configuration.
2. Change maximum visitor capacity.
3. Enable or disable maintenance mode.
4. Display visitor management status.
5. Display security status.
6. Verify shared instance identity and concurrent access.
7. Exit application.

Visitor capacity must be between 1 and 500.

## How to Run

Open the project terminal and execute:

```powershell
dotnet restore
dotnet build
dotnet run
```

## Fresh-process concurrency test

Run:

```powershell
dotnet run --no-build -- --concurrency-test
```

This test starts 20 concurrent tasks before the Singleton
has been initialized in that process.

## Original Problem

Previously, each module created its own configuration object.

This caused duplicate settings and inconsistent values
when administrators updated facility information.

## Singleton Solution

Singleton ensures that all modules access one shared
configuration object within the running application process.

Changes are immediately visible to all modules.

## Limitation

Singleton works within one application process.

If FacilityCare runs on multiple servers or processes,
each process creates its own Singleton instance.

A centralized database or distributed configuration
service would be required to share settings across servers.
