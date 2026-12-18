@echo off

set prog=urlCleaner

call ..\dev-setup.bat

:: pushd %prog% 
 
@echo ---- Clean Release %prog% 
"%msbuild%" "%prog%.sln" /t:Clean
lldu -sum obj bin 
rmdir /s obj  2> nul
rmdir /s bin  2> nul

:: popd