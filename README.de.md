<p align="right">
  <a href="./README.md">🇺🇸 English</a> · <strong>🇩🇪 Deutsch</strong>
</p>

# RenderLabels ZPL 2.0 (`v2.0.0`) — Offizielles Public Showcase

[![RenderLabels Suite](https://img.shields.io/badge/RenderLabels-SDK%20Suite-0f766e)](https://renderlabels.com/products/)
[![Version](https://img.shields.io/badge/Version-v2.0.0-0f4c81)](https://renderlabels.com/de/zpl-sdk/)
[![Rust](https://img.shields.io/badge/Core-Pure%20Rust-ea580c)](https://renderlabels.com/de/zpl-sdk/)
[![SBOM](https://img.shields.io/badge/BSI%20TR--03183--2-CycloneDX%201.6-047857)](https://renderlabels.com/sbom/zpl-sdk-2.0.0.cdx.json)
[![License](https://img.shields.io/badge/Demo%20Code-MIT-64748b)](./LICENSE)

> **Zero-Dependency Natives Rust & WebAssembly ZPL II Thermodruck-Etiketten-SDK & Cloud REST API**
>
> 🌐 **Produktseite (DE):** https://renderlabels.com/de/zpl-sdk/ · 📖 **Handbuch:** https://renderlabels.com/zpl-sdk/manual.html · 🧪 **Live WASM Playground:** https://renderlabels.com/

![RenderLabels ZPL 2.0 Preview](./samples/previews/preview.svg)

## Überblick & Kernfunktionen

- Pure-Rust zero-dependency ZPL II parser, layout engine, and PNG/SVG/PDF rasterizer
- Offline WebAssembly execution in ZPL Studio and browser tools
- Hosted Cloud REST API (/api/render, /api/render/png, /api/render/batch) with OpenAPI 3.1.0
- Integrated 1D/2D barcode rendering (Code 128, QR, DataMatrix, EAN/UPC, PDF417)
- Multi-DPI support (152, 203, 300, 600 DPI) and label rotation

- **Unterstützte Plattformen:** `win-x64, linux-x64, linux-x86, linux-arm64, linux-armhf, wasm32, dotnet-cloud-api`
- **Sprach-Bindings:** `C, C++, C#/.NET, Python, WebAssembly, REST API (OpenAPI 3.1)`
- **Offline-Lizenzierung:** RFC 8032 Ed25519 (`RLZPL-2....`) — kein Phone-Home, keine Telemetrie, 100 % Air-Gap-fähig.

## Branchen- & Einsatzszenarien

| Branche / Anwendungsfall | Typischer Produktions-Workflow |
|---|---|
| **3PL & Paketlogistik** | 4x6"-Versandetiketten (DHL/UPS/FedEx) in 203/300/600 DPI mit Code 128 & QR |
| **Lager & Paletten-SSCC** | GS1-128 SSCC-18 Palettenetiketten 100 % offline in Air-Gap-WMS-Terminals |
| **Pharma & MedTech UDI** | Hochdichte GS1 DataMatrix-Etiketten mit Rotation & exakter Modultreue |
| **Cloud-Label-Microservices** | Batch-`/api/render/batch` & OpenAPI 3.1 REST-Workflows ohne physische Drucker |

## 60-Sekunden-Schnellstart

```bash
# 1. Showcase-Repository klonen
git clone https://github.com/inetconnector/renderlabels-zpl-showcase.git
cd renderlabels-zpl-showcase

# 2. Offizielles Multi-Architektur-SDK von renderlabels.com laden
#    https://renderlabels.com/zpl-sdk/RenderLabels-ZPL-SDK-2.0.0-multiarch.zip

# 3. Python-Schnellstart ausführen
python examples/python/quickstart.py

# 4. Branchen-Szenario ausführen
python examples/scenarios/enterprise_scenario.py
```

## Integrationsarchitektur

```mermaid
flowchart LR
  In["Synthetischer Input<br/>samples/inputs/shipping_label_4x6.zpl"] --> App["Host-App<br/>Python / C# / Go / Rust / WASM"]
  App --> ABI["Stabile C-ABI / WASM-ABI<br/>RenderLabels ZPL 2.0 v2.0.0"]
  ABI --> Out["Deterministischer Output<br/>SVG / PDF / JSON / Validierung"]
```

Siehe [docs/ARCHITECTURE.de.md](./docs/ARCHITECTURE.de.md) für Details.

## Verifizierte Benchmarks (`PRODUCT_REGISTRY.json`)

| Workload | Schnittstelle | p50 | p95 | Durchsatz |
|---|---|---:|---:|---:|
| Render ZPL II Label -> PNG (600x400 + Code128 + QR) | `Python ctypes -> ZPL-Render.dll` | 11381.5 µs | 12638.3 µs | **86.6 ops/s** |
| Render ZPL II Label -> SVG (600x400 + Code128 + QR) | `Python ctypes -> ZPL-Render.dll` | 3169.8 µs | 3290.7 µs | **314.3 ops/s** |

## Standards, Konformität & Transparente Grenzen

| Standard / Spezifikation | Status |
|---|---|
| `ZPL II Command Language` | Implemented / Profile Verified |
| `OpenAPI 3.1.0` | Implemented / Profile Verified |
| `BSI TR-03183-2 CycloneDX 1.6` | Implemented / Profile Verified |

**Transparente Leistungsgrenzen:**
- Software emulation only; physical thermal printer firmware nuances are outside software scope (BLK-ZPL-HW).
- No macOS .dylib binary shipped.

## Lizenzierung, 14-Tage-Testkey & Offizielle Links

- **Showcase-Code in diesem Repo:** MIT-Lizenz ([LICENSE](./LICENSE))
- **Kommerzielle SDK-Binärdateien & 14-Tage-Testkey:** https://renderlabels.com/pricing.html
- **CycloneDX 1.6 SBOM:** https://renderlabels.com/sbom/zpl-sdk-2.0.0.cdx.json
- **Umbrella Suite Hub (alle 12 SDKs):** https://github.com/inetconnector/renderlabels-suite-showcase
