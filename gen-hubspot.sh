#!/usr/bin/env bash
set -euo pipefail

CATALOG="${1:-apispecs.json}"
VERSION="${VERSION:-2026-03}"   # or 2026-09, or 3
WANT='["Notes","Contacts","Companies","Deals","Associations","Crm Owners","Properties","Oauth","Tickets","Products","Line Items","Quotes","Calls","Emails","Meetings","Tasks","Leads","Pipelines","Custom Objects","Schemas"]'

mkdir -p Specs src/HubSpot.Client/Generated

jq -r --arg v "$VERSION" --argjson want "$WANT" '
  .results[]
  | select((.group == "CRM" or .group == "Auth") and (.name as $n | $want | index($n)))
  | . as $api
  | ($api.versions[] | select(.version == $v) | .openApi) as $url
  | [($api.group | gsub("[^A-Za-z0-9]"; "")),
     ($api.name  | gsub("[^A-Za-z0-9]"; "")),
     $url] | @tsv
' "$CATALOG" |
while IFS=$'\t' read -r grp name url; do
  spec="Specs/$grp.$name.json"
  echo "→ $grp.$name ($VERSION)"
  curl -sfL "$url" -o "$spec"
  # HubSpot's specs embed version-aliased path templates (e.g. both /2026-03/ and
  # /2025-09/ forms of the same route) directly into operationId, including the
  # literal {param} braces. SingleClientFromOperationId uses operationId verbatim
  # as the C# method name, and braces there produce invalid identifiers. Strip
  # them so the generated method names stay valid (just more verbose).
  jq '(.. | objects | select(has("operationId")) | .operationId) |= gsub("[{}]";"")' \
    "$spec" > "$spec.tmp" && mv "$spec.tmp" "$spec"
  nswag openapi2csclient \
    /input:"$spec" \
    /namespace:"HubSpot.$grp.$name" \
    /className:"${name}Client" \
    /output:"src/HubSpot.Client/Generated/$grp.$name.cs" \
    /generateClientInterfaces:true \
    /useBaseUrl:false \
    /injectHttpClient:true \
    /jsonLibrary:SystemTextJson \
    /generateNullableReferenceTypes:true \
    /operationGenerationMode:SingleClientFromOperationId
done

