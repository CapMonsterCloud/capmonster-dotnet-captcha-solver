#!/usr/bin/env bash
# Gate for examples/: the manifest is valid and every example compiles against the SDK in this checkout.
#
# Checks:
#   1. examples/index.json is a valid JSON object and every value is an existing file.
#   2. Every examples/**/*.cs compiles (warnings are errors) as a standalone console program with a
#      ProjectReference to CapMonsterCloud.Client, in two forms: as written, and with the standalone
#      `/*` and `*/` lines removed (the commented own-proxy / alternative blocks uncommented).
#
# Every example has its own `class Program`, so each file is built in its own temporary project.
# No network calls are made and no API key is needed.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
SDK_PROJECT="$ROOT/CapMonsterCloud.Client/CapMonsterCloud.Client.csproj"
WORK="$(mktemp -d)"
trap 'rm -rf "$WORK"' EXIT

# 1. Manifest
python3 - "$ROOT" <<'PY'
import json, pathlib, sys

root = pathlib.Path(sys.argv[1])
try:
    manifest = json.loads((root / "examples" / "index.json").read_text(encoding="utf-8"))
except Exception as exc:
    sys.exit(f"examples/index.json is not valid JSON: {exc}")
if not isinstance(manifest, dict):
    sys.exit("examples/index.json must be a flat JSON object")
errors = [
    f"manifest entry {key!r}: file {rel!r} does not exist"
    for key, rel in manifest.items()
    if not isinstance(rel, str) or not (root / rel).is_file()
]
if errors:
    sys.exit("\n".join(errors))
print(f"OK: manifest has {len(manifest)} entries")
PY

# 2. Compile every example, both forms
dotnet build "$SDK_PROJECT" -c Release --nologo -v q

build_example() {
  local name="$1" source="$2"
  local dir="$WORK/$name"
  mkdir -p "$dir"
  cat > "$dir/Example.csproj" <<XML
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="$source" />
    <ProjectReference Include="$SDK_PROJECT" />
  </ItemGroup>
</Project>
XML
  dotnet build "$dir/Example.csproj" -c Release --nologo -v q -p:BuildProjectReferences=false
}

count=0
failed=0
while IFS= read -r -d '' file; do
  rel="${file#"$ROOT"/}"
  id="$(echo "${rel%.cs}" | tr '/' '_')"

  echo "== $rel"
  build_example "$id" "$file" || { echo "::error file=$rel::does not compile"; failed=1; }

  uncommented="$WORK/uncommented/$id.cs"
  mkdir -p "$(dirname "$uncommented")"
  sed -E '/^[[:space:]]*\/\*[[:space:]]*$/d; /^[[:space:]]*\*\/[[:space:]]*$/d' "$file" > "$uncommented"
  echo "== $rel (commented blocks uncommented)"
  build_example "${id}__uncommented" "$uncommented" || { echo "::error file=$rel::does not compile with the commented blocks uncommented"; failed=1; }
  count=$((count + 1))
done < <(find "$ROOT/examples" -name '*.cs' -print0 | sort -z)

if [ "$failed" -ne 0 ]; then
  echo "Some examples failed to compile"
  exit 1
fi
echo "OK: $count example files compiled in both forms"
