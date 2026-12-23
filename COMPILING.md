# Compiling Better Audio

## Requirements

- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/community/) (or Build Tools for Visual Studio 2022) with the **.NET desktop development** workload
- [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48)
- Windows 10 or Windows 11 SDK
- [NuGet CLI](https://www.nuget.org/downloads)

## Build Steps

1. Clone the repository:
   ```powershell
   git clone https://github.com/baigsf/better-audio.git
   cd better-audio
   ```
2. Restore NuGet packages:
   ```powershell
   nuget restore BetterAudio.sln
   ```
3. Build the Release executable:
   ```powershell
   msbuild BetterAudio\BetterAudio.csproj /p:Configuration=Release /p:Platform=x86 /m
   ```
4. The standalone executable is output to `Build\Release\BetterAudio.exe`.
