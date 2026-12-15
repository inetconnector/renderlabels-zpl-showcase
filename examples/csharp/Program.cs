using System;
using System.IO;
using System.Runtime.InteropServices;

// RenderLabels ZPL 2.0 v2.0.0 — .NET 8 P/Invoke Integration Example
// Download native library from: https://renderlabels.com/zpl-sdk/RenderLabels-ZPL-SDK-2.0.0-multiarch.zip
class Program
{
    [DllImport("ZPL-Render", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr zpl_render_svg([MarshalAs(UnmanagedType.LPUTF8Str)] string input);

    static void Main()
    {
        string samplePath = Path.Combine("samples", "inputs", "shipping_label_4x6.zpl");
        Console.WriteLine("RenderLabels ZPL 2.0 v2.0.0 (.NET 8 Demo)");
        Console.WriteLine($"Synthetic fixture: {samplePath} (exists={File.Exists(samplePath)})");
        Console.WriteLine("Docs: https://renderlabels.com/zpl-sdk/manual.html");
    }
}
