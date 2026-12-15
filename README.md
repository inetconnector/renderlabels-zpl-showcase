<p align="right">
  <strong>🇺🇸 English</strong> · <a href="./README.de.md">🇩🇪 Deutsch</a>
</p>

# RenderLabels ZPL 2.0 (`v2.0.0`) — Official Public Showcase

[![RenderLabels Suite](https://img.shields.io/badge/RenderLabels-SDK%20Suite-0f766e)](https://renderlabels.com/products/)
[![Version](https://img.shields.io/badge/Version-v2.0.0-0f4c81)](https://renderlabels.com/zpl-sdk/)
[![Rust](https://img.shields.io/badge/Core-Pure%20Rust-ea580c)](https://renderlabels.com/zpl-sdk/)
[![SBOM](https://img.shields.io/badge/BSI%20TR--03183--2-CycloneDX%201.6-047857)](https://renderlabels.com/sbom/zpl-sdk-2.0.0.cdx.json)
[![License](https://img.shields.io/badge/Demo%20Code-MIT-64748b)](./LICENSE)

> **Zero-Dependency Native Rust & WebAssembly ZPL II Thermal Label Rendering SDK & Cloud REST API**
>
> 🌐 **Product Page:** https://renderlabels.com/zpl-sdk/ · 📖 **Manual:** https://renderlabels.com/zpl-sdk/manual.html · 🧪 **Live WASM Playground:** https://renderlabels.com/

![RenderLabels ZPL 2.0 Preview](./samples/previews/preview.svg)

## Overview & Core Capabilities

- Pure-Rust zero-dependency ZPL II parser, layout engine, and PNG/SVG/PDF rasterizer
- Offline WebAssembly execution in ZPL Studio and browser tools
- Hosted Cloud REST API (/api/render, /api/render/png, /api/render/batch) with OpenAPI 3.1.0
- Integrated 1D/2D barcode rendering (Code 128, QR, DataMatrix, EAN/UPC, PDF417)
- Multi-DPI support (152, 203, 300, 600 DPI) and label rotation

- **Supported Platforms:** `win-x64, linux-x64, linux-x86, linux-arm64, linux-armhf, wasm32, dotnet-cloud-api`
- **Language Bindings:** `C, C++, C#/.NET, Python, WebAssembly, REST API (OpenAPI 3.1)`
- **Offline Licensing:** RFC 8032 Ed25519 (`RLZPL-2....`) — zero phone-home, zero telemetry, 100% air-gap ready.

## Industry Use Cases & Enterprise Scenarios

| Industry / Use Case | Typical Production Workflow |
|---|---|
| **3PL & Parcel Logistics** | 4x6" shipping labels (DHL/UPS/FedEx) at 203/300/600 DPI with Code 128 & QR |
| **Warehouse & Pallet SSCC** | GS1-128 SSCC-18 pallet labels rendered offline in air-gapped WMS terminals |
| **Pharma & Medical UDI** | High-density GS1 DataMatrix labels with rotation & strict module fidelity |
| **Cloud Label Microservices** | Batch `/api/render/batch` & OpenAPI 3.1 REST workflows with zero printer hardware |

## 60-Second Quickstart

```bash
# 1. Clone this showcase repository
git clone https://github.com/inetconnector/renderlabels-zpl-showcase.git
cd renderlabels-zpl-showcase

# 2. Download the official multi-architecture SDK archive from renderlabels.com
#    https://renderlabels.com/zpl-sdk/RenderLabels-ZPL-SDK-2.0.0-multiarch.zip

# 3. Run the Python quickstart
python examples/python/quickstart.py

# 4. Run the enterprise scenario demo
python examples/scenarios/enterprise_scenario.py
```

## Integration Architecture

```mermaid
flowchart LR
  In["Synthetic Input<br/>samples/inputs/shipping_label_4x6.zpl"] --> App["Host Application<br/>Python / C# / Go / Rust / WASM"]
  App --> ABI["Stable C-ABI / WASM-ABI<br/>RenderLabels ZPL 2.0 v2.0.0"]
  ABI --> Out["Deterministic Output<br/>SVG / PDF / JSON / Validation"]
```

See [docs/ARCHITECTURE.md](./docs/ARCHITECTURE.md) for integration details.

## Verified Benchmarks (`PRODUCT_REGISTRY.json`)

| Workload | Interface | p50 | p95 | Throughput |
|---|---|---:|---:|---:|
| Render ZPL II Label -> PNG (600x400 + Code128 + QR) | `Python ctypes -> ZPL-Render.dll` | 11381.5 µs | 12638.3 µs | **86.6 ops/s** |
| Render ZPL II Label -> SVG (600x400 + Code128 + QR) | `Python ctypes -> ZPL-Render.dll` | 3169.8 µs | 3290.7 µs | **314.3 ops/s** |

## Standards, Conformance & Scope Boundaries

| Standard / Specification | Status |
|---|---|
| `ZPL II Command Language` | Implemented / Profile Verified |
| `OpenAPI 3.1.0` | Implemented / Profile Verified |
| `BSI TR-03183-2 CycloneDX 1.6` | Implemented / Profile Verified |

**Transparent Scope Boundaries:**
- Software emulation only; physical thermal printer firmware nuances are outside software scope (BLK-ZPL-HW).
- No macOS .dylib binary shipped.

## Licensing, 14-Day Trial Key & Official Links

- **Showcase Demo Code in this Repo:** MIT License ([LICENSE](./LICENSE))
- **Commercial SDK Binaries & 14-Day Trial Key:** https://renderlabels.com/pricing.html
- **CycloneDX 1.6 SBOM:** https://renderlabels.com/sbom/zpl-sdk-2.0.0.cdx.json
- **Umbrella Suite Hub (All 12 SDKs):** https://github.com/inetconnector/renderlabels-suite-showcase
