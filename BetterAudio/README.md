# Better Audio Architecture Notes

- **Entry point**: `Program.cs` registers the embedded assembly resolver (bundling `Newtonsoft.Json.dll` into the standalone `BetterAudio.exe`) before initializing WPF `App.xaml`.
- **Audio Engine**: `DataModel/WindowsAudio/` wraps Windows Core Audio (`MMDeviceAPI` & `AudioPolicyConfigFactory`) for per-app volume control, peak meters, and playback device routing.
- **UI & Theming**: `UI/Themes/` and `UI/Views/` provide native Windows Light, Dark, High-Contrast, and Acrylic flyout and mixer experiences.
- **Settings**: Stored locally in `HKCU\Software\BetterAudio` via `DataModel/Storage/Internal/RegistrySettingsBag.cs`.
