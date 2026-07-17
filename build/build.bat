@echo off
REM RetroCLI-AI Build Script
setlocal enabledelayedexpansion

echo =========================================
echo RetroCLI-AI Build System
echo =========================================

where gcc >nul 2>nul
if errorlevel 1 (
    echo ERROR: MinGW/GCC not found in PATH
    exit /b 1
)

echo.
echo Compiling C/C++ core...

set COMPILER=gcc
set CFLAGS=-m32 -O2 -Wall -std=c99 -D_WINDOWS -DWIN32
set LDFLAGS=-m32 -luser32 -lkernel32 -lshell32
set OUTPUT_DIR=..\dist

if not exist %OUTPUT_DIR% mkdir %OUTPUT_DIR%

echo [1/3] Compiling engine core...
%COMPILER% %CFLAGS% -c .\..\src\core\engine.c -o engine.o
if errorlevel 1 (
    echo ERROR: Failed to compile engine.c
    exit /b 1
)

echo [2/3] Compiling memory manager...
%COMPILER% %CFLAGS% -c .\..\src\utils\memory.c -o memory.o
if errorlevel 1 (
    echo ERROR: Failed to compile memory.c
    exit /b 1
)

echo [3/3] Linking executable...
%COMPILER% %LDFLAGS% engine.o memory.o .\..\src\cli\main.c -o %OUTPUT_DIR%\ai.exe
if errorlevel 1 (
    echo ERROR: Failed to link executable
    exit /b 1
)

echo.
echo =========================================
echo Build Complete!
echo =========================================
echo Output: %OUTPUT_DIR%\ai.exe
