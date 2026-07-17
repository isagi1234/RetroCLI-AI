#include "engine.h"
#include <windows.h>
#include <stdio.h>
#include <string.h>
#include <stdlib.h>

static MemoryManager g_memManager;
static ModelState g_modelState;
static bool g_initialized = false;

bool Engine_Initialize(const EngineConfig* config) {
    if (g_initialized) return true;

    MEMORYSTATUS memStatus;
    GlobalMemoryStatus(&memStatus);
    printf("[RetroCLI] Available RAM: %lu MB\n", memStatus.dwAvailPhys / 1024 / 1024);

    if (!MemoryManager_Init(&g_memManager, config->mode)) {
        fprintf(stderr, "[ERROR] Failed to initialize memory manager\n");
        return false;
    }

    if (memStatus.dwAvailPhys < 100 * 1024 * 1024) {
        printf("[RetroCLI] Switching to Ultra-Light Mode\n");
        g_modelState.mode = ENGINE_MODE_ULTRALIGHT;
    } else {
        printf("[RetroCLI] Using Standard Mode\n");
        g_modelState.mode = ENGINE_MODE_STANDARD;
    }

    g_initialized = true;
    return true;
}

bool Engine_Infer(const char* input, char* output, size_t outputSize) {
    if (!g_initialized || !input || !output) return false;

    MEMORYSTATUS memStatus;
    GlobalMemoryStatus(&memStatus);

    if (memStatus.dwAvailPhys < MINIMUM_RAM_BYTES) {
        printf("[WARNING] Critical memory pressure\n");
    }

    snprintf(output, outputSize, 
        "[RetroCLI-AI]\nQuery: %s\nMode: %s\nStatus: Ready\n",
        input,
        g_modelState.mode == ENGINE_MODE_ULTRALIGHT ? "Ultra-Light" : "Standard");

    return true;
}

bool Engine_GetStats(EngineStats* stats) {
    if (!stats) return false;

    MEMORYSTATUS memStatus;
    GlobalMemoryStatus(&memStatus);

    stats->availableRam = memStatus.dwAvailPhys;
    stats->totalRam = memStatus.dwTotalPhys;
    stats->currentMode = g_modelState.mode;
    stats->isInitialized = g_initialized;

    return true;
}

void Engine_Shutdown() {
    if (!g_initialized) return;
    MemoryManager_Cleanup(&g_memManager);
    g_initialized = false;
    printf("[RetroCLI] Engine shutdown complete\n");
}
