#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <windows.h>
#include "../core/engine.h"

#define MAX_INPUT 1024
#define MAX_OUTPUT 8192

int main(int argc, char* argv[]) {
    if (argc < 2) {
        printf("RetroCLI-AI v1.0 - Offline AI Co-Pilot for CMD\n\n");
        printf("Usage: ai [options] [query]\n");
        printf("Options: /help, /stats, /mode\n");
        return 1;
    }

    EngineConfig config = {
        .mode = ENGINE_MODE_ULTRALIGHT,
        .modelPath = NULL,
        .enableSwap = true,
        .enableLogging = false
    };

    if (!Engine_Initialize(&config)) {
        fprintf(stderr, "ERROR: Failed to initialize engine\n");
        return 1;
    }

    char output[MAX_OUTPUT] = {0};
    char query[MAX_INPUT] = {0};
    
    for (int i = 1; i < argc; i++) {
        if (i > 1) strcat(query, " ");
        strcat(query, argv[i]);
    }

    if (!Engine_Infer(query, output, sizeof(output))) {
        fprintf(stderr, "ERROR: Inference failed\n");
        Engine_Shutdown();
        return 1;
    }

    printf("%s", output);
    Engine_Shutdown();
    return 0;
}
