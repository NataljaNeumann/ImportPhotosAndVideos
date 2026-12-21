cd /d "%~dp0"
..\CreateMsiFromFolder\CreateMsiFromFolder\bin\Release\CreateMsiFromFolder --releasedir ImportPhotosAndVideos\bin\Release --outputdir ImportPhotosAndVideos.Setup --wixproj ImportPhotosAndVideos.Setup.wixproj --startupproj ImportPhotosAndVideos.csproj --wxsfile ImportPhotosAndVideos.wxs --licencefile license.rtf --applicationname ImportPhotosAndVideos --skippdb yes
pause
