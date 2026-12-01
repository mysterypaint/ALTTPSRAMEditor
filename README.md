# ALTTPSRAMEditor
This tool edits the SRAM data of Zelda: A Link to the Past (SNES). Written in C# using VB.

Releases: https://github.com/mysterypaint/ALTTPSRAMEditor/releases

## Build and test

Use the .NET SDK from `global.json`. Build the complete solution on Windows and run the SRAM regression tests with:

```sh
dotnet build ALTTPSRAMEditor.sln
dotnet test Library.Tests/Library.Tests.csproj
```

The SRAM tests also run on Linux and macOS. Shared build settings live in `Directory.Build.props`, and NuGet versions are managed in `Directory.Packages.props`.
