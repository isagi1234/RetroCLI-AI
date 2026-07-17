#include <windows.h>
#include <stdio.h>
#include <stdlib.h>
#include "../core/engine.h"

bool MemoryManager_Init(MemoryManager* mgr, EngineMode mode) {
    if (!mgr) return false;

    mgr->bufferSize = (mode == ENGINE_MODE_ULTRALIGHT) 
        ? (50 * 1024 * 1024)
        : (500 * 1024 * 1024);

    mgr->buffer = malloc(mgr->bufferSize);
    if (!mgr->buffer) {
        fprintf(stderr, "[ERROR] Failed to allocate memory buffer\n");
        return false;
    }

    mgr->initialized = true;
    printf("[Memory] Allocated %zu MB buffer\n", mgr->bufferSize / 1024 / 1024);
    return true;
}

void MemoryManager_Cleanup(MemoryManager* mgr) {
    if (!mgr || !mgr->initialized) return;
    if (mgr->buffer) {
        free(mgr->buffer);
        mgr->buffer = NULL;
    }
    mgr->initialized = false;
}
