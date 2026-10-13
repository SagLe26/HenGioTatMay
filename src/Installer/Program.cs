using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Installer
{
    static class Program
    {
        /// <summary>
        /// CaiDat-HenGioTatMay.exe                    -> install (with UI)
        /// CaiDat-HenGioTatMay.exe /quiet [/nodesktop] -> install silently
        /// GoCaiDat.exe /uninstall [/quiet]           -> uninstall (copied into the install folder)
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            bool quiet = HasArg(args, "/quiet");

            try
            {
                if (HasArg(args, "/uninstall"))
                {
                    return RunUninstall(quiet);
                }

                if (quiet)
                {
                    Setup.KillRunningApp();
                    Setup.Install(Setup.GetExistingInstallDir() ?? Setup.DefaultInstallDir, !HasArg(args, "/nodesktop"));
                    return 0;
                }

                Application.Run(new InstallForm());
                return 0;
            }
            catch (Exception ex)
            {
                if (!quiet)
                {
                    MessageBox.Show("Có lỗi xảy ra:\n\n" + ex.Message, Setup.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "HenGioTatMay-setup-error.log"), ex.ToString()); } catch { }
                return 1;
            }
        }

        private static bool HasArg(string[] args, string name) =>
            args.Any(a => String.Equals(a, name, StringComparison.OrdinalIgnoreCase));

        private static int RunUninstall(bool quiet)
        {
            string installDir = Path.GetDirectoryName(Application.ExecutablePath);

            // safety: only ever touch a folder that really contains this app
            if (!File.Exists(Path.Combine(installDir, Setup.AppExe)) &&
                !String.Equals(Path.GetFileName(Application.ExecutablePath), Setup.UninstallerExe, StringComparison.OrdinalIgnoreCase))
            {
                if (!quiet) { MessageBox.Show("Không tìm thấy bản cài đặt của ứng dụng ở thư mục này.", Setup.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
                return 1;
            }

            bool removeSettings = false;

            if (!quiet)
            {
                if (MessageBox.Show("Bạn có chắc muốn gỡ \"" + Setup.AppName + "\" khỏi máy tính?", "Gỡ cài đặt - " + Setup.AppName,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return 0;
                }

                if (!CloseRunningApp()) { return 0; }

                removeSettings = MessageBox.Show("Xóa luôn các cài đặt bạn đã chọn trong ứng dụng?\n\n(Chọn \"No\" nếu sau này có thể cài lại và muốn giữ cài đặt cũ.)",
                    "Gỡ cài đặt - " + Setup.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
            }
            else
            {
                Setup.KillRunningApp();
            }

            Setup.Uninstall(installDir, removeSettings);

            if (!quiet)
            {
                MessageBox.Show("Đã gỡ \"" + Setup.AppName + "\" khỏi máy tính.", "Gỡ cài đặt - " + Setup.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return 0;
        }

        /// <summary>
        /// Asks the user to close the app if it is running (it might have an active timer). Returns false if the user declines.
        /// </summary>
        public static bool CloseRunningApp()
        {
            if (Setup.RunningAppProcesses().Length == 0) { return true; }

            DialogResult answer = MessageBox.Show("\"" + Setup.AppName + "\" đang chạy (có thể đang có hẹn giờ).\n\nĐóng ứng dụng để tiếp tục? Hẹn giờ đang chạy (nếu có) sẽ bị hủy.",
                Setup.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) { return false; }

            Setup.KillRunningApp();
            return true;
        }

        /// <summary>
        /// Starts the app as the normal (non-elevated) desktop user instead of inheriting the installer's admin rights.
        /// </summary>
        public static void LaunchAppUnelevated(string appPath)
        {
            Process.Start(new ProcessStartInfo("explorer.exe", "\"" + appPath + "\"") { UseShellExecute = false });
        }
    }
}
