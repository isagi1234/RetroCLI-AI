# RetroCLI-AI Usage Guide

## Command-Line Interface

### Basic Usage

```cmd
ai "your query here"
```

### Command Flags

#### `/help` - Get Help
```cmd
ai /help
ai /help attrib
```

#### `/stats` - Show Engine Statistics
```cmd
ai /stats
```

#### `/mode` - Display Current Mode
```cmd
ai /mode
```

### Examples

#### Example 1: Finding Files
```cmd
C:\> ai "find all txt files"
```

#### Example 2: System Information
```cmd
C:\> ai "show system information"
```

## Graphical User Interface

### Launching GUI
```cmd
retrocli-gui.exe
```

## Performance Tips

1. On low-RAM systems, close unnecessary applications
2. First response includes model loading
3. Enable swap for 32-bit systems
4. Batch requests have better throughput
