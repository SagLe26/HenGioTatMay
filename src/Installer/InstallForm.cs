using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Installer
{
    /// <summary>
    /// Single page install wizard.
    /// </summary>
    public class InstallForm : Form
    {
        private readonly string installDir;
        private readonly CheckBox desktopCheckBox;
        private readonly CheckBox launchCheckBox;
        private readonly Button installButton;
        private readonly Button cancelButton;
        private readonly Label statusLabel;

        public InstallForm()
        {
            string existing = Setup.GetExistingInstallDir();
            installDir = existing ?? Setup.DefaultInstallDir;
            bool isUpdate = existing != null;

            Font = new Font("Segoe UI", 9f);
            Text = "Cài đặt - " + Setup.AppName;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(460, 300);
            BackColor = Color.White;
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

            var titleLabel = new Label
            {
                Text = Setup.AppName,
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 16)
            };

            var bar = new Panel { BackColor = Color.Black, Location = new Point(26, 56), Size = new Size(408, 4) };

            var introLabel = new Label
            {
                Text = isUpdate
                    ? "Ứng dụng đã được cài trên máy. Bấm \"Cập nhật\" để cài đè phiên bản này (cài đặt của bạn được giữ nguyên)."
                    : "Hẹn giờ tắt máy, khởi động lại, ngủ... và nhận cảnh báo 5 phút trước khi hết giờ.",
                Location = new Point(22, 72),
                Size = new Size(416, 40)
            };

            var pathCaption = new Label { Text = "Thư mục cài đặt:", AutoSize = true, Location = new Point(22, 118) };
            var pathBox = new TextBox { Text = installDir, ReadOnly = true, Location = new Point(25, 140), Size = new Size(410, 24) };

            desktopCheckBox = new CheckBox { Text = "Tạo lối tắt ngoài màn hình Desktop", Checked = true, AutoSize = true, Location = new Point(25, 176) };
            launchCheckBox = new CheckBox { Text = "Mở ứng dụng sau khi cài xong", Checked = true, AutoSize = true, Location = new Point(25, 202) };

            statusLabel = new Label { Text = "by SangLe", ForeColor = Color.Gray, AutoSize = true, Location = new Point(22, 258) };

            installButton = new Button { Text = isUpdate ? "Cập nhật" : "Cài đặt", Location = new Point(250, 250), Size = new Size(95, 32) };
            installButton.Click += InstallButton_Click;

            cancelButton = new Button { Text = "Hủy", Location = new Point(350, 250), Size = new Size(85, 32), DialogResult = DialogResult.Cancel };

            Controls.AddRange(new Control[] { titleLabel, bar, introLabel, pathCaption, pathBox, desktopCheckBox, launchCheckBox, statusLabel, installButton, cancelButton });
            AcceptButton = installButton;
            CancelButton = cancelButton;
        }

        private void InstallButton_Click(object sender, EventArgs e)
        {
            if (!Program.CloseRunningApp()) { return; }

            installButton.Enabled = false;
            cancelButton.Enabled = false;
            statusLabel.Text = "Đang cài đặt...";
            Cursor = Cursors.WaitCursor;
            Application.DoEvents();

            try
            {
                Setup.Install(installDir, desktopCheckBox.Checked);
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show("Cài đặt không thành công:\n\n" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                installButton.Enabled = true;
                cancelButton.Enabled = true;
                statusLabel.Text = "by SangLe";
                return;
            }

            Cursor = Cursors.Default;
            MessageBox.Show("Đã cài đặt xong!\n\n" +
                (desktopCheckBox.Checked ? "Mở ứng dụng bằng biểu tượng \"" + Setup.AppName + "\" ngoài màn hình Desktop hoặc trong Start Menu.\n\n" : "Mở ứng dụng từ Start Menu.\n\n") +
                "Muốn gỡ: Settings > Apps > \"" + Setup.AppName + "\" > Uninstall.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (launchCheckBox.Checked)
            {
                Program.LaunchAppUnelevated(Path.Combine(installDir, Setup.AppExe));
            }

            Close();
        }
    }
}
