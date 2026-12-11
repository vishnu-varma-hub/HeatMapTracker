# HeatMap Tracker (.NET MAUI)

Tracks the user's GPS position, saves every fix to SQLite, and shows the saved points as a heat map on the .NET MAUI Map control.

## Structure

| Folder | Purpose |
|---|---|
| `Models/` | `LocationRecord` – SQLite table row |
| `Data/` | `LocationRepository` – SQLite access (sqlite-net-pcl) |
| `Services/` | `LocationTrackingService` – GPS listener that saves fixes |
| `Helpers/` | `HeatMapCalculator` – grid binning + heat colour gradient |
| `Controls/` | `HeatMap` – extends `Microsoft.Maui.Controls.Maps.Map` with a heat layer |
| `ViewModels/` | `MainViewModel` – MVVM logic |
| `Views/` | `MainPage` – UI |
| `Platforms/Android/AndroidManifest.xml` | Android manifest (permissions, Maps key) |
| `Platforms/iOS/Info.plist` | iOS manifest (location usage text) |

## Run

1. Install Visual Studio 2022 (17.14+) or 2026 with the **.NET MAUI** workload (.NET 10).
2. Android: put your Google Maps API key in `Platforms/Android/AndroidManifest.xml`.
3. Select an Android emulator/device (or iOS on Mac) and press **Run**.
4. Tap **Start Tracking** and move around (in the emulator use *Extended controls → Location → Routes* to simulate a walk).

> MAUI Maps does not support Windows, so the Windows target is not included.
