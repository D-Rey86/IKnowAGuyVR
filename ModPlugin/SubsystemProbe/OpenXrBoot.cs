using System;
using System.IO;
using System.Text;
using BepInEx;

namespace IKnowAGuyVR.SubsystemProbe;

internal static class OpenXrBoot
{
    // Unity already consumed boot.config before BepInEx loaded this plugin.
    internal static void RepairIfMissing()
    {
        string path = Path.Combine(Paths.GameRootPath, "I Know a Guy_Data", "boot.config");
        string temp = path + ".ikag-" + Guid.NewGuid().ToString("N");
        try
        {
            var file = new FileInfo(path);
            if (!file.Exists || file.Length == 0 || file.Length > 1024 * 1024 ||
                file.LinkTarget != null || file.Directory.LinkTarget != null) return;
            byte[] original = File.ReadAllBytes(path);
            string text = new UTF8Encoding(false, true).GetString(original).TrimStart('\uFEFF');
            if (text.Contains('\0')) return;
            foreach (string line in text.Split('\n'))
                if (line.TrimStart().StartsWith("xrsdk-pre-init-library", StringComparison.OrdinalIgnoreCase))
                    return;

            string newline = text.Contains("\r\n") ? "\r\n" : "\n";
            string suffix = (text.EndsWith('\n') ? "" : newline) + "xrsdk-pre-init-library=UnityOpenXR" + newline;
            using (var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write))
            {
                output.Write(original);
                output.Write(Encoding.ASCII.GetBytes(suffix));
            }
            if (!File.ReadAllBytes(path).AsSpan().SequenceEqual(original)) return;
            File.Replace(temp, path, path + ".ikag-before-repair");
            Plugin.Line("Restored missing OpenXR boot setting. Restart the game once to enable VR.");
        }
        catch (Exception error)
        {
            Plugin.Line("Could not restore OpenXR boot setting: " + error.Message);
        }
        finally
        {
            try { if (File.Exists(temp)) File.Delete(temp); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
