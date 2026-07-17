# RetroCLI-AI System Architecture

## 1. System Architecture & Dual-Mode Engine

To survive on legacy hardware, the system bypasses heavy runtimes and uses a unified **C/C++ core compiled via MinGW** targeting the `i686-w64-mingw32` toolchain for XP compatibility.

```
+-------------------------------------------------------------+
|               Windows CMD.EXE (User Interface)              |
+-------------------------------------------------------------+
       ^
       | STDOUT (Text)
       |
+-------------------------------------------------------------+
|            RetroCLI Wrapper (Batch / Tiny C Stub)           |
+-------------------------------------------------------------+
                               | IPC Pipe / Shared File
                               v
+-------------------------------------------------------------+
|         Modular Core Engine (Native C/C++ Executable)       |
|  - GGML/llama.cpp backend stripped to bare essentials       |
|  - Custom Virtual Memory / Swap Manager                     |
+-------------------------------------------------------------+
              |                                 |
              v (Ultra-Light Mode)              v (Standard Mode)
    +-------------------+             +-------------------+
    | Tiny-RNN / Markov |             | Quantized SLM     |
    | ~15MB RAM         |             | (e.g., Q2_K 0.5B) |
    +-------------------+             +-------------------+
```

## 2. Memory Optimization & Storage Strategy

### Memory-Mapped I/O with Custom Page Swapping

- Model layers dynamically paged into physical memory
- Immediately released after computation
- Custom `.rcswap` binary swap file
- Avoids fragmentation on legacy systems

## 3. Fail-Safe Routines & System Stability

### OOM Watchdog

Before every inference step, memory availability is checked against minimum thresholds.

### Fault-Tolerant Rollbacks

Automatic recovery on command failure or system pressure.

## 4. Use Cases

- **Industrial Legacy Systems:** Medical devices, manufacturing equipment
- **Air-Gapped Environments:** No internet connectivity required
- **Low-Power Terminals:** Field laptops, remote monitoring stations
- **Offline Documentation:** Smart help for CMD commands