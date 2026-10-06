using System;
using System.Collections.Generic;
using System.Text;

using System;
using System.Runtime.InteropServices;

internal static class RtlSdr
{
    private const string Lib = "rtlsdr";

    // Linux distros ship only the versioned soname (librtlsdr.so.2 / .so.0) unless the -dev
    // package is installed, and the default probe only looks for librtlsdr.so.
    static RtlSdr()
    {
        NativeLibrary.SetDllImportResolver(typeof(RtlSdr).Assembly, (name, assembly, path) =>
        {
            if (name != Lib) return IntPtr.Zero;
            if (NativeLibrary.TryLoad(name, assembly, path, out var handle)) return handle;
            if (!OperatingSystem.IsLinux()) return IntPtr.Zero;
            foreach (var soname in new[] { "librtlsdr.so.2", "librtlsdr.so.0" })
                if (NativeLibrary.TryLoad(soname, out handle)) return handle;
            return IntPtr.Zero;
        });
    }

    [DllImport(Lib)] public static extern uint rtlsdr_get_device_count();
    [DllImport(Lib)] public static extern int rtlsdr_open(out IntPtr dev, uint index);
    [DllImport(Lib)] public static extern int rtlsdr_close(IntPtr dev);
    [DllImport(Lib)] public static extern int rtlsdr_set_center_freq(IntPtr dev, uint freq);
    [DllImport(Lib)] public static extern int rtlsdr_set_sample_rate(IntPtr dev, uint rate);
    [DllImport(Lib)] public static extern int rtlsdr_set_tuner_gain_mode(IntPtr dev, int manual);
    [DllImport(Lib)] public static extern int rtlsdr_set_tuner_gain(IntPtr dev, int gainTenthsDb);
    [DllImport(Lib)] public static extern int rtlsdr_set_agc_mode(IntPtr dev, int on);
    [DllImport(Lib)] public static extern int rtlsdr_reset_buffer(IntPtr dev);

    [DllImport(Lib)]
    public static extern int rtlsdr_read_sync(IntPtr dev, byte[] buf, int len, out int nRead);
}