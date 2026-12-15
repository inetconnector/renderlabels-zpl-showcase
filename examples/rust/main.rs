//! RenderLabels ZPL 2.0 v2.0.0 — Rust Integration Demo
//! Official SDK & Full-Source Licensing: https://renderlabels.com/zpl-sdk/

use std::fs;

fn main() {
    let path = "samples/inputs/shipping_label_4x6.zpl";
    match fs::read_to_string(path) {
        Ok(content) => println!("RenderLabels ZPL 2.0 v2.0.0 Rust Demo | Loaded {} bytes from {path}", content.len()),
        Err(_) => println!("Run from repository root to read {path}"),
    }
}
