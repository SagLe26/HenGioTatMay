using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Installer
{
    /// <summary>
    /// Install / uninstall logic. Installs for all users (requires admin rights, see app.manifest):
    ///  - files:     C:\Program Files\HenGioTatMay
    ///  - shortcuts: public Desktop + Start menu
    ///  - uninstall entry: HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\HenGioTatMay (Settings > Apps)
    /// </summary>
    public static class Setup
    {
        public const string AppName = "Hẹn giờ tắt máy";
        public const string AppExe = "HenGioTatMay.exe";
        public const string UninstallerExe = "GoCaiDat.exe";
        private const string ProcessName = "HenGioTatMay";
        private const string UninstallKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\HenGioTatMay";
        private const string PayloadPrefix = "payload/";

        public static string DefaultInstallDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "HenGioTatMay");

        public static string StartMenuShortcut =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms), AppName + ".lnk");

        public static string DesktopShortcut =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory), AppName + ".lnk");

        /// <summary>Per-user settings of the app (only removed on request)</summary>
        public static string SettingsDir =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Shutdown Timer Classic");

        private static RegistryKey OpenHklm() => RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);

        /// <summary>Install folder of an existing installation, or null</summary>
        public static string GetExistingInstallDir()
        {
            using (var hklm = OpenHklm())
            using (var key = hklm.OpenSubKey(UninstallKey))
            {
                string dir = key?.GetValue("InstallLocation") as string;
                return !String.IsNullOrEmpty(dir) && File.Exists(Path.Combine(dir, AppExe)) ? dir : null;
            }
        }

        public static Process[] RunningAppProcesses() => Process.GetProcessesByName(ProcessName);

        public static void KillRunningApp()
        {
            foreach (var p in RunningAppProcesses())
            {
                try { p.Kill(); p.WaitForExit(5000); } catch { /* already gone */ }
            }
        }

        private static IEnumerable<string> PayloadNames() =>
            Assembly.GetExecutingAssembly().GetManifestResourceNames()
                .Where(n => n.StartsWith(PayloadPrefix))
                .Select(n => n.Substring(PayloadPrefix.Length));

        public static void Install(string installDir, bool desktopShortcut)
        {
            Directory.CreateDirectory(installDir);

            // application files
            var asm = Assembly.GetExecutingAssembly();
            long totalBytes = 0;
            foreach (string name in PayloadNames())
            {
                using (Stream src = asm.GetManifestResourceStream(PayloadPrefix + name))
                using (FileStream dst = File.Create(Path.Combine(installDir, name)))
                {
                    src.CopyTo(dst);
                    totalBytes += dst.Length;
                }
            }

            // the installer itself doubles as the uninstaller
            string self = asm.Location;
            string uninstaller = Path.Combine(installDir, UninstallerExe);
            if (!String.Equals(Path.GetFullPath(self), Path.GetFullPath(uninstaller), StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(self, uninstaller, true);
            }
            totalBytes += new FileInfo(uninstaller).Length;

            string appPath = Path.Combine(installDir, AppExe);

            // shortcuts
            CreateShortcut(StartMenuShortcut, appPath, installDir);
            if (desktopShortcut) { CreateShortcut(DesktopShortcut, appPath, installDir); }
            else if (File.Exists(DesktopShortcut)) { File.Delete(DesktopShortcut); }

            // uninstall entry (Settings > Apps / Control Panel > Programs and Features)
            string version = FileVersionInfo.GetVersionInfo(appPath).FileVersion;
            using (var hklm = OpenHklm())
            using (var key = hklm.CreateSubKey(UninstallKey))
            {
                key.SetValue("DisplayName", AppName);
                key.SetValue("DisplayVersion", version ?? "1.0");
                key.SetValue("Publisher", "SangLe");
                key.SetValue("DisplayIcon", appPath);
                key.SetValue("InstallLocation", installDir);
                key.SetValue("UninstallString", "\"" + uninstaller + "\" /uninstall");
                key.SetValue("QuietUninstallString", "\"" + uninstaller + "\" /uninstall /quiet");
                key.SetValue("InstallDate", DateTime.Now.ToString("yyyyMMdd"));
                key.SetValue("EstimatedSize", (int)(totalBytes / 1024), RegistryValueKind.DWord);
                key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            }
        }

        /// <summary>
        /// Removes shortcuts, the uninstall entry and the application files. The uninstaller exe (which is running)
        /// and the then empty folder are deleted by a short-lived background command after this process exits.
        /// Only files that were installed by this setup are removed.
        /// </summary>
        public static void Uninstall(string installDir, bool removeUserSettings)
        {
            foreach (string lnk in new[] { StartMenuShortcut, DesktopShortcut })
            {
                if (File.Exists(lnk)) { File.Delete(lnk); }
            }

            using (var hklm = OpenHklm())
            {
                hklm.DeleteSubKeyTree(UninstallKey, false);
            }

            // "start a timer on every sign-in" entry written by the app itself
            using (var run = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
            {
                run?.DeleteValue("HenGioTatMay", false);
            }

            foreach (string name in PayloadNames())
            {
                string file = Path.Combine(installDir, name);
                if (File.Exists(file)) { File.Delete(file); }
            }

            if (removeUserSettings && Directory.Exists(SettingsDir))
            {
                Directory.Delete(SettingsDir, true);
            }

            // delete the running uninstaller and the (now empty) folder once this process has exited
            string uninstaller = Path.Combine(installDir, UninstallerExe);
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/c ping -n 3 127.0.0.1 >nul & del /f /q \"{uninstaller}\" & rd \"{installDir}\"",
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden,
                UseShellExecute = false
            });
        }

        /// <summary>
        /// Creates a .lnk file through the Unicode shell API (WScript.Shell cannot save file names with Vietnamese characters).
        /// </summary>
        private static void CreateShortcut(string lnkPath, string target, string workingDir)
        {
            var link = (IShellLinkW)new ShellLink();
            try
            {
                link.SetPath(target);
                link.SetWorkingDirectory(workingDir);
                link.SetDescription("Hẹn giờ tắt máy, khởi động lại, ngủ...");
                link.SetIconLocation(target, 0);
                ((IPersistFile)link).Save(lnkPath, true);
            }
            finally { Marshal.FinalReleaseComObject(link); }
        }

        [ComImport, Guid("00021401-0000-0000-C000-000000000046")]
        private class ShellLink { }

        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("000214F9-0000-0000-C000-000000000046")]
        private interface IShellLinkW
        {
            void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] System.Text.StringBuilder pszFile, int cchMaxPath, IntPtr pfd, uint fFlags);
            void GetIDList(out IntPtr ppidl);
            void SetIDList(IntPtr pidl);
            void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] System.Text.StringBuilder pszName, int cchMaxName);
            void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string pszName);
            void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] System.Text.StringBuilder pszDir, int cchMaxPath);
            void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string pszDir);
            void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] System.Text.StringBuilder pszArgs, int cchMaxPath);
            void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string pszArgs);
            void GetHotkey(out short pwHotkey);
            void SetHotkey(short wHotkey);
            void GetShowCmd(out int piShowCmd);
            void SetShowCmd(int iShowCmd);
            void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] System.Text.StringBuilder pszIconPath, int cchIconPath, out int piIcon);
            void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string pszIconPath, int iIcon);
            void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string pszPathRel, uint dwReserved);
            void Resolve(IntPtr hwnd, uint fFlags);
            void SetPath([MarshalAs(UnmanagedType.LPWStr)] string pszFile);
        }

        [ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("0000010b-0000-0000-C000-000000000046")]
        private interface IPersistFile
        {
            void GetClassID(out Guid pClassID);
            [PreserveSig] int IsDirty();
            void Load([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, uint dwMode);
            void Save([MarshalAs(UnmanagedType.LPWStr)] string pszFileName, [MarshalAs(UnmanagedType.Bool)] bool fRemember);
            void SaveCompleted([MarshalAs(UnmanagedType.LPWStr)] string pszFileName);
            void GetCurFile([MarshalAs(UnmanagedType.LPWStr)] out string ppszFileName);
        }
    }
}
