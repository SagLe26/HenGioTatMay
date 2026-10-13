using ShutdownTimer.Helpers;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ShutdownTimer
{
    public partial class Settings : Form
    {
        public Settings()
        {
            InitializeComponent();
        }

        private void Settings_Load(object sender, EventArgs e)
        {
            appLabel.Text = Application.ProductName + "@v" + Application.ProductVersion.Remove(Application.ProductVersion.LastIndexOf("."));
#if DEBUG
            appLabel.Text += "_debug";
#endif

            // Prevent font-fallback and subsequent layout issues. Segoe UI is used because it covers Vietnamese diacritics.
            this.Font = new Font("Segoe UI", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);

            // Vietnamese link texts are longer than the original ones, so place them by their actual width
            appSourceLinkLabel.Left = appLicenseLinkLabel.Right + 6;
            faSourceLinkLabel.Left = faLicenseLinkLabel.Right + 6;

            aboutRichTextBox.Text =
                "Hẹn giờ tắt máy (Shutdown Timer Classic - bản Việt hóa)\n\n" +
                "Chọn một thời điểm và để máy tính tự tắt, khởi động lại, ngủ... kể cả khi bạn không ngồi trước máy.\n\n" +
                "Bản Việt hóa by SangLe, bổ sung tính năng cảnh báo trước khi hết giờ (mặc định 5 phút).\n\n" +
                "Ứng dụng gốc: Shutdown Timer Classic của Lukas Langrock, phát hành theo giấy phép MIT.\n" +
                "Biểu tượng: Font Awesome (giấy phép CC BY 4.0).\n\n" +
                "Nút \"Email\" và \"Báo lỗi GitHub\" bên dưới dẫn tới tác giả gốc (tiếng Anh) - chỉ dùng cho lỗi của ứng dụng gốc.";

            LoadSettings();
        }

        private void Settings_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveSettings();
        }

        private void RememberStateCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (rememberStateCheckBox.Checked)
            {
                SettingsProvider.Settings.RememberLastState = true;
                customDefaultsGroupBox.Enabled = false;
            }
            else
            {
                SettingsProvider.Settings.RememberLastState = false;
                customDefaultsGroupBox.Enabled = true;
            }
        }

        private void ClearSettingsButton_Click(object sender, EventArgs e)
        {
            SettingsProvider.ClearSettings();
            LoadSettings();
        }

        private void WarningEnabledCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            warningMinutesNumericUpDown.Enabled = warningEnabledCheckBox.Checked;
            warningSoundCheckBox.Enabled = warningEnabledCheckBox.Checked;
            postponeNumericUpDown.Enabled = warningEnabledCheckBox.Checked;
        }

        private void AutoStartCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            autoStartHoursNumericUpDown.Enabled = autoStartCheckBox.Checked;
            autoStartMinutesNumericUpDown.Enabled = autoStartCheckBox.Checked;
        }

        private void LoadSettings()
        {
            // general controls
            rememberStateCheckBox.Checked = SettingsProvider.Settings.RememberLastState;
            trayiconThemeComboBox.Text = ActionNames.ThemeToDisplay(SettingsProvider.Settings.TrayIconTheme);
            rememberLastScreenPositionUI.Checked = SettingsProvider.Settings.RememberLastScreenPositionUI;
            rememberLastScreenPositionCountdown.Checked = SettingsProvider.Settings.RememberLastScreenPositionCountdown;
            enableMultipleInstances.Checked = SettingsProvider.Settings.EnableMultipleInstances;

            // default timer
            actionComboBox.Text = ActionNames.ToDisplay(SettingsProvider.Settings.DefaultTimer.Action);
            gracefulCheckBox.Checked = SettingsProvider.Settings.DefaultTimer.Graceful;
            preventSleepCheckBox.Checked = SettingsProvider.Settings.DefaultTimer.PreventSleep;
            backgroundCheckBox.Checked = SettingsProvider.Settings.DefaultTimer.Background;
            countdownModeRadioButton.Checked = SettingsProvider.Settings.DefaultTimer.CountdownMode;
            timeOfDayModeRadioButton.Checked = !SettingsProvider.Settings.DefaultTimer.CountdownMode;
            hoursNumericUpDown.Value = SettingsProvider.Settings.DefaultTimer.Hours;
            minutesNumericUpDown.Value = SettingsProvider.Settings.DefaultTimer.Minutes;
            secondsNumericUpDown.Value = SettingsProvider.Settings.DefaultTimer.Seconds;

            // warning
            warningEnabledCheckBox.Checked = SettingsProvider.Settings.WarningEnabled ?? true;
            warningMinutesNumericUpDown.Value = SettingsProvider.Settings.WarningMinutes ?? 5;
            warningSoundCheckBox.Checked = SettingsProvider.Settings.WarningSound ?? true;
            postponeNumericUpDown.Value = SettingsProvider.Settings.PostponeMinutes ?? 10;
            WarningEnabledCheckBox_CheckedChanged(this, EventArgs.Empty);

            // autostart
            autoStartCheckBox.Checked = SettingsProvider.Settings.AutoStartEnabled;
            autoStartHoursNumericUpDown.Value = SettingsProvider.Settings.AutoStartHours;
            autoStartMinutesNumericUpDown.Value = SettingsProvider.Settings.AutoStartMinutes;
            AutoStartCheckBox_CheckedChanged(this, EventArgs.Empty);

            // advanced settings
            forceIfHungFlagRadioButton.Checked = !SettingsProvider.Settings.ForceIfHungFlag;
            forceFlagRadioButton.Checked = SettingsProvider.Settings.ForceIfHungFlag;
            disableAlwaysOnTopCheckBox.Checked = SettingsProvider.Settings.DisableAlwaysOnTop;
            disableAnimationsCheckBox.Checked = SettingsProvider.Settings.DisableAnimations;
            setBackgroundColorLinkLabel.Enabled = disableAnimationsCheckBox.Checked;
            disableNotificationsCheckBox.Checked = SettingsProvider.Settings.DisableNotifications;
            passwordCheckBox.Checked = SettingsProvider.Settings.PasswordProtection;
            enableAdaptiveCountdownTextSizeCheckBox.Checked = SettingsProvider.Settings.AdaptiveCountdownTextSize;
            hideTrayIconCheckBox.Checked = SettingsProvider.Settings.HideTrayIcon;
            if (SettingsProvider.Settings.BackgroundColor == Color.Transparent) { transparentWindowCheckBox.Checked = true; }
            saveLogsCheckBox.Checked = SettingsProvider.Settings.SaveEventLogOnExit;
        }

        private void SaveSettings()
        {
            // general controls
            SettingsProvider.Settings.RememberLastState = rememberStateCheckBox.Checked;
            SettingsProvider.Settings.TrayIconTheme = ActionNames.ThemeToInternal(trayiconThemeComboBox.Text);
            SettingsProvider.Settings.RememberLastScreenPositionUI = rememberLastScreenPositionUI.Checked;
            SettingsProvider.Settings.RememberLastScreenPositionCountdown = rememberLastScreenPositionCountdown.Checked;
            SettingsProvider.Settings.EnableMultipleInstances = enableMultipleInstances.Checked;

            // default timer
            if (!SettingsProvider.Settings.RememberLastState)
            {
                SettingsProvider.Settings.DefaultTimer.Action = ActionNames.ToInternal(actionComboBox.Text);
                SettingsProvider.Settings.DefaultTimer.Graceful = gracefulCheckBox.Checked;
                SettingsProvider.Settings.DefaultTimer.PreventSleep = preventSleepCheckBox.Checked;
                SettingsProvider.Settings.DefaultTimer.Background = backgroundCheckBox.Checked;
                SettingsProvider.Settings.DefaultTimer.CountdownMode = countdownModeRadioButton.Checked;
                SettingsProvider.Settings.DefaultTimer.Hours = Convert.ToInt32(hoursNumericUpDown.Value);
                SettingsProvider.Settings.DefaultTimer.Minutes = Convert.ToInt32(minutesNumericUpDown.Value);
                SettingsProvider.Settings.DefaultTimer.Seconds = Convert.ToInt32(secondsNumericUpDown.Value);
            }

            // warning
            SettingsProvider.Settings.WarningEnabled = warningEnabledCheckBox.Checked;
            SettingsProvider.Settings.WarningMinutes = Convert.ToInt32(warningMinutesNumericUpDown.Value);
            SettingsProvider.Settings.WarningSound = warningSoundCheckBox.Checked;
            SettingsProvider.Settings.PostponeMinutes = Convert.ToInt32(postponeNumericUpDown.Value);

            // autostart
            SettingsProvider.Settings.AutoStartEnabled = autoStartCheckBox.Checked;
            SettingsProvider.Settings.AutoStartHours = Convert.ToInt32(autoStartHoursNumericUpDown.Value);
            SettingsProvider.Settings.AutoStartMinutes = Convert.ToInt32(autoStartMinutesNumericUpDown.Value);
            AutoStart.Apply(SettingsProvider.Settings.AutoStartEnabled, SettingsProvider.Settings.AutoStartHours, SettingsProvider.Settings.AutoStartMinutes);

            // advanced settings
            SettingsProvider.Settings.ForceIfHungFlag = forceFlagRadioButton.Checked;
            SettingsProvider.Settings.DisableAlwaysOnTop = disableAlwaysOnTopCheckBox.Checked;
            SettingsProvider.Settings.DisableAnimations = disableAnimationsCheckBox.Checked;
            SettingsProvider.Settings.DisableNotifications = disableNotificationsCheckBox.Checked;
            SettingsProvider.Settings.AdaptiveCountdownTextSize = enableAdaptiveCountdownTextSizeCheckBox.Checked;
            SettingsProvider.Settings.HideTrayIcon = hideTrayIconCheckBox.Checked;
            SettingsProvider.Settings.PasswordProtection = passwordCheckBox.Checked;
            SettingsProvider.Settings.SaveEventLogOnExit = saveLogsCheckBox.Checked;

            SettingsProvider.Save();
        }

        private void GithubLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/lukaslangrock/ShutdownTimerClassic");
        }

        private void AppLicenseLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/lukaslangrock/ShutdownTimerClassic/blob/master/LICENSE");
        }

        private void AppSourceLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/lukaslangrock/ShutdownTimerClassic");
        }

        private void FALicenseLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://fontawesome.com/license/free");
        }

        private void FASourceLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/FortAwesome/Font-Awesome");
        }

        private void GithubButton_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/lukaslangrock/ShutdownTimerClassic/issues");
        }

        private void EmailButton_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("mailto:lukas.langrock@outlook.de");
        }

        private void ForceFlagDocsLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://learn.microsoft.com/vi-vn/windows/win32/api/winuser/nf-winuser-exitwindowsex#parameters");
        }

        private void LogButton_Click(object sender, EventArgs e)
        {
            ExceptionHandler.CreateManualLog();
        }

        private void SetBackgroundColorLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog
            {
                Color = SettingsProvider.Settings.BackgroundColor,
                FullOpen = true
            };
            DialogResult result = colorDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                SettingsProvider.Settings.BackgroundColor = colorDialog.Color;
            }
        }

        private void TransparentWindowCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (transparentWindowCheckBox.Checked)
            {
                SettingsProvider.Settings.BackgroundColor = Color.Transparent;
            }
            else
            {
                SettingsProvider.Settings.BackgroundColor = Color.Blue;
            }
        }

        private void DisableAnimationsCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            setBackgroundColorLinkLabel.Enabled = disableAnimationsCheckBox.Checked;
            transparentWindowCheckBox.Enabled = disableAnimationsCheckBox.Checked;
        }

        private void openAppDataLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\Shutdown Timer Classic");
        }

        private void hideTrayIconCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (hideTrayIconCheckBox.Checked)
            {
                // hiding the trayicon prevents notifications
                disableNotificationsCheckBox.Enabled = false;

                // ensure user understands implications from this action
                if (hideTrayIconCheckBox.Focused)
                {
                    DialogResult result = MessageBox.Show("Nếu ẩn biểu tượng khay hệ thống, bạn sẽ KHÔNG thể điều khiển ứng dụng khi nó đang chạy ẩn.\nCách duy nhất để dừng lúc đó là tắt ứng dụng bằng Task Manager.\n\nThông báo dạng bong bóng của Windows cũng sẽ ngừng hoạt động (hộp cảnh báo trước khi hết giờ vẫn hiện).\n\nBạn có chắc muốn bật tùy chọn này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result != DialogResult.Yes)
                    {
                        hideTrayIconCheckBox.Checked = false;
                    }
                }
            } else
            {
                // hiding the trayicon prevents notifications
                disableNotificationsCheckBox.Enabled = true;
            }
        }
    }
}
