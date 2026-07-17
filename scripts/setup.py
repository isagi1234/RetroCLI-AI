#!/usr/bin/env python3
"""
RetroCLI-AI Model Downloader & Setup
Downloads and prepares quantized models for offline use
"""

import os
import sys
import json
from pathlib import Path

MODELS = {
    'ultra-light': {
        'name': 'Tiny Markov Vocabulary',
        'size': '5 MB',
        'description': 'Pre-built Markov chain vocabulary and patterns for legacy systems',
    },
    'standard': {
        'name': 'Q2_K 0.5B Model',
        'size': '250 MB',
        'description': 'Highly quantized 0.5B parameter model for standard systems',
    }
}

def print_welcome():
    print("="*60)
    print("RetroCLI-AI Model Downloader & Setup")
    print("="*60)
    print()

def list_models():
    print("Available Models:\n")
    for key, model in MODELS.items():
        print(f"  [{key.upper()}]")
        print(f"    Name: {model['name']}")
        print(f"    Size: {model['size']}")
        print(f"    Description: {model['description']}")
        print()

def setup_directories():
    Path('models').mkdir(exist_ok=True)
    Path('data').mkdir(exist_ok=True)
    Path('.retrocli').mkdir(exist_ok=True)
    print("[Setup] Directories created")

def main():
    print_welcome()
    setup_directories()
    
    if len(sys.argv) < 2:
        print("Usage: setup.py [list|download <model>]\n")
        list_models()
        return 0

    command = sys.argv[1].lower()

    if command == 'list':
        list_models()
    elif command == 'download':
        if len(sys.argv) < 3:
            print("ERROR: Please specify a model to download")
            print("Available models: ultra-light, standard")
            return 1
        model_key = sys.argv[2].lower()
        if model_key in MODELS:
            print(f"[Download] Preparing {model_key} model...")
            print(f"In production, this would download: {MODELS[model_key]['name']}")
            return 0
        else:
            print(f"ERROR: Unknown model '{model_key}'")
            return 1
    else:
        print(f"ERROR: Unknown command '{command}'")
        return 1

if __name__ == '__main__':
    sys.exit(main())
