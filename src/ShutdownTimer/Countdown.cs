using ShutdownTimer.Helpers;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace ShutdownTimer
{
    public partial class Countdown : Form
    {
        public string Password { get; set; } // if value is not empty then a password will be required to change or disable the countdown
        public bool IsUserLaunched { get; set; } // false if launched from CLI
        public bool IsForegroundUI { get; set; } // disables form UI updates when set to false (used for running in background)
        public bool IsReadOnly { get; set; } // disables all UI controls and exit dialogs when true

        private TimeSpan lastStateUITimeSpan; // used to limit UI events that should only be executed once per second instead of once per update
        private bool ignoreClose; // true: cancel close events without asking | false: default behaviour (if ignoreClose == true, allowClose will be ignored)
        private bool allowClose; // true: accept close without asking | false: Ask user to confirm closing
        private int lockState = 0; // used for Password Protection free/locked/unlocked
        private int logTimerCounter = 0; // used to log events every 10,000 timer ticks
        private bool warningShown; // true once the pre-action warning has been shown for the current countdown
        private WarningForm warningForm; // always-on-top warning shown shortly before the power action
        private ToolStripMenuItem postponeMenuItem; // tray menu entry to postpone the power action

        private static bool WarningEnabled => SettingsProvider.Settings.WarningEnabled ?? true;
        private static int WarningMinutes => SettingsProvider.Settings.WarningMinutes ?? 5;
        private static int PostponeMinutes => SettingsProvider.Settings.PostponeMinutes ?? 10;

        public Countdown()
        {
            InitializeComponent();
        }

        public void UpdateExternal(TimeSpan ts)
        {
            this.Invoke(new Action(() => UpdateUI(ts)));
        }

        public void ExitExternal()
        {
            this.Invoke(new Action(() =>
            {
                ignoreClose = false;
                allowClose = true;
                CloseWarning();
                ExecutionState.SetThreadExecutionState(ExecutionState.EXECUTION_STATE.ES_CONTINUOUS); // clear ES before form closes
                this.Close();
            }));
        }

        #region "form events"

        // entrypoint
        private void Countdown_Load(object sender, EventArgs e)
        {
            ExceptionHandler.Log("Check multiple instances setting");

            if (!SettingsProvider.Settings.EnableMultipleInstances)
            {
                ExceptionHandler.Log("Multiple instances disabled");

                ExceptionHandler.Log("Checking for running instance");
                if (!ApplicationInstanceManager.IsSingleInstance())
                {
                    MessageBox.Show("Ứng dụng đang chạy ở một cửa sổ khác rồi. Nếu muốn mở nhiều cửa sổ cùng lúc, hãy bật tùy chọn \"Cho phép mở nhiều cửa sổ ứng dụng\" trong phần Cài đặt.\n\nỨng dụng sẽ thoát...", "Ứng dụng đang chạy!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ExceptionHandler.Log("Another instance detected; exiting");
                    Application.Exit();
                }
            }
            else
            {
                ExceptionHandler.Log("Multiple instances allowed");
            }

            ExceptionHandler.Log("Starting timer clock");
            Timer.Start();

            ExceptionHandler.Log("Preparing UI");

            // Set custom background color / transparency

            if (SettingsProvider.Settings.DisableAnimations)
            {
                if (SettingsProvider.Settings.BackgroundColor == Color.Transparent)
                {
                    BackColor = Color.Black;
                    TransparencyKey = Color.Black;
                    FormBorderStyle = FormBorderStyle.None;
                }
                else
                {
                    BackColor = SettingsProvider.Settings.BackgroundColor;
                }
            }

            // Set trayIcon icon to the opposite of the selected theme
            bool lighttheme;

            if (SettingsProvider.Settings.TrayIconTheme == "Light") { lighttheme = true; }
            else if (SettingsProvider.Settings.TrayIconTheme == "Dark") { lighttheme = false; }
            else { lighttheme = WindowsAPIs.SystemUsesLightTheme(); }

            // When the dark theme is selected we are using the light icon to generate contrast (and vice versa), you wouldn't want a white icon on a white background.
            notifyIcon.Icon = lighttheme ? Properties.Resources.icon_dark : Properties.Resources.icon_light;

            // Hide tray icon if enabled in settings
            notifyIcon.Visible = !SettingsProvider.Settings.HideTrayIcon;

            // Load password and set the lock state
            if (!String.IsNullOrEmpty(Password))
            {
                ExceptionHandler.Log("Password configured");
                ChangeLockState("locked");
            }

            /// Setup UI

            titleLabel.Text = GetTitle();

            TopMost = !SettingsProvider.Settings.DisableAlwaysOnTop;

            // Prevent font-fallback and subsequent layout issues. Segoe UI is used because it covers Vietnamese diacritics.
            this.Font = new Font("Segoe UI", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);

            // Tray/context menu entry for postponing the power action (inserted right after "Pause")
            postponeMenuItem = new ToolStripMenuItem("Hoãn thêm " + PostponeMinutes + " phút");
            postponeMenuItem.Click += (s, args) => PostponeTimer();
            contextMenuStrip.Items.Insert(contextMenuStrip.Items.IndexOf(timerPauseMenuItem) + 1, postponeMenuItem);

            if (!IsForegroundUI)
            {
                HideUI();
            }

            if (IsReadOnly)
            {
                ignoreClose = true;
                contextMenuStrip.Enabled = false;
            }

            if (!IsUserLaunched) // disable restart app menu button because it would also keep the CLI args so the countdown would restart so it's basically useless
            {
                appRestartMenuItem.Enabled = false;
            }

            // Check if the user has opted to remember the last Countdown screen position,
            // and if LastScreenPosition is available (not null), apply its X and Y coordinates to position the form.

            if (SettingsProvider.Settings.RememberLastScreenPositionCountdown && SettingsProvider.Settings.LastScreenPositionCountdown != null)
            {
                this.Location = new Point(SettingsProvider.Settings.LastScreenPositionCountdown.X, SettingsProvider.Settings.LastScreenPositionCountdown.Y);
            }

            ExceptionHandler.Log("UI prepared");

            ExceptionHandler.Log("Updating UI");
            UpdateUI(Timer.CountdownTimeSpan);

            ExceptionHandler.Log("Countdown sequence started");
        }

        /// <summary>
        /// Resize countdown text if enabled in settings
        /// </summary>
        private void Countdown_SizeChanged(object sender, EventArgs e)
        {
            if (SettingsProvider.Settings.AdaptiveCountdownTextSize)
            {
                float defaultWidth = 375;
                float defaultHeight = 185;
                float defaultFontSize = 24;

                float scaleX = Size.Width / defaultWidth;
                float scaleY = Size.Height / defaultHeight;
                float scaledSize = defaultFontSize * Math.Min(scaleX, scaleY);
                float newSize = Math.Max(defaultFontSize, scaledSize);

                if (timeLabel.Font.Size == newSize) return;

                var previous = timeLabel.Font;
                timeLabel.Font = new Font(previous.FontFamily, newSize, previous.Style);
                previous.Dispose();
            }
        }

        /// <summary>
        /// Clicking on the lock-icon will allow the user to change the lock state
        /// </summary>
        private void LockStatePictureBox_Click(object sender, EventArgs e)
        {
            ExceptionHandler.Log("Lock icon clicked");

            switch (lockState)
            {
                case 0: // lock state 'free': nothing needs to be done
                    ExceptionHandler.Log("Error: lockState = free, the user should not be able to click the icon as it should be invisible and deactivated");
                    break;

                case 1: // lock state 'locked': ask user for password to unlock
                    ExceptionHandler.Log("LockState=locked: requesting password");
                    UnlockUIByPassword();
                    break;

                case 2: // lock state 'unlocked': change lockstate to 'locked'
                    ExceptionHandler.Log("LockState=unlocked: confirming re-lock");
                    DialogResult result = MessageBox.Show("Bạn có muốn khóa lại bộ đếm ngược không?", "Bảo vệ bằng mật khẩu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        ExceptionHandler.Log("User confirmed lock");
                        ChangeLockState("locked");
                    }
                    else { ExceptionHandler.Log("User kept UI unlocked"); }
                    break;
            }
        }

        /// <summary>
        /// Saves the last Countdown position
        /// </summary>
        private void SaveSettings()
        {
            ExceptionHandler.Log("Saving settings");

            // Only store last screen position if setting is enabled and countdown is not in background
            if (SettingsProvider.Settings.RememberLastScreenPositionCountdown && IsForegroundUI)
            {
                SettingsProvider.Settings.LastScreenPositionCountdown = new LastScreenPosition
                {
                    X = this.Location.X,
                    Y = this.Location.Y
                };
            }

            SettingsProvider.Save();

            ExceptionHandler.Log("Settings saved");
        }

        /// <summary>
        /// Logic to prevent or ignore unwanted close events and notify the user.
        /// </summary>
        private void Countdown_FormClosing(object sender, FormClosingEventArgs e)
        {
            ExceptionHandler.Log("Form closing event");
            if (ignoreClose) // Ignore closing event
            {
                e.Cancel = true;
                ExceptionHandler.Log("Close ignored (ignoreClose)");
                return;
            }
            else if (!allowClose && !SettingsProvider.Settings.DisableNotifications) // Ask user for confirmation
            {
                e.Cancel = true;
                ExceptionHandler.Log("Prompting user to confirm exit");
                string caption = "Bạn chắc chứ?";
                string message = "Bạn có thật sự muốn hủy hẹn giờ không?";
                DialogResult question = MessageBox.Show(message, caption, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (question == DialogResult.Yes) { ExceptionHandler.Log("User confirmed exit"); ExitApplication(); return; }
            }
            else if (!allowClose) // Just close without asking first, as user has disabled confirmations in settings
            {
                e.Cancel = true;
                ExceptionHandler.Log("Exiting without confirmation (DisableNotifications=true)");
                ExitApplication();
                return;
            }
            // allowClose == true is not handled and if ignoreClose == false, the application will exit
            ExceptionHandler.Log("Form closing");
            //ExceptionHandler.CreateAutoLogIfApplicable();
        }

        #endregion

        #region "form actions / state changes"

        /// <summary>
        /// Stops the countdown, displays an exit message and closes exits the application.
        /// Notice: This logic allows for a graceful exit and is therefore initially called by Countdown_FormClosing before redirecting there again through Application.Exit();
        /// </summary>
        private void ExitApplication()
        {
            ExceptionHandler.Log("Exit requested");

            if (lockState == 1)
            {
                ExceptionHandler.Log("Exit halted by password protection");
                if (UnlockUIByPassword(true)) { ExceptionHandler.Log("Password accepted; resuming exit"); ExitApplication(); }
            }
            else
            {
                ExceptionHandler.Log("Exiting application");

                ignoreClose = false;
                allowClose = true;
                ExceptionHandler.Log("Pausing timer");
                Timer.Pause();
                ExceptionHandler.Log("Sending cancellation notification");
                CloseWarning();
                SendNotification("Đã hủy hẹn giờ thành công!\nỨng dụng sẽ đóng lại."); // Show windows toast notification as confirmation
                ExceptionHandler.Log("Saving settings");
                SaveSettings();
                ExceptionHandler.Log("Clearing EXECUTION_STATE flags");
                ExecutionState.SetThreadExecutionState(ExecutionState.EXECUTION_STATE.ES_CONTINUOUS);
                ExceptionHandler.Log("Exit");
                Application.Exit();
            }
        }

        /// <summary>
        /// Restarts the application.
        /// </summary>
        private void RestartApplication()
        {
            ExceptionHandler.Log("Restart requested");
            if (lockState == 1)
            {
                ExceptionHandler.Log("Restart halted by password protection");
                if (UnlockUIByPassword(true)) { ExceptionHandler.Log("Password accepted; resuming restart"); RestartApplication(); }
            }
            else
            {
                ExceptionHandler.Log("Restarting application");

                ignoreClose = false;
                allowClose = true;
                ExceptionHandler.Log("Pausing timer");
                Timer.Pause();
                ExceptionHandler.Log("Saving settings");
                SaveSettings();
                ExceptionHandler.Log("Clearing EXECUTION_STATE flags");
                ExecutionState.SetThreadExecutionState(ExecutionState.EXECUTION_STATE.ES_CONTINUOUS);
                ExceptionHandler.Log("Restart");
                Application.Restart();
            }
        }

        /// <summary>
        /// Resets the timer to initial values.
        /// </summary>
        private void ResetTimer()
        {

            ExceptionHandler.Log("Reset requested");
            if (lockState == 1)
            {
                ExceptionHandler.Log("Reset halted by password protection");
                if (UnlockUIByPassword(true)) { ExceptionHandler.Log("Password accepted; resuming reset"); ResetTimer(); }
            }
            else
            {
                ExceptionHandler.Log("Resetting timer");
                Timer.Reset();
                ResetWarning();
                ExceptionHandler.Log("Update UI");
                UpdateUI(Timer.CountdownTimeSpan);
                if (this.WindowState == FormWindowState.Minimized) { SendNotification("Đã đếm lại từ đầu. Thời gian còn lại: " + FormatDuration(Timer.CountdownTimeSpan) + "."); }
            }
        }

        /// <summary>
        /// Pauses/Resumes the countdown timer
        /// </summary>
        private void PauseResumeTimer()
        {
            if (Timer.IsRunning())
            {
                Timer.Pause();
                timerPauseMenuItem.Text = "Tiếp tục";
                titleLabel.Text = "Tạm dừng: " + ActionNames.ToDisplay(Timer.Action);
            }
            else
            {
                Timer.Resume();
                timerPauseMenuItem.Text = "Tạm dừng";
                titleLabel.Text = GetTitle();
            }
        }

        /// <summary>
        /// Title shown in the countdown window, e.g. "Hẹn giờ tắt máy"
        /// </summary>
        private static string GetTitle()
        {
            string action = ActionNames.ToDisplay(Timer.Action) ?? "";
            if (action.Length > 0) { action = Char.ToLower(action[0]) + action.Substring(1); }
            return "Hẹn giờ " + action;
        }

        /// <summary>
        /// Human readable duration, e.g. "1 giờ 5 phút 0 giây"
        /// </summary>
        private static string FormatDuration(TimeSpan ts)
        {
            (int hours, int minutes, int seconds) = Numerics.ConvertTimeSpan(ts);
            return hours + " giờ " + minutes + " phút " + seconds + " giây";
        }

        /// <summary>
        /// Adds the configured postpone time to the countdown (asks for the password first if the countdown is locked)
        /// </summary>
        private void PostponeTimer()
        {
            ExceptionHandler.Log("Postpone requested");

            if (IsReadOnly) { return; }

            warningForm?.Hide(); // keep the password prompt from being covered by the always-on-top warning
            if (lockState == 1 && !UnlockUIByPassword(true))
            {
                ExceptionHandler.Log("Postpone halted by password protection");
                warningForm?.Show();
                return;
            }

            Timer.CountdownTimeSpan = Timer.CountdownTimeSpan.Add(TimeSpan.FromMinutes(PostponeMinutes));
            ExceptionHandler.Log("Countdown postponed by " + PostponeMinutes + " minutes");
            ResetWarning();
            UpdateUI(Timer.GetTimeRemaining());
            SendNotification("Đã hoãn thêm " + PostponeMinutes + " phút. Thời gian còn lại: " + FormatDuration(Timer.GetTimeRemaining()) + ".");
        }

        /// <summary>
        /// Cancels the timer from the warning window (asks for the password first if the countdown is locked)
        /// </summary>
        private void CancelTimerFromWarning()
        {
            ExceptionHandler.Log("Cancel requested from warning window");

            warningForm?.Hide();
            if (lockState == 1 && !UnlockUIByPassword(true))
            {
                ExceptionHandler.Log("Cancel halted by password protection");
                warningForm?.Show();
                return;
            }

            ExitApplication();
        }

        /// <summary>
        /// Shows the warning once the remaining time drops below the configured threshold and keeps its clock updated.
        /// </summary>
        private void CheckWarning(TimeSpan ts)
        {
            if (warningForm != null && !warningForm.IsDisposed)
            {
                warningForm.UpdateRemaining(ts);
            }

            if (warningShown || !WarningEnabled || !Timer.IsRunning()) { return; }

            TimeSpan threshold = TimeSpan.FromMinutes(WarningMinutes);
            if (ts > threshold || ts <= TimeSpan.Zero) { return; }

            warningShown = true;

            // The user just picked a countdown shorter than the warning lead time, so they already know - don't nag.
            // Launches from arguments (e.g. autostart at sign-in) still warn: nobody chose the time just now.
            if (IsUserLaunched && Timer.CountdownTimeSpan <= threshold)
            {
                ExceptionHandler.Log("Skipping warning: countdown was set shorter than the warning time");
                return;
            }

            ShowWarning(ts);
        }

        private void ShowWarning(TimeSpan ts)
        {
            ExceptionHandler.Log("Showing pre-action warning");

            int minutesLeft = Math.Max(1, (int)Math.Ceiling(ts.TotalMinutes)); // may be below the threshold, e.g. after a short postpone
            string message = "Còn " + minutesLeft + " phút nữa máy tính sẽ " + ActionNames.ToSentence(Timer.Action) + ". Hãy lưu lại công việc!";

            // Windows notification (works even when the countdown runs in the background)
            if (notifyIcon.Visible)
            {
                notifyIcon.ShowBalloonTip(10000, "Sắp hết giờ!", message, ToolTipIcon.Warning);
            }

            if (SettingsProvider.Settings.WarningSound ?? true)
            {
                System.Media.SystemSounds.Exclamation.Play();
            }

            CloseWarning();
            warningForm = new WarningForm(Timer.Action, PostponeMinutes, !IsReadOnly);
            warningForm.PostponeRequested += (s, e) => PostponeTimer();
            warningForm.CancelRequested += (s, e) => CancelTimerFromWarning();
            warningForm.UpdateRemaining(ts);
            warningForm.Show();
        }

        /// <summary>
        /// Allows the warning to be shown again (after reset, postpone or a new countdown)
        /// </summary>
        private void ResetWarning()
        {
            warningShown = false;
            CloseWarning();
        }

        private void CloseWarning()
        {
            if (warningForm != null && !warningForm.IsDisposed)
            {
                warningForm.Close();
            }
            warningForm = null;
        }

        /// <summary>
        /// Shows a Dialog for setting a new countdown time
        /// </summary>
        private void ShowSetNewCountdownDialog()
        {
            ExceptionHandler.Log("Prompting for new countdown time");
            using (var form = new InputBox())
            {
                form.Title = "Đặt thời gian mới";
                form.Message = "Nhập thời gian đếm ngược mới theo dạng giờ:phút:giây hoặc giờ:phút.\nVí dụ: 1:30 = 1 tiếng 30 phút; 0:45:00 = 45 phút.\n\nThời gian mới sẽ thay thế bộ đếm hiện tại.";
                TopMost = false;
                form.ShowDialog();
                TopMost = !SettingsProvider.Settings.DisableAlwaysOnTop;
                if (form.DialogResult == DialogResult.None || form.DialogResult == DialogResult.Cancel)
                {
                    return;
                }
                else if (form.ReturnValue == "" || form.ReturnValue == null)
                {
                    ExceptionHandler.Log("Update aborted: no input");
                    MessageBox.Show("Đã hủy: bạn chưa nhập thời gian mới!", "Đặt thời gian mới", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    ExceptionHandler.Log("Parsing new time input");
                    try
                    {
                        String[] values = form.ReturnValue.Split(':');
                        if (values.Length == 2) // HH:mm
                        {
                            int newHours = Convert.ToInt32(values[0]);
                            int newMinutes = Convert.ToInt32(values[1]);
                            Timer.CountdownTimeSpan = new TimeSpan(newHours, newMinutes, 0);
                            Timer.Reset();
                            ResetWarning();

                            ExceptionHandler.Log("Countdown updated (HH:mm)");
                        }
                        else if (values.Length == 3) // HH:mm:ss
                        {
                            int newHours = Convert.ToInt32(values[0]);
                            int newMinutes = Convert.ToInt32(values[1]);
                            int newSeconds = Convert.ToInt32(values[2]);
                            Timer.CountdownTimeSpan = new TimeSpan(newHours, newMinutes, newSeconds);
                            Timer.Reset();
                            ResetWarning();

                            ExceptionHandler.Log("Countdown updated (HH:mm:ss)");
                        }
                        else
                        {
                            ExceptionHandler.Log("Update aborted: malformed input");
                            MessageBox.Show("Đã hủy: thời gian bạn nhập không đúng định dạng (ví dụ đúng: 1:30 hoặc 0:45:00)!", "Đặt thời gian mới", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception)
                    {
                        ExceptionHandler.Log("Update aborted: input processing error");
                        MessageBox.Show("Đã hủy: thời gian bạn nhập không hợp lệ (chỉ dùng chữ số và dấu hai chấm, ví dụ 1:30) hoặc có lỗi nội bộ khi xử lý.", "Đặt thời gian mới", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Hides countdown window
        /// </summary>
        private void HideUI()
        {
            ExceptionHandler.Log("Hiding UI");

            timerUIHideMenuItem.Enabled = false;
            timerUIShowMenuItem.Enabled = true;
            TopMost = false;
            ShowInTaskbar = false;
            WindowState = FormWindowState.Minimized;
            IsForegroundUI = false;
            ignoreClose = true; // Prevent closing (and closing dialog) after ShowInTaskbar changed
            Hide();

            SendNotification("Bộ hẹn giờ đã được ẩn xuống khay hệ thống. Bấm chuột phải vào biểu tượng ở góc phải thanh Taskbar để xem thêm.");
        }

        /// <summary>
        /// Shows countdown window
        /// </summary>
        private void ShowUI()
        {
            ExceptionHandler.Log("Showing UI");

            Show();
            timerUIHideMenuItem.Enabled = true;
            timerUIShowMenuItem.Enabled = false;
            TopMost = !SettingsProvider.Settings.DisableAlwaysOnTop;
            ShowInTaskbar = true;
            WindowState = FormWindowState.Normal;
            IsForegroundUI = true;
            ignoreClose = true; // Prevent closing (and closing dialog) after ShowInTaskbar changed

            UpdateUI(Timer.GetTimeRemaining());

            // Re-Enable close question after the main thread has moved on and the close event raised from the this. ShowInTaskbar has been ignored
            new Thread(() =>
            {
                Thread.CurrentThread.IsBackground = true;
                Thread.Sleep(100); // Waiting to make sure the main thread has moved on and successfully
                ignoreClose = false; // Re-Enable close question
            }).Start();
        }

        /// <summary>
        /// Lock / Unlock the UI and update the picturebox
        /// </summary>
        private void ChangeLockState(string newLockState)
        {
            ExceptionHandler.Log("Switching to lockState: " + newLockState);

            switch (newLockState)
            {
                case "free":
                    lockState = 0;
                    lockStatePictureBox.Image = null;
                    lockStatePictureBox.Visible = false;
                    lockStatePictureBox.Enabled = false;
                    break;

                case "locked":
                    lockState = 1;
                    lockStatePictureBox.Image = Properties.Resources.fa_lock_white;
                    lockStatePictureBox.Visible = true;
                    lockStatePictureBox.Enabled = true;
                    break;

                case "unlocked":
                    lockState = 2;
                    lockStatePictureBox.Image = Properties.Resources.fa_unlock_white;
                    lockStatePictureBox.Visible = true;
                    lockStatePictureBox.Enabled = true;
                    break;
            }
        }

        private bool UnlockUIByPassword(bool reasonBecauseOfAction = false)
        {
            ExceptionHandler.Log("Unlock has been requested");

            string message;
            if (reasonBecauseOfAction)
            {
                message = "Bộ đếm ngược này đã được khóa bằng mật khẩu. Nhập mật khẩu để mở khóa.\n" +
                    "Sau đó bạn có thể khóa lại bằng cách bấm vào biểu tượng ổ khóa.";
            }
            else
            {
                message = "Nhập mật khẩu để mở khóa bộ đếm ngược.\n\n" +
                    "Sau đó bạn có thể khóa lại bằng cách bấm vào biểu tượng ổ khóa.";
            }

            using (var form = new InputBox())
            {
                form.Title = "Nhập mật khẩu";
                form.Message = message;
                form.PasswordMode = true;
                TopMost = false;
                var result = form.ShowDialog();
                TopMost = !SettingsProvider.Settings.DisableAlwaysOnTop;
                if (form.ReturnValue == Password)
                {
                    ExceptionHandler.Log("Successfully unlocked");
                    ChangeLockState("unlocked");
                    return true;
                }
                else
                {
                    ExceptionHandler.Log("Unlock has failed");
                    MessageBox.Show("Sai mật khẩu!\n\nBộ đếm ngược sẽ vẫn bị khóa cho đến khi nhập đúng mật khẩu.", "Bảo vệ bằng mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        /// <summary>
        /// Sends a toast notification (or tray menu balloon tip on legacy systems) to the user, unless it was disabled in settings
        /// </summary>
        /// <param name="message">Message content to be displayed in notification</param>
        private void SendNotification(string message)
        {
            if (!SettingsProvider.Settings.DisableNotifications)
            {
                ExceptionHandler.Log("Sending notification: " + message);
                notifyIcon.BalloonTipText = message;
                notifyIcon.ShowBalloonTip(5000);
            }
        }

        #endregion

        #region "tray menu events"

        /// <summary>
        /// Pause/Resume timer option in the tray menu
        /// 
        /// </summary>
        private void TimerPauseMenuItem_Click(object sender, EventArgs e)
        {
            ExceptionHandler.Log("Trying to pause/resume countdown");

            if (lockState == 1)
            {
                ExceptionHandler.Log("Attempt halted due to password protection");
                if (UnlockUIByPassword(true)) { ExceptionHandler.Log("Password protection passed"); PauseResumeTimer(); }
            }
            else
            {
                PauseResumeTimer();
            }
        }

        /// <summary>
        /// Update time option in the tray menu
        /// </summary>
        private void UpdateTimeMenuItem_Click(object sender, EventArgs e)
        {
            ExceptionHandler.Log("Trying to set a new countdown");

            if (lockState == 1)
            {
                ExceptionHandler.Log("Attempt halted due to password protection");
                if (UnlockUIByPassword(true)) { ExceptionHandler.Log("Password protection passed"); ShowSetNewCountdownDialog(); }
            }
            else
            {
                ShowSetNewCountdownDialog();
            }
        }

        /// <summary>
        /// Stop timer option in the tray menu
        /// </summary>
        private void TimerStopMenuItem_Click(object sender, EventArgs e)
        {
            ExitApplication();
        }

        /// <summary>
        /// Restart timer option in the tray menu
        /// </summary>
        private void TimerResetMenuItem_Click(object sender, EventArgs e)
        {
            ResetTimer();
        }

        /// <summary>
        /// Restart application option in the tray menu
        /// </summary>
        private void AppRestartMenuItem_Click(object sender, EventArgs e)
        {
            RestartApplication();
        }

        /// <summary>
        /// Hide countdown window option in the tray menu
        /// </summary>
        private void TimerUIHideMenuItem_Click(object sender, EventArgs e)
        {
            ExceptionHandler.Log("Trying to hide the UI");

            if (lockState == 1)
            {
                ExceptionHandler.Log("Attempt halted due to password protection");
                if (UnlockUIByPassword(true)) { ExceptionHandler.Log("Password protection passed"); HideUI(); }
            }
            else
            {
                HideUI();
            }
        }

        /// <summary>
        /// Show countdown window option in the tray menu
        /// </summary>
        private void TimerUIShowMenuItem_Click(object sender, EventArgs e)
        {
            ExceptionHandler.Log("Trying to show the UI");

            if (lockState == 1)
            {
                ExceptionHandler.Log("Attempt halted due to password protection");
                if (UnlockUIByPassword(true)) { ExceptionHandler.Log("Password protection passed"); ShowUI(); }
            }
            else
            {
                ShowUI();
            }
        }

        #endregion

        #region "ui updates"

        /// <summary>
        /// Updates the time label with current time left and applies the corresponding background color.
        /// </summary>
        private void UpdateUI(TimeSpan ts)
        {
            if (logTimerCounter <= 0)
            {
                ExceptionHandler.Log("Heartbeat: The countdown reads " + Numerics.ConvertTimeSpanToString(ts) + " with memory usage at " + Format.BytesToString(Process.GetCurrentProcess().PrivateMemorySize64) + ". Next heartbeat in 100,000 ticks.");
                logTimerCounter = 100000;
            }
            else
            {
                logTimerCounter--;
            }

            CheckWarning(ts);

            if (Math.Truncate(lastStateUITimeSpan.TotalSeconds) != Math.Truncate(ts.TotalSeconds)) // only if a full second passed between updates
            {
                // Save current ts to last state memory
                lastStateUITimeSpan = ts;

                // display every started second for one second instead of switching directly to the next lower second. makes for smoother display of time.
                if (ts.Milliseconds > 0)
                {
                    ts = ts.Add(TimeSpan.FromSeconds(1));
                }

                // Update time labels
                string elapsedTime = Numerics.ConvertTimeSpanToString(ts);
                timeLabel.Text = elapsedTime;
                timeMenuItem.Text = elapsedTime;

                if (IsForegroundUI) // UI for countdown window
                {
                    this.Text = "Đếm ngược";

                    // Decide which color/animation to use
                    if (!SettingsProvider.Settings.DisableAnimations)
                    {
                        if (ts.Days > 0 || ts.Hours > 0 || ts.Minutes >= 30) { BackColor = Color.ForestGreen; }
                        else if (ts.Minutes >= 10) { BackColor = Color.DarkOrange; }
                        else if (ts.Minutes >= 1) { BackColor = Color.OrangeRed; }
                        else
                        {
                            if (ts.Seconds % 2 == 0) { BackColor = Color.Red; }
                            else { BackColor = Color.Black; }
                        }
                    }
                }
                else // UI for tray menu
                {
                    this.Text = "Đếm ngược - " + elapsedTime;

                    // Decide which tray message to show (the 5 minute message is replaced by the warning window when the warning is enabled)
                    string what = ActionNames.ToSentence(Timer.Action);
                    if (ts.Days == 0 && ts.Hours == 2 && ts.Minutes == 0 && ts.Seconds == 00) { SendNotification("Còn 2 giờ nữa máy tính sẽ " + what + "."); }
                    else if (ts.Days == 0 && ts.Hours == 1 && ts.Minutes == 0 && ts.Seconds == 00) { SendNotification("Còn 1 giờ nữa máy tính sẽ " + what + "."); }
                    else if (ts.Days == 0 && ts.Hours == 0 && ts.Minutes == 30 && ts.Seconds == 00) { SendNotification("Còn 30 phút nữa máy tính sẽ " + what + "."); }
                    else if (!WarningEnabled && ts.Days == 0 && ts.Hours == 0 && ts.Minutes == 5 && ts.Seconds == 00) { SendNotification("Còn 5 phút nữa máy tính sẽ " + what + "."); }
                    else if (ts.Days == 0 && ts.Hours == 0 && ts.Minutes == 0 && ts.Seconds == 30) { SendNotification("Còn 30 giây nữa máy tính sẽ " + what + "!"); }
                }
            }

            // Correct window states if unexpected changes occur
            if (!IsForegroundUI && WindowState != FormWindowState.Minimized)
            {
                ExceptionHandler.Log("Application was set for background operation but form was visible, switching to foreground operation");
                ShowUI();
            }
            else if (IsForegroundUI && WindowState == FormWindowState.Minimized)
            {
                ExceptionHandler.Log("Application was set for foreground operation but form was minimized, switching to background operation");
                HideUI();
            }
        }
        #endregion
    }
}
