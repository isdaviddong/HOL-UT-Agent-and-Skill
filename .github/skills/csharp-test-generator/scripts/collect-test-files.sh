#!/usr/bin/env bash
set -euo pipefail

echo "[INFO] Source files (.cs)"
find ./src -type f -name "*.cs" | sort

echo ""
echo "[INFO] Test files (.cs)"
find ./tests -type f -name "*.cs" | sort
