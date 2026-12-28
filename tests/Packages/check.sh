#!/usr/bin/env bash
# Packs the packages into artifacts/feed, then runs and checks the sample Notes with only these packages.
# Usage: tests/Packages/check.sh [version]
set -euo pipefail

root=$(cd "$(dirname "$0")/../.." && { pwd -W 2>/dev/null || pwd; })
version=${1:-0.0.0-check}
feed="$root/artifacts/feed"
app=$(mktemp -d)
trap 'rm -rf "$app"' EXIT
fail() { echo "$1" >&2; exit 1; }

rm -rf "$feed"
for project in "$root"/src/*/*.csproj; do
  dotnet pack "$project" -c Release -o "$feed" -p:Version="$version"
done

# The app runs outside the repository, so no build file of the repository applies to it.
# It has its own package folder, so a package from an earlier run is never used.
cp -r "$root"/samples/Notes/{App,apphost.json,.umpireconfig} "$root/.config" "$root/tests/Packages/Notes.csproj" "$app"
cd "$app"
cat > nuget.config <<XML
<configuration>
  <packageSources>
    <clear />
    <add key="vsa" value="$feed" />
    <add key="nuget" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="vsa"><package pattern="ABox.Vsa" /><package pattern="ABox.Vsa.*" /></packageSource>
    <packageSource key="nuget"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
XML
export NUGET_PACKAGES="$app/packages"
# The SDK keeps the path of a restored tool here. A path from an earlier run points to a deleted folder.
export DOTNET_CLI_HOME="$app/home"
export VsaVersion="$version"
dotnet build

dotnet run --no-build -- notebook create-note --text hello
output=$(dotnet run --no-build -- notebook list-notes)
[[ "$output" == *hello* ]] || fail "The app did not list its note: $output"
[ -d Data/Notes.App.Features.Notebook.Domain.Note ] || fail "The app did not use the repository of its installer."

leaked=$(find bin obj/host -name 'ABox.Umpire.dll' -o -name 'ABox.Vsa.Rules.dll')
[ -z "$leaked" ] || fail "The rules are in the output of the app: $leaked"

dotnet tool restore
dotnet umpire validate || fail "The rules refuse the sample."

# The domain must not use a slice.
echo 'public sealed record Broken(Notes.App.Features.Notebook.Slices.ListNotes.ListNotesResponse Notes);' > App/Features/Notebook/Domain/Broken.cs
code=0
output=$(dotnet umpire validate) || code=$?
[ "$code" = 1 ] && [[ "$output" == *UMP001* ]] || fail "The rules did not find the broken use. Exit code $code: $output"
echo "The packages work."
