# Contributing to RetroCLI-AI

Thank you for your interest in contributing to RetroCLI-AI!

## Development Setup

1. Clone the repository:
```bash
git clone https://github.com/isagi1234/RetroCLI-AI.git
cd RetroCLI-AI
```

2. Install dependencies:
   - MinGW for C/C++ development
   - .NET Framework for GUI
   - Python 3.8+ for scripts

3. Build the project:
```bash
cd build
build.bat
```

## Code Style

### C/C++ Code
- Use K&R style braces
- 4-space indentation
- Function names in snake_case
- Constants in UPPER_CASE
- Prefix static functions with `_`

```c
bool Engine_Initialize(const EngineConfig* config) {
    if (!config) {
        return false;
    }
    // Implementation
    return true;
}
```

### C# Code
- Use PascalCase for classes and methods
- Use camelCase for variables
- 4-space indentation

```csharp
public class MainForm : Form {
    private string queryHistory;
    
    private void SubmitQuery(string query) {
        // Implementation
    }
}
```

## Commit Guidelines

- Write clear, descriptive commit messages
- Reference issues when applicable
- Keep commits focused and atomic
- Use present tense ("Add feature" not "Added feature")

Example:
```
Add smart help system for CMD commands

Implements natural language to CMD command translation.
Supports intent classification and flag suggestions.

Closes #123
```

## Pull Request Process

1. Create a feature branch:
```bash
git checkout -b feature/my-feature
```

2. Make your changes and commit

3. Push to your fork:
```bash
git push origin feature/my-feature
```

4. Open a Pull Request with:
   - Clear description of changes
   - Reference to related issues
   - Testing instructions

## Testing

- Test on Windows XP (or XP VM) when possible
- Test on both x86 and x64 systems
- Verify memory usage on low-RAM systems
- Test GUI on different screen resolutions

## Documentation

- Update README.md for user-facing changes
- Update code comments for implementation details
- Keep ARCHITECTURE.md current
- Add examples to USAGE.md

## Areas for Contribution

### High Priority
- [ ] Smart Help System (AI intent classification)
- [ ] Script Sandbox & Validator
- [ ] System Monitor integration
- [ ] Batch Script Debugger

### Medium Priority
- [ ] Registry Manager
- [ ] Backup Manager
- [ ] Environment Variable Analyzer
- [ ] Text UI Framework

### Lower Priority
- [ ] Plugin System
- [ ] Network Tools
- [ ] Security Audit
- [ ] GUI Enhancements

## Reporting Issues

When reporting bugs, include:
- Windows version
- Available RAM
- Steps to reproduce
- Expected vs actual behavior
- Error messages or logs

## Questions?

Open an issue or start a discussion in the repository.

Thank you for contributing to RetroCLI-AI! 🚀
