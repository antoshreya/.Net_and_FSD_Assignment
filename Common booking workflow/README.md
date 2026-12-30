# TravelDesk – Corporate Travel Booking Integration

## Project Overview

TravelDesk is a C# console application that integrates an existing
hotel booking provider with a simulated legacy hotel provider.

The project demonstrates the Adapter Design Pattern.

## Design Pattern

Structural Design Pattern – Adapter Pattern.

The LegacyHotelAdapter converts the application's booking request
into the legacy provider's required format.

It also converts the legacy response into the common application
response format.

## Technologies

- C#
- .NET 10
- Visual Studio 2026
- Adapter Design Pattern

## Providers

### 1. Internal Hotel Provider

Uses the common TravelDesk booking request and response.

### 2. Legacy Hotel Provider

Uses a different request and response format.

The LegacyHotelAdapter connects this provider to the application's
existing booking contract.

## Adapter Conversions

| Application Format | Legacy Format |
|--------------------|---------------|
| yyyy-MM-dd         | yyyyMMdd      |
| Standard           | STD           |
| Deluxe             | DLX           |
| INR                | Integer paise |

## Features

1. Book using internal provider.
2. Book using legacy provider.
3. Display successful booking history.
4. Validate booking details.
5. Convert legacy request formats.
6. Normalize legacy responses.
7. Handle unavailable hotels and invalid requests.

## How to Run

1. Open the project in Visual Studio.
2. Build the project.
3. Run the application.
4. Select a menu option.
5. Enter the booking details.

## Legacy Provider Rules

- H101 is available.
- H102 is unavailable.
- Unknown hotel codes return result code 2.
- Standard room uses STD.
- Deluxe room uses DLX.
- Booking amounts are represented in paise.

## Why Adapter Pattern?

The legacy provider uses a different interface from the
TravelDesk application.

The Adapter allows the existing booking workflow to use the
legacy provider without modifying the provider's public contract
or adding legacy-specific conversions to the common workflow.

## Benefits

- Loose coupling.
- Reusable booking workflow.
- Centralized format conversion.
- Easier integration of additional providers.
- Easier maintenance and testing.