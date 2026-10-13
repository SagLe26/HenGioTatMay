using Microsoft.Win32;
using System;
using System.Windows.Forms;

namespace ShutdownTimer.Helpers
{
    /// <summary>
    /// Starts a background time-of-day timer every time the user signs in to Windows,
    /// using the per-user Run key (no admin rights needed).
    /// </summary>
    public static class AutoStart
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "HenGioTatMay";

        public static void Apply(bool enabled, int hours, int minutes)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKey))
                {
                    if (enabled)
                    {
                        string command = $"\"{Application.ExecutablePath}\" /SetTime {hours:00}:{minutes:00} /TargetTimeOfDay /SetMode Launch /Background";
                        ExceptionHandler.Log("Registering autostart: " + command);
                        key.SetValue(ValueName, command);
                    }
                    else if (key.GetValue(ValueName) != null)
                    {
                        ExceptionHandler.Log("Removing autostart");
                        key.DeleteValue(ValueName, false);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.Log("Failed to update autostart: " + ex.Message);
                MessageBox.Show("Không thể cập nhật chế độ tự hẹn giờ khi mở máy.\n\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
