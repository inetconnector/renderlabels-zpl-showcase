# RenderLabels ZPL 2.0 v2.0.0 — Integrationsarchitektur

1. **Host-Anwendung** (Python, C#, Go, Rust, Java, PHP, C/C++ oder Browser-WASM) übergibt strukturierte Eingaben (`samples/inputs/shipping_label_4x6.zpl`).
2. **Stabile C-ABI / WASM-Grenze** (`ZPL-Render`) arbeitet deterministisch und 100 % ohne Netzwerkkontakt.
3. **Offline-Ed25519-Lizenzierung** (`RLZPL-2....`) prüft Lizenzen vollständig air-gapped.
4. **Verifizierte Lieferkette:** BSI TR-03183-2 CycloneDX 1.6 SBOM unter https://renderlabels.com/sbom/.
