package main

import (
	"fmt"
	"os"
	"path/filepath"
)

// RenderLabels ZPL 2.0 v2.0.0 — Go cgo / CLI Integration Demo
// Official SDK download: https://renderlabels.com/zpl-sdk/RenderLabels-ZPL-SDK-2.0.0-multiarch.zip
func main() {
	sample := filepath.Join("samples", "inputs", "shipping_label_4x6.zpl")
	data, err := os.ReadFile(sample)
	if err != nil {
		fmt.Printf("Run from repository root to load %s\n", sample)
		return
	}
	fmt.Printf("RenderLabels ZPL 2.0 v2.0.0 Go Demo | Loaded %d bytes from %s\n", len(data), sample)
	fmt.Println("Manual: https://renderlabels.com/zpl-sdk/manual.html")
}
