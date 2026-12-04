#!/usr/bin/env bash
set -euo pipefail

output=$(dotnet list package --vulnerable --include-transitive 2>&1)
echo "$output"

if echo "$output" | grep -q "has the following vulnerable packages"; then
  echo "Vulnerable packages found"
  exit 1
fi

echo "No vulnerable packages found"