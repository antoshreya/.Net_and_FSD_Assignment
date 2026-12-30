
# EquipWatch – Industrial Equipment Status Monitoring

## Project Overview

EquipWatch is a C# console application that monitors industrial equipment status using the Observer Design Pattern.

The system monitors two equipment units:

- EQ101 – Hydraulic Press
- EQ102 – Packaging Conveyor

## Design Pattern

Behavioral Design Pattern – Observer Pattern.

The EquipmentMonitor acts as the Publisher. Different observer classes subscribe to the publisher and receive notifications whenever equipment status changes.

## Observers

1. Maintenance Team – Receives alerts for Warning and Stopped statuses.
2. Production Dashboard – Displays every status change.
3. Audit Department – Stores all status changes in memory.
4. Safety Department – Displays safety messages for Stopped and Under Maintenance statuses.
5. Failing Observer – Used to test notification failure handling.

## Features

- Display equipment statuses.
- Subscribe observers to equipment.
- Unsubscribe observers from equipment.
- Change equipment status.
- Prevent duplicate subscriptions.
- Support multiple equipment subscriptions.
- Display current subscriptions.
- Display audit history.
- Handle observer failures without stopping other notifications.

## Technologies

- C#
- .NET 10
- Visual Studio 2026
- Observer Design Pattern

## How to Run

1. Open the project in Visual Studio.
2. Build the project.
3. Run the application.
4. Select an option from the EquipWatch menu.

## Design Benefits

The Observer Pattern provides loose coupling between the publisher and observers.

The publisher does not depend on specific observer classes. New observers can be added by implementing the IEquipmentObserver interface.
