@echo off

call :colored "Starting build!" Blue

dotnet restore
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishReadyToRun=false

call :colored "Build is successful, in kohya-ss_workspace_WPFver\bin\Release\net10.0-windows\win-x64\publish\" Green
cd kohya-ss_workspace_WPFver\bin\Release\net10.0-windows\win-x64\publish
explorer .
pause >nul
exit

:colored
%Windir%\System32\WindowsPowerShell\v1.0\Powershell.exe write-host -foregroundcolor %2 %1
