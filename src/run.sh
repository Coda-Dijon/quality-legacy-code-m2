#!/usr/bin/env bash
# Lance l'API et le front. Ctrl+C arrête les deux.
set -e
cd "$(dirname "$0")"

npm ci --prefix jurassic-ui

trap 'kill 0' EXIT
dotnet run --project JurassicCode.API &
npm run dev --prefix jurassic-ui
