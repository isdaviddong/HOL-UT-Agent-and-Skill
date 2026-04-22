#!/usr/bin/env bash
set -euo pipefail

SOLUTION="${1:-./DemoApp.sln}"

echo "[INFO] Running dotnet test for solution: ${SOLUTION}"
if [ ! -f "$SOLUTION" ]; then
  echo "[ERROR] Solution file not found: ${SOLUTION}" >&2
  exit 1
fi

dotnet test "$SOLUTION" --nologo --verbosity minimal
