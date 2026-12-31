// Minimal stand-ins for native interop types (PowerToys.Interop).
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace PowerToys.Interop
{
    public static class Constants
    {
        public const uint VK_WIN_BOTH = 0x104;
        public static string MWBToggleEasyMouseEvent() => @"Local\PowerToysMWB-ToggleEasyMouseEvent-a9c8d7b6-e5f4-3c2a-1b0d-9e8f7a6b5c4d";
        public static string MWBReconnectEvent() => @"Local\PowerToysMWB-ReconnectEvent-b8d7c6a5-f4e3-2b1c-0a9d-8e7f6a5b4c3d";
    }

    public static class CommonManaged
    {
        public static string GetProductVersion()
        {
            var version = FileVersionInfo.GetVersionInfo(typeof(CommonManaged).Assembly.Location).ProductVersion;
            return string.IsNullOrEmpty(version) ? "v0.0.0" : "v" + version;
        }
    }

    public static class LayoutMap
    {
        private static readonly Dictionary<uint, string> _keyNames = new Dictionary<uint, string>
        {
            { 0x01, "LButton" }, { 0x02, "RButton" }, { 0x04, "MButton" },
            { 0x08, "XButton1" }, { 0x09, "XButton2" },
            { 0x0D, "Enter" }, { 0x10, "Shift" }, { 0x11, "Control" }, { 0x12, "Alt" },
            { 0x13, "Pause" }, { 0x14, "Capital" }, { 0x1B, "Escape" }, { 0x20, "Space" },
            { 0x21, "Prior" }, { 0x22, "Next" }, { 0x23, "End" }, { 0x24, "Home" },
            { 0x25, "Left" }, { 0x26, "Up" }, { 0x27, "Right" }, { 0x28, "Down" },
            { 0x2D, "Insert" }, { 0x2E, "Delete" }, { 0x5B, "LWin" }, { 0x5C, "RWin" },
            { 0x70, "F1" }, { 0x71, "F2" }, { 0x72, "F3" }, { 0x73, "F4" },
            { 0x74, "F5" }, { 0x75, "F6" }, { 0x76, "F7" }, { 0x77, "F8" },
            { 0x78, "F9" }, { 0x79, "F10" }, { 0x7A, "F11" }, { 0x7B, "F12" },
        };

        public static string GetKeyName(uint key)
        {
            if (key >= 0x30 && key <= 0x39) return ((char)key).ToString();
            if (key >= 0x41 && key <= 0x5A) return ((char)key).ToString();
            return _keyNames.TryGetValue(key, out var name) ? name : key.ToString("X2");
        }

        public static uint GetKeyValue(string key)
        {
            foreach (var kvp in _keyNames)
            {
                if (string.Equals(kvp.Value, key, StringComparison.OrdinalIgnoreCase)) return kvp.Key;
            }
            if (key.Length == 1) return key[0];
            return 0;
        }
    }
}

