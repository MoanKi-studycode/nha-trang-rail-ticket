#!/usr/bin/env bash
set -euo pipefail
base_url="http://localhost:8080"

expect() {
  local status
  status=$(curl -s -o /dev/null -w '%{http_code}' "$base_url$1")
  echo "$1 -> $status"
  [ "$status" = "$2" ] || { echo "::error::$1 trả về $status, cần $2."; exit 1; }
}

expect /healthz 200
expect /login 200
expect /_framework/blazor.web.js 200
expect /trips 302
expect /exchanges 302
expect /shifts 302
