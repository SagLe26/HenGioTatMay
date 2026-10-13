using ShutdownTimer.Helpers;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ShutdownTimer
{
    /// <summary>
    /// Always-on-top warning that is shown shortly before the power action gets executed
    /// (by default 5 minutes before). It shows the live remaining time and lets the user
    /// acknowledge, postpone or cancel the timer.
    /// </summary>
    public class WarningForm : Form
    {
        public event EventHandler PostponeRequested;
        public event EventHandler CancelRequested;

        private readonly Label timeLabel;
        private readonly Button postponeButton;
        private readonly Button cancelButton;
        private readonly Button okButton;

        public WarningForm(string action, int postponeMinutes, bool allowChanges)
        {
            SuspendLayout();

            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text = "Hẹn giờ tắt máy - Cảnh báo";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            ShowInTaskbar = true;
            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(192, 57, 43);
            ForeColor = Color.White;
            ClientSize = new Size(420, 250);

            var iconBox = new PictureBox
            {
                Image = SystemIcons.Warning.ToBitmap(),
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(20, 20),
                Size = new Size(40, 40),
                BackColor = Color.Transparent
            };

            var headerLabel = new Label
            {
                Text = "Sắp hết giờ!",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(70, 20),
                BackColor = Color.Transparent
            };

            var messageLabel = new Label
            {
                Text = "Máy tính sẽ " + ActionNames.ToSentence(action) + " sau:",
                AutoSize = false,
                Location = new Point(20, 72),
                Size = new Size(380, 22),
                BackColor = Color.Transparent
            };

            timeLabel = new Label
            {
                Text = "--:--",
                Font = new Font("Verdana", 26f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 94),
                Size = new Size(380, 52),
                BackColor = Color.Transparent
            };

            var hintLabel = new Label
            {
                Text = "Hãy lưu lại công việc đang làm dở.",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(20, 148),
                Size = new Size(380, 22),
                BackColor = Color.Transparent
            };

            okButton = CreateButton("Đã hiểu", new Point(20, 190), new Size(110, 40));
            okButton.Click += (s, e) => Close();

            postponeButton = CreateButton("Hoãn thêm " + postponeMinutes + " phút", new Point(140, 190), new Size(140, 40));
            postponeButton.Click += (s, e) => PostponeRequested?.Invoke(this, EventArgs.Empty);

            cancelButton = CreateButton("Hủy hẹn giờ", new Point(290, 190), new Size(110, 40));
            cancelButton.Click += (s, e) => CancelRequested?.Invoke(this, EventArgs.Empty);

            // Postponing or cancelling is not possible for countdowns launched in forced (read-only) mode
            postponeButton.Visible = allowChanges;
            cancelButton.Visible = allowChanges;
            if (!allowChanges) { okButton.Location = new Point(155, 190); }

            Controls.AddRange(new Control[] { iconBox, headerLabel, messageLabel, timeLabel, hintLabel, okButton, postponeButton, cancelButton });
            AcceptButton = okButton;
            CancelButton = okButton;

            ResumeLayout(false);
        }

        /// <summary>
        /// Do not steal keyboard focus from whatever the user is typing in; the window still shows on top of everything.
        /// </summary>
        protected override bool ShowWithoutActivation => true;

        public void UpdateRemaining(TimeSpan ts)
        {
            if (ts < TimeSpan.Zero) { ts = TimeSpan.Zero; }
            if (ts.Milliseconds > 0) { ts = ts.Add(TimeSpan.FromSeconds(1)); } // same rounding as the countdown window
            string text = ts.TotalHours >= 1 ? Numerics.ConvertTimeSpanToString(ts) : ts.ToString(@"mm\:ss");
            if (timeLabel.Text != text) { timeLabel.Text = text; }
        }

        private static Button CreateButton(string text, Point location, Size size)
        {
            return new Button
            {
                Text = text,
                Location = location,
                Size = size,
                BackColor = Color.White,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false
            };
        }
    }
}
