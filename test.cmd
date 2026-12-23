@echo off
cd /d "%~dp0"
"%windir%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /target:winexe /out:CleanerDummy.exe Dummy.cs || exit /b 1
"%windir%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /main:Tests /win32icon:Z.ico /out:Tests.exe Cleaner.cs Tests.cs && Tests.exe

