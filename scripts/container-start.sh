#!/bin/sh
set -eu

echo "Running the full test suite before starting the development container..."
dotnet test VejleProcurement.sln --no-build --no-restore --configuration Release --verbosity minimal -m:1

certificate_path="$(mktemp /tmp/vejle-procurement-https-XXXXXX.pfx)"
certificate_password="$(head -c 32 /dev/urandom | base64)"
rm -f "$certificate_path"

dotnet dev-certs https --export-path "$certificate_path" --password "$certificate_password"
export ASPNETCORE_KESTREL__CERTIFICATES__DEFAULT__PATH="$certificate_path"
export ASPNETCORE_KESTREL__CERTIFICATES__DEFAULT__PASSWORD="$certificate_password"

echo "Tests passed. Starting VejleProcurement.Web with an ephemeral HTTPS certificate on port 8080..."
exec dotnet run \
  --project src/VejleProcurement.Web/VejleProcurement.Web.csproj \
  --no-build \
  --no-restore \
  --no-launch-profile \
  --configuration Release
