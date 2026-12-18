@echo off
setlocal

:: Usage: build.bat [destination-bin-dir] [x64^|arm64]
::   Destination defaults to the BINDIR environment variable.
::   Publishes UrlCleaner as a self-contained single-file exe and installs it as <dest>\UrlCleaner.exe
::   Architecture defaults to x64.

set "PROG=UrlCleaner"
set "CONFIG=Release"

set "DEST=%~1"
if "%DEST%"=="" set "DEST=%BINDIR%"

if "%DEST%"=="" (
    echo ERROR: No destination given and BINDIR environment variable is not set.
    goto :usage
)
:: Strip quotes and trailing backslash
set "DEST=%DEST:"=%"
if "%DEST:~-1%"=="\" set "DEST=%DEST:~0,-1%"
if not exist "%DEST%\" (
    echo ERROR: Destination "%DEST%" is not a valid directory.
    goto :usage
)

set "ARCH=%~2"
if "%ARCH%"=="" set "ARCH=x64"
if /i not "%ARCH%"=="x64" if /i not "%ARCH%"=="arm64" (
    echo ERROR: Architecture "%ARCH%" must be x64 or arm64.
    goto :usage
)
set "RID=win-%ARCH%"

where dotnet >nul 2>nul
if errorlevel 1 (
    echo ERROR: dotnet not found. Install the .NET 10 SDK or newer.
    exit /b 1
)

echo Build %CONFIG% %PROG% %RID% and install to "%DEST%"

:: Kill app if running, so the exe can be replaced
taskkill /IM %PROG%.exe /F 2>nul

pushd "%~dp0"

echo ---- Clean %PROG%
if exist obj rmdir /s /q obj
if exist bin rmdir /s /q bin
if exist "artifacts\%RID%" rmdir /s /q "artifacts\%RID%"

echo ---- Publish %CONFIG% %PROG% %RID%
dotnet publish "%PROG%.csproj" -c %CONFIG% -r %RID% --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:DebugType=none -p:DebugSymbols=false -o "artifacts\%RID%" -nologo -verbosity:minimal
if errorlevel 1 (
    echo ERROR: dotnet publish failed.
    popd
    exit /b 1
)
if not exist "artifacts\%RID%\%PROG%.exe" (
    echo ERROR: Failed to build artifacts\%RID%\%PROG%.exe
    popd
    exit /b 1
)

echo ---- Copy to "%DEST%"
copy /Y "artifacts\%RID%\%PROG%.exe" "%DEST%\%PROG%.exe"
if errorlevel 1 (
    echo ERROR: Copy failed.
    popd
    exit /b 1
)
popd

:: Play happy tone
rundll32 user32.dll,MessageBeep
exit /b 0

:usage
echo.
echo Usage: build.bat ^<destination-bin-dir^> [x64^|arm64]
echo    or set BINDIR to an existing directory and run build.bat with no arguments.
exit /b 1
