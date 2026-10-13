using ShutdownTimer.Helpers;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ShutdownTimer
{
    public partial class Menu : Form
    {
        public bool ApplyArgumentValues { get; set; }
        public int ArgTimeH { get; set; }
        public int ArgTimeM { get; set; }
        public int ArgTimeS { get; set; }
        public string ArgAction { get; set; }
        public string ArgMode { get; set; }
        public string ArgPassword { get; set; }
        public string ArgCommand { get; set; }
        public bool ArgGraceful { get; set; }
        public bool ArgPreventSleep { get; set; }
        public bool ArgBackground { get; set; }
        public bool ArgUseTimeOfDay { get; set; }

        private string password; // used for password protection
        private string command; // used for custom command
        private bool isConcluded = false; // true after form has concluded its function

        private string SelectedAction => ActionNames.ToInternal(actionComboBox.Text); // internal (English) action name of the combobox selection

        public Menu()
        {
            InitializeComponent();
        }

        #region "form events"

        private void Menu_Load(object sender, EventArgs e)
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

            ExceptionHandler.Log("Initializing form");

            versionLabel.Text = "v" + Application.ProductVersion.Remove(Application.ProductVersion.LastIndexOf(".")); // Display current version
#if DEBUG
            versionLabel.Text += "_debug";
#endif

            infoToolTip.SetToolTip(actionComboBox, "Tắt máy: tắt hẳn máy tính.\nKhởi động lại: tắt rồi bật lại máy.\nNgủ đông: lưu mọi thứ vào ổ cứng rồi tắt (mở lại sẽ tiếp tục như cũ).\nNgủ (Sleep): máy tạm nghỉ, tốn rất ít điện, bật lại rất nhanh.\nĐăng xuất: thoát khỏi tài khoản Windows hiện tại.\nKhóa máy: về màn hình khóa (cần mật khẩu để vào lại).\nLệnh tùy chỉnh: chạy một chương trình/lệnh do bạn nhập.");
            infoToolTip.SetToolTip(gracefulCheckBox, "Mặc định, các ứng dụng không chịu tự đóng sẽ bị ép đóng để đảm bảo máy tắt thành công." +
                "\n\nNếu chọn \"Nhẹ nhàng\", Windows sẽ chờ tất cả ứng dụng tự đóng rồi mới tắt." +
                "\nKhi đó máy có thể KHÔNG tắt được nếu có ứng dụng bị treo hoặc đang hỏi \"Bạn có muốn lưu không?\".");
            infoToolTip.SetToolTip(preventSleepCheckBox, "Tùy cài đặt nguồn điện, máy có thể tự ngủ sau một lúc không dùng đến." +
                "\nTùy chọn này giữ cho máy luôn thức để bộ hẹn giờ chạy đúng và tắt máy đúng giờ.");
            infoToolTip.SetToolTip(backgroundCheckBox, "Bắt đầu đếm ngược mà không hiện cửa sổ, chỉ hiện biểu tượng nhỏ ở khay hệ thống (góc phải thanh Taskbar).");
            infoToolTip.SetToolTip(countdownModeRadioButton, "Đếm ngược theo số giờ, phút, giây bạn nhập bên dưới,\nhết giờ thì thực hiện hành động.\nVí dụ: 1 giờ 30 phút = máy tắt sau 1 tiếng rưỡi nữa.");
            infoToolTip.SetToolTip(timeOfDayModeRadioButton, "Chọn giờ cụ thể trong ngày (đồng hồ 24 giờ) để thực hiện hành động.\nNếu giờ đó đã qua trong hôm nay, sẽ tính sang ngày mai.\nVí dụ: 23 giờ 0 phút = máy tắt lúc 11 giờ đêm.\n\nKhi bấm Bắt đầu, ứng dụng sẽ tự tính thời gian đếm ngược.\n");

            // Prevent font-fallback and subsequent layout issues. Segoe UI is used because it covers Vietnamese diacritics.
            this.Font = new Font("Segoe UI", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);

            ExceptionHandler.Log("Form initialized");
        }

        private void Menu_Shown(object sender, EventArgs e)
        {
            ExceptionHandler.Log("Form shown");
            // Check for startup arguments
            if (ApplyArgumentValues)
            {
                // Apply given setting
                ExceptionHandler.Log("Applying CLI arguments");
                LoadArgs();
            }
            else
            {
                // Load settings
                ExceptionHandler.Log("Loading settings");
                Application.DoEvents();
                LoadSettings();
            }
        }

        private void Menu_FormClosing(object sender, FormClosingEventArgs e)
        {
            ExceptionHandler.Log("Form closing");

            // Only save settings when form hasn't concluded it's function.
            if (!isConcluded)
            {
                SaveSettings();
            }
        }

        private void ActionComboBox_TextChanged(object sender, EventArgs e)
        {
            // disables graceful checkbox for all modes which can not be executed gracefully / which always execute gracefully
            string action = SelectedAction;
            if (action == "Shutdown" || action == "Restart" || action == "Logout") { gracefulCheckBox.Enabled = true; }
            else { gracefulCheckBox.Enabled = false; }
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            ExceptionHandler.Log("Showing settings form");
            Settings settings = new Settings();
            settings.ShowDialog();
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            ExceptionHandler.Log("Start requested");

            (bool allChecksPassed, string listOfErrorsFound, string listOfWarningsFound) = RunChecks();

            if (!allChecksPassed)
            {
                ExceptionHandler.Log("Start aborted: failing checks");
                MessageBox.Show("Có lỗi sau:\n\n" + listOfErrorsFound + "Vui lòng sửa lại rồi thử lần nữa.", "Có vấn đề rồi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!listOfWarningsFound.Equals(""))
            {
                if (MessageBox.Show(listOfWarningsFound, "Cảnh báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
                {
                    ExceptionHandler.Log("User cancelled due to warnings");
                    return;
                }
            }

            if (!String.IsNullOrEmpty(ArgCommand))
            {
                command = ArgCommand;
            }
            else if (SelectedAction.Equals("Custom Command"))
            {
                ExceptionHandler.Log("Custom command requested");
                using (var form = new InputBox())
                {
                    form.Title = "Lệnh tùy chỉnh";
                    form.Message = "Nhập lệnh bạn muốn chạy khi hết giờ. Nếu muốn mở một file, hãy nhập đường dẫn đầy đủ của file đó.\n\n" +
                        "Lưu ý: lệnh sẽ chạy với quyền của tài khoản hiện tại.";

                    ExceptionHandler.Log("Prompting for custom command");
                    var result = form.ShowDialog();

                    if (result != DialogResult.OK)
                    {
                        ExceptionHandler.Log("User cancelled custom command input; aborting");
                        return;
                    }

                    if (String.IsNullOrWhiteSpace(form.ReturnValue))
                    {
                        ExceptionHandler.Log("Invalid custom command input; aborting");
                        MessageBox.Show("Bạn chưa nhập lệnh. Hãy nhập một lệnh hợp lệ hoặc chọn hành động khác!", "Lệnh không hợp lệ!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    ExceptionHandler.Log("Accepted command: \"" + form.ReturnValue + "\".");
                    command = form.ReturnValue;
                }
            }

            if (!String.IsNullOrEmpty(ArgPassword))
            {
                password = ArgPassword;
            }
            else if (SettingsProvider.Settings.PasswordProtection)
            {
                ExceptionHandler.Log("Password protection enabled");
                using (var form = new InputBox())
                {
                    form.Title = "Đặt mật khẩu";
                    form.Message = "Đặt mật khẩu để khóa bộ hẹn giờ (người khác sẽ không thể hủy/đổi nếu không biết mật khẩu).\n\n" +
                        "Có thể tắt hộp này trong Cài đặt > Nâng cao > Bảo vệ bằng mật khẩu.";
                    form.PasswordMode = true;
                    ExceptionHandler.Log("Prompting for password");
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        ExceptionHandler.Log("Password set");
                        password = form.ReturnValue;
                    } else
                    {
                        ExceptionHandler.Log("User declines password prompt; aborting");
                        return;
                    }
                }
            }

            StartCountdown();
        }

        #endregion

        /// <summary>
        /// Checks user input before further processing
        /// </summary>
        /// <returns>Report of all failed checks</returns>
        private (bool allChecksPassed, string listOfErrorsFound, string ListOfWarningsFound) RunChecks()
        {
            ExceptionHandler.Log("Running checks...");

            string errMessages = ""; // error messages will append to this
            string warnMessages = ""; // warning messages will append to this

            // Check if chosen action is a valid option
            if (!actionComboBox.Items.Contains(actionComboBox.Text))
            {
                errMessages += "Hãy chọn một hành động có trong danh sách!\n\n";
            }

            // Check if all time values are zero when in countdown mode
            if (hoursNumericUpDown.Value == 0 && minutesNumericUpDown.Value == 0 && secondsNumericUpDown.Value == 0 && countdownModeRadioButton.Checked)
            {
                errMessages += "Thời gian đếm ngược không thể bằng 0! Hãy nhập số giờ/phút/giây.\n\n";
            }

            // Respective check for either countdown or timeOfDay mode
            try
            {
                TimeSpan ts = Numerics.CalculateCountdownTimeSpan(hoursNumericUpDown.Value, minutesNumericUpDown.Value, secondsNumericUpDown.Value, timeOfDayModeRadioButton.Checked);

                // Sanity check
                if (ts.TotalDays > 100)
                {
                    warnMessages += $"Thời gian bạn chọn tương đương {Math.Round(ts.TotalDays)} ngày ({Math.Round(ts.TotalDays / 365, 2)} năm)!\n" +
                        "Không nên đặt thời gian dài như vậy: máy tính, Windows hoặc ứng dụng này gần như chắc chắn sẽ gặp sự cố trước khi tới lúc đó." +
                        "\n\nBấm OK để vẫn tiếp tục, hoặc Cancel để quay lại sửa.";
                }
            }
            catch
            {
                errMessages += "Không tính được thời gian! Hãy kiểm tra số giờ/phút/giây có hợp lý không (ở chế độ \"Vào lúc\" giờ phải từ 0-23, phút và giây từ 0-59).\n\n";
            }

            // Check if we can get permissions forExitWindowsEx() (used for shutdown/reboot/logoff)
            try
            {
                string action = SelectedAction;
                if (action == "Shutdown" || action == "Restart" || action == "Logout")
                {
                    ExitWindows.GetPrivileges(); // throws on error
                }
            }
            catch (Win32Exception ex)
            {
                errMessages += "Không đủ quyền. Windows không cho phép ứng dụng tắt máy/khởi động lại/đăng xuất. Lỗi: " + ex.Message + "\n\n";
                errMessages += "Để tìm hiểu thêm, vào Cài đặt > tab \"Giới thiệu\" > bấm \"Tạo file log\".";
            }

            if (errMessages.Equals(""))
            {
                ExceptionHandler.Log("Ran all checks, no errors found.");
                return (true, errMessages, warnMessages);
            }
            else
            {
                ExceptionHandler.Log("Ran all checks, the following errors have been found:\n" + errMessages);
                return (false, errMessages, warnMessages);
            }
        }

        /// <summary>
        /// Load UI element data from args
        /// </summary>
        private void LoadArgs()
        {
            actionComboBox.Text = ActionNames.ToDisplay(ArgAction);
            gracefulCheckBox.Checked = ArgGraceful;
            preventSleepCheckBox.Checked = ArgPreventSleep;
            backgroundCheckBox.Checked = ArgBackground;
            hoursNumericUpDown.Value = ArgTimeH;
            minutesNumericUpDown.Value = ArgTimeM;
            secondsNumericUpDown.Value = ArgTimeS;
            countdownModeRadioButton.Checked = !ArgUseTimeOfDay;
            timeOfDayModeRadioButton.Checked = ArgUseTimeOfDay;

            if (ArgMode.Equals("Lock"))
            {
                ExceptionHandler.Log("Setting 'Lock' mode");
                startButton.Text = "Bắt đầu (với cài đặt được đề xuất)";
                settingsButton.Enabled = false;
                actionGroupBox.Enabled = false;
                timeGroupBox.Enabled = false;
            }
        }

        /// <summary>
        /// Load UI element data from settings
        /// </summary>
        private void LoadSettings()
        {
            actionComboBox.Text = ActionNames.ToDisplay(SettingsProvider.Settings.DefaultTimer.Action);
            gracefulCheckBox.Checked = SettingsProvider.Settings.DefaultTimer.Graceful;
            preventSleepCheckBox.Checked = SettingsProvider.Settings.DefaultTimer.PreventSleep;
            backgroundCheckBox.Checked = SettingsProvider.Settings.DefaultTimer.Background;
            countdownModeRadioButton.Checked = SettingsProvider.Settings.DefaultTimer.CountdownMode;
            timeOfDayModeRadioButton.Checked = !SettingsProvider.Settings.DefaultTimer.CountdownMode;
            hoursNumericUpDown.Value = SettingsProvider.Settings.DefaultTimer.Hours;
            minutesNumericUpDown.Value = SettingsProvider.Settings.DefaultTimer.Minutes;
            secondsNumericUpDown.Value = SettingsProvider.Settings.DefaultTimer.Seconds;

            // Check if the user has opted to remember the last UI screen position,
            // and if LastScreenPosition is available (not null), apply its X and Y coordinates to position the form.
            if (SettingsProvider.Settings.RememberLastScreenPositionUI && SettingsProvider.Settings.LastScreenPositionUI != null)
            {
                this.Location = new Point(SettingsProvider.Settings.LastScreenPositionUI.X, SettingsProvider.Settings.LastScreenPositionUI.Y);
            }
        }

        /// <summary>
        /// Saves current timer settings as default settings if activated in settings
        /// and the last UI position
        /// </summary>
        private void SaveSettings()
        {
            if (SettingsProvider.SettingsLoaded)
            {
                ExceptionHandler.Log("Saving settings...");

                if (SettingsProvider.Settings.RememberLastState)
                {
                    SettingsProvider.Settings.DefaultTimer.Action = SelectedAction;
                    SettingsProvider.Settings.DefaultTimer.Graceful = gracefulCheckBox.Checked;
                    SettingsProvider.Settings.DefaultTimer.PreventSleep = preventSleepCheckBox.Checked;
                    SettingsProvider.Settings.DefaultTimer.Background = backgroundCheckBox.Checked;
                    SettingsProvider.Settings.DefaultTimer.CountdownMode = countdownModeRadioButton.Checked;
                    SettingsProvider.Settings.DefaultTimer.Hours = Convert.ToInt32(hoursNumericUpDown.Value);
                    SettingsProvider.Settings.DefaultTimer.Minutes = Convert.ToInt32(minutesNumericUpDown.Value);
                    SettingsProvider.Settings.DefaultTimer.Seconds = Convert.ToInt32(secondsNumericUpDown.Value);
                }

                if (SettingsProvider.Settings.RememberLastScreenPositionUI)
                {
                    SettingsProvider.Settings.LastScreenPositionUI = new LastScreenPosition
                    {
                        X = this.Location.X,
                        Y = this.Location.Y
                    };
                }

                SettingsProvider.Save();
                ExceptionHandler.Log("Settings saved");
            }
            else
            {
                ExceptionHandler.Log("Ignoring SaveSettings() call as no settings are loaded");
            }
        }

        /// <summary>
        /// Starts the countdown with values from UI
        /// </summary>
        private void StartCountdown()
        {
            ExceptionHandler.Log("Preparing countdown");
            startButton.Enabled = false;
            actionGroupBox.Enabled = false;
            timeGroupBox.Enabled = false;
            isConcluded = true; // mark form as concluded to prevent further logic on form closing events
            SaveSettings();

            ExceptionHandler.Log("Countdown initiated");
            this.Hide();

            ExceptionHandler.Log("Starting countdown...");

            // Calculate TimeSpan
            ExceptionHandler.Log("Calculating timespan");
            TimeSpan timeSpan = Numerics.CalculateCountdownTimeSpan(hoursNumericUpDown.Value, minutesNumericUpDown.Value, secondsNumericUpDown.Value, timeOfDayModeRadioButton.Checked);

            Timer.CountdownTimeSpan = timeSpan;
            Timer.Action = SelectedAction;
            Timer.Graceful = gracefulCheckBox.Checked;
            Timer.PreventSystemSleep = preventSleepCheckBox.Checked;
            Timer.Command = command;

            // Show countdown window
            ExceptionHandler.Log("Starting timer");
            Timer.Start(password, !backgroundCheckBox.Checked);
        }
    }
}
