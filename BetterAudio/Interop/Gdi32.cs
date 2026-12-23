using System;
using System.Runtime.InteropServices;

namespace BetterAudio.Interop
{
    class Gdi32
    {
        [DllImport("gdi32.dll", PreserveSig = true)]
        internal static extern bool DeleteObject(IntPtr objectHandle);
    }
}
