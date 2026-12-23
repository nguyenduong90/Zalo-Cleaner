@echo off
cd /d "%~dp0"
"%windir%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /target:winexe /platform:anycpu /optimize+ /win32icon:Z.ico /out:ZaloCleaner-1.1.1.exe Cleaner.cs


