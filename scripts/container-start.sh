#!/bin/sh
set -eu

echo "Running the full test suite before starting the development container..."
dotnet test VejleProcurement.sln --no-build --no-restore --configuration Release --verbosity minimal

echo "Tests passed. Starting VejleProcurement.Web on port 8080..."
exec dotnet run \
  --project src/VejleProcurement.Web/VejleProcurement.Web.csproj \
  --no-build \
  --no-restore \
  --configuration Release \
  --urls http://0.0.0.0:8080
