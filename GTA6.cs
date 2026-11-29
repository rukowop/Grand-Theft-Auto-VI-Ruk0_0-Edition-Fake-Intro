using System;
using System.IO;
using System.Management;
using System.Windows.Forms;

namespace GTA6
{
    internal sealed class PlayerHost : AxHost
    {
        public PlayerHost() : base("6BF52A52-394A-11D3-B153-00C04F79FAA6") { }
        public dynamic Player { get { return GetOcx(); } }
    }

    internal sealed class MainForm : Form
    {
        private readonly PlayerHost player;
        private readonly Timer playbackWatcher;
        private bool errorShown;
        public MainForm()
        {
            Text = "GTA 6";
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = System.Drawing.Color.Black;

            player = new PlayerHost { Dock = DockStyle.Fill };
            Controls.Add(player);
            playbackWatcher = new Timer { Interval = 250 };
            playbackWatcher.Tick += CheckPlayback;
            Shown += StartVideo;
        }

        private void StartVideo(object sender, EventArgs e)
        {
            var videoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "1128(1).mp4");
            if (!File.Exists(videoPath))
            {
                MessageBox.Show("Не знайдено відео 1128(1).mp4. Розмістіть його поруч із GTA 6.exe.", "GTA 6", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                player.Player.uiMode = "none";
                player.Player.enableContextMenu = false;
                player.Player.stretchToFit = true;
                player.Player.settings.autoStart = true;
                player.Player.settings.setMode("loop", false);
                player.Player.URL = videoPath;
                player.Player.controls.play();
                playbackWatcher.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося відтворити відео. Переконайтеся, що у Windows доступний Windows Media Player.\n\n" + ex.Message, "GTA 6", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CheckPlayback(object sender, EventArgs e)
        {
            if (errorShown) return;
            try
            {
                dynamic mediaPlayer = player.Player;
                // Windows Media Player state 8 means playback has actually ended.
                if (Convert.ToInt32(mediaPlayer.playState) != 8) return;

                errorShown = true;
                playbackWatcher.Stop();
                var cpu = GetHardwareName("Win32_Processor", "Name");
                var gpu = GetHardwareName("Win32_VideoController", "Name");
                var message = "Какой даун пробует запустить GTA 6 на (" + cpu + " и " + gpu + ")?\r\nps Ruk0_0";
                MessageBox.Show(message, "DAYN404\\", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
            catch
            {
                // Ignore temporary COM errors while the video is loading, but keep polling.
            }
        }

        private static string GetHardwareName(string className, string propertyName)
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT " + propertyName + " FROM " + className))
                using (var results = searcher.Get())
                {
                    foreach (ManagementObject item in results)
                    {
                        using (item)
                        {
                            var value = item[propertyName];
                            if (value != null && !String.IsNullOrWhiteSpace(value.ToString())) return value.ToString().Trim();
                        }
                    }
                }
            }
            catch { }
            return "невідоме обладнання";
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
