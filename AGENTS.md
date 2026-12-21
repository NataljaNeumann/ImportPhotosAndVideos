# ImportPhotosAndVideos project notes

Read [.github/copilot-instructions.md](.github/copilot-instructions.md) and
[the C# coding guidelines](.github/instructions/coding.instructions.md) before
editing C# files. The guidelines cover naming, English XML documentation,
localization, resource management, tests, GUI test documentation and licensing.
The license file at the repository root is `LICENSE.TXT`.

## Project layout

- `ImportPhotosAndVideos.sln` contains one .NET Framework 4.8 Windows Forms project.
  Build Debug and Release for Any CPU with Visual Studio MSBuild. The classic
  project lists source files explicitly. The Windows Portable Devices COM interfaces
  are declared in C# under `ImportPhotosAndVideos/PortableDevice/`.
- Within `ImportPhotosAndVideos/`, the main dialog, its designer and its resources
  are in `Forms/ImportPhotosAndVideosForm.cs`, `Forms/ImportPhotosAndVideosForm.Designer.cs`
  and `Forms/ImportPhotosAndVideosForm.resx`. The dialog loads
  `Images/ImportPhotosAndVideosSideImage.jpg` relative to the application startup
  directory. MSBuild copies the image to the same relative path in the output.
- The device selector uses `Controls/ComboBoxItem.cs` and `DeviceItemRenderer.cs`
  in the project directory. GUI test steps are in `ImportPhotosAndVideos/GuiTests.html`.
  The metadata reader documentation is in `ImportPhotosAndVideos/ImportDestinaion/MediaMetadata.md`.
- Under `ImportPhotosAndVideos/`, both transfer implementations are in
  `FileTransfer/`. Import planning, history, folder settings, streams and cleanup
  are in `ImportDestinaion/` (repository spelling). Device discovery is in
  `PortableDevice/` and file grouping is in `MediaFile/`.
- The user maintains `SavedInfo/Block.cs` and `SavedInfo/SavedInfo.cs` in another
  project with its own tests. Leave those two files unchanged.
- `TransferTests.cs` at the repository root is a standalone test harness outside
  the solution. A solution build does not compile or run it. When compiling the
  harness from the project directory, include `Controls/ComboBoxItem.cs`.
