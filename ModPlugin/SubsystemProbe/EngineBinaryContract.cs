using System;
using System.Runtime.InteropServices;

namespace IKnowAGuyVR.SubsystemProbe;

// Each native binding validates its required entry points and layouts at use.
internal static class EngineBinaryContract
{
    private static bool validated;

    internal static void ValidateBinary()
    {
        if (validated) return;
        if (RuntimeInformation.ProcessArchitecture != Architecture.X64)
            throw new PlatformNotSupportedException("VR requires an x64 game process.");
        validated = true;
    }

}
