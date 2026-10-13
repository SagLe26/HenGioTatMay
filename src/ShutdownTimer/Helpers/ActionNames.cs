using System;
using System.Collections.Generic;
using System.Linq;

namespace ShutdownTimer.Helpers
{
    /// <summary>
    /// Maps internal (English) identifiers to Vietnamese display names.
    /// Internal identifiers are still used in settings.json and command line arguments,
    /// so the UI translates at the boundary instead of changing the stored values.
    /// </summary>
    public static class ActionNames
    {
        private static readonly Dictionary<string, string> actions = new Dictionary<string, string>
        {
            { "Shutdown", "Tắt máy" },
            { "Restart", "Khởi động lại" },
            { "Hibernate", "Ngủ đông" },
            { "Sleep", "Ngủ (Sleep)" },
            { "Logout", "Đăng xuất" },
            { "Lock", "Khóa máy" },
            { "Custom Command", "Lệnh tùy chỉnh" }
        };

        private static readonly Dictionary<string, string> trayThemes = new Dictionary<string, string>
        {
            { "Automatic", "Tự động" },
            { "Light", "Sáng" },
            { "Dark", "Tối" }
        };

        /// <summary>Internal action name -> Vietnamese display name (unknown values are returned unchanged)</summary>
        public static string ToDisplay(string action) => Lookup(actions, action);

        /// <summary>Vietnamese display name (or internal name) -> internal action name</summary>
        public static string ToInternal(string display) => ReverseLookup(actions, display);

        public static string ThemeToDisplay(string theme) => Lookup(trayThemes, theme);

        public static string ThemeToInternal(string display) => ReverseLookup(trayThemes, display);

        /// <summary>Verb phrase used in sentences, e.g. "Máy tính sẽ tắt máy sau 5 phút"</summary>
        public static string ToSentence(string action)
        {
            switch (action)
            {
                case "Shutdown": return "tắt máy";
                case "Restart": return "khởi động lại";
                case "Hibernate": return "chuyển sang ngủ đông";
                case "Sleep": return "chuyển sang chế độ ngủ";
                case "Logout": return "đăng xuất";
                case "Lock": return "khóa màn hình";
                case "Custom Command": return "chạy lệnh tùy chỉnh";
                default: return "thực hiện hành động";
            }
        }

        private static string Lookup(Dictionary<string, string> map, string key)
        {
            if (key != null && map.TryGetValue(key, out string value)) { return value; }
            return key;
        }

        private static string ReverseLookup(Dictionary<string, string> map, string display)
        {
            if (display == null) { return null; }
            if (map.ContainsKey(display)) { return display; }
            var match = map.FirstOrDefault(pair => String.Equals(pair.Value, display, StringComparison.CurrentCultureIgnoreCase));
            return match.Key ?? display;
        }
    }
}
