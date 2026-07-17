#ifndef RETROCLI_ENGINE_H
#define RETROCLI_ENGINE_H

#include <stddef.h>
#include <stdbool.h>

#define MINIMUM_RAM_BYTES (32 * 1024 * 1024)

typedef enum {
    ENGINE_MODE_ULTRALIGHT = 0,
    ENGINE_MODE_STANDARD = 1
} EngineMode;

typedef struct {
    EngineMode mode;
    const char* modelPath;
    bool enableSwap;
    bool enableLogging;
} EngineConfig;

typedef struct {
    EngineMode mode;
    bool modelLoaded;
    size_t modelSize;
} ModelState;

typedef struct {
    unsigned long availableRam;
    unsigned long totalRam;
    EngineMode currentMode;
    bool isInitialized;
} EngineStats;

typedef struct {
    void* buffer;
    size_t bufferSize;
    bool initialized;
} MemoryManager;

bool Engine_Initialize(const EngineConfig* config);
bool Engine_Infer(const char* input, char* output, size_t outputSize);
bool Engine_GetStats(EngineStats* stats);
void Engine_Shutdown();

bool MemoryManager_Init(MemoryManager* mgr, EngineMode mode);
void MemoryManager_Cleanup(MemoryManager* mgr);

#endif