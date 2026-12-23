# JABESENGINE Web API Lab — optional development module

The musical motor and desktop playback do not depend on this tool. It is not an
automatic integration, capture agent or authority for lyrics/timings/projection.
No background job, package installation, request or browser launch is performed.

## Source and route

The original [Reverse API Engineer](https://github.com/kalil0321/reverse-api-engineer)
is pinned to [2fdabfae](https://github.com/kalil0321/reverse-api-engineer/commit/2fdabfae9fa7bd3ac85d8f502f8a91ac22ffc639),
version 0.19.0, Python 3.11+, MIT license (copyright 2025 kalil0321).
Its [license](https://github.com/kalil0321/reverse-api-engineer/blob/2fdabfae9fa7bd3ac85d8f502f8a91ac22ffc639/LICENSE)
must be retained when distributing its code. The pin is an optional source
dependency, not a claim of an installed or executed upstream runtime. Its
model/browser dependencies may require a separate configured account or budget.
Don't auto-install or attach a signed-in browser; re-review dependencies and
authorize isolated runtime setup before any real use.

From tools/jabesengine:

    python runtime_inventory.py --web-api
    python -m web_api_lab
    python -m unittest web_api_lab.test_lab

Use the existing local HAR tool only for your own or explicitly authorized sites,
with a separate browser/test profile and synthetic or appropriately redacted
data. Prefer official/docs-first APIs when available. Capture metadata without
publishing raw traffic, cookies, tokens, request or response content. The local
parser takes a bounded, pre-sanitized HAR, an exact permitted origin, and explicit
GET path templates, returning a minimal OpenAPI draft with only observed 2xx JSON
statuses and declared path parameter names. It does NOT infer schemas or
authentication, replay traffic, or generate/execute clients. Example for a
fictional local development instance:

    python -m web_api_lab --har /private/sanitized.har --origin http://localhost:8080 --route '/api/items/{id}' --authorized

Keep captures and generated results outside Git; review any material before
making it public or passing it to a model. Never bypass access controls, quotas
or anti-bot restrictions. No action uses the upstream tool until separately
approved. Use catalog.json to choose deterministic Playwright capture,
mitmproxy2swagger contract reconstruction, or OpenAPI Generator client generation
when sufficient, reserving the optional AI-based tool for complex authorized
flows. No automatic paid services.
