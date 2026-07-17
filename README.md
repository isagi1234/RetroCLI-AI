# RetroCLI-AI

**Offline Local AI Co-Pilot for Legacy Windows CMD Environments**

A production-ready system architecture blueprint for running AI inference locally on severely resource-constrained legacy hardware (Windows XP+), with full backward compatibility and zero internet dependency.

## Features

✅ **Dual-Mode Engine**
- Ultra-Light Mode: Markov chain + Tiny-RNN (~15-45MB RAM)
- Standard Mode: Quantized SLM via GGML (~350-600MB RAM)

✅ **Native C/C++ Core**
- Compiled via MinGW (i686-w64-mingw32 for XP compatibility)
- Memory-mapped I/O with custom page swapping
- Zero heavy runtime dependencies

✅ **Windows CMD Integration**
- Seamless pipe-line integration
- Batch scripting framework
- AI-driven command generation

✅ **GUI & CLI Interfaces**
- Native Windows Forms GUI
- Command-line interface
- Real-time output streaming
- Hardware monitoring dashboard

✅ **Air-Gapped Operation**
- 100% offline execution
- No cloud connectivity required
- Ideal for legacy industrial/medical systems

## Quick Start

### Installation

```cmd
cd RetroCLI-AI
run install.bat
```

### Using CLI

```cmd
ai "How do I find hidden files?"
ai help attrib "make files read only"
ai script "backup my documents"
```

### Using GUI

```cmd
retrocli-gui.exe
```

## System Requirements

### Ultra-Light Mode (Legacy Tier)
- **OS:** Windows XP SP3+
- **CPU:** Pentium III/IV
- **RAM:** 512MB minimum
- **Storage:** 50MB
- **GPU:** None required

### Standard Mode (Baseline Tier)
- **OS:** Windows XP SP3 - Windows 11
- **CPU:** Pentium D / Dual-Core+
- **RAM:** 1GB minimum
- **Storage:** 500MB-2GB
- **GPU:** Optional (1GB VRAM)

## Architecture

See `ARCHITECTURE.md` for detailed system design.

## Building from Source

```cmd
cd build
build.bat
```

Requirements:
- MinGW (i686-w64-mingw32)
- Visual Studio Build Tools (optional)
- Python 3.8+ (for build scripts)

## Project Structure

```
RetroCLI-AI/
├── src/
│   ├── core/              # C/C++ core engine
│   ├── cli/               # Command-line interface
│   ├── gui/               # Windows Forms GUI
│   ├── models/            # Model integration
│   └── utils/             # Utilities & helpers
├── build/                 # Build scripts
├── models/                # Model files (quantized)
├── docs/                  # Documentation
├── dist/                  # Distribution packages
└── scripts/               # Utility scripts
```

## Documentation

- **ARCHITECTURE.md** - Detailed system design
- **BUILDING.md** - Compilation guide
- **USAGE.md** - Comprehensive usage guide

## License

MIT License - See LICENSE file