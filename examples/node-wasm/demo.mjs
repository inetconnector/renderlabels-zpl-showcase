import { readFile } from "node:fs/promises";
import { resolve, dirname } from "node:path";
import { fileURLToPath } from "node:url";

// RenderLabels ZPL 2.0 v2.0.0 — Offline Node.js / Browser WebAssembly Demo
// Live browser playground: https://renderlabels.com/
const __dirname = dirname(fileURLToPath(import.meta.url));
const samplePath = resolve(__dirname, "../../samples/inputs/shipping_label_4x6.zpl");
const payload = await readFile(samplePath, "utf-8");

console.log(`RenderLabels ZPL 2.0 v2.0.0 WASM Demo | Loaded ${payload.length} bytes`);
console.log("Place zpl_wasm.wasm from https://renderlabels.com/zpl-sdk/RenderLabels-ZPL-SDK-2.0.0-multiarch.zip to invoke WebAssembly.instantiate() offline.");
