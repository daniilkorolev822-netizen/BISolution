dotnet publish BISolution.AdministrationUI -r win-x64 -o "C:\BISolution" /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
dotnet publish BISolution.CLI -r win-x64 -o "C:\BISolution" /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true

pause