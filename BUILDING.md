# Building RetroCLI-AI from Source

## Prerequisites

### For CLI (C Core)
- **MinGW-w64** (i686-w64-mingw32)
- Download: https://sourceforge.net/projects/mingw-w64/files/
- Target: i686 (32-bit for maximum compatibility)

### For GUI (C# / Windows Forms)
- **.NET Framework 4.0+** or **Visual Studio 2010+**

## Build Instructions

### Quick Build (Windows)

```batch
cd build
build.bat
```

### Installation

```batch
install.bat
```

## Compiler Flags

- `-m32`: Compile as 32-bit (i686)
- `-O2`: Optimization level 2
- `-Wall`: Enable all warnings
- `-std=c99`: C99 standard
- `-D_WINDOWS`: Windows-specific definitions
- `-luser32 -lkernel32 -lshell32`: Link Windows libraries
