using System;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace DragonLauncher
{
    internal sealed class LoopOpacityDialog : Form
    {
        private readonly Label valueLabel;
        private readonly TrackBar slider;

        internal LoopOpacityDialog(string root)
        {
            double defaultOpacity = ReadDefault(root);
            Text = "循环画面透明度";
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(414, 152);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            valueLabel = new Label { Location = new Point(16, 15), Size = new Size(380, 24) };
            slider = new TrackBar {
                Location = new Point(16, 41), Width = 380,
                Minimum = 0, Maximum = 100, TickFrequency = 10, LargeChange = 10,
                AccessibleName = "循环画面不透明度",
                Value = (int)Math.Round(100 * StoreLoopSettings.Read(defaultOpacity, defaultOpacity))
            };
            var hint = new Label {
                Text = "0% 隐藏循环画面，滑块拖动时即时生效。",
                Location = new Point(16, 86), Size = new Size(380, 20)
            };
            var close = new Button { Text = "关闭", DialogResult = DialogResult.OK, Location = new Point(321, 114) };
            Controls.AddRange(new Control[] { valueLabel, slider, hint, close });
            AcceptButton = close;
            CancelButton = close;
            UpdateLabel();
            slider.ValueChanged += delegate {
                UpdateLabel();
                try { StoreLoopSettings.Save(slider.Value); hint.Text = "0% 隐藏循环画面，滑块拖动时即时生效。"; }
                catch (IOException) { hint.Text = "暂时无法保存，请再试一次。"; }
                catch (UnauthorizedAccessException) { hint.Text = "没有权限保存透明度。"; }
            };
        }

        private void UpdateLabel()
        {
            valueLabel.Text = "不透明度 " + slider.Value + "%";
        }

        private static double ReadDefault(string root)
        {
            try
            {
                var data = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(
                    File.ReadAllText(Path.Combine(root, "launcher.json")));
                return Math.Max(0, Math.Min(1, Convert.ToDouble(data["LoopOpacity"])));
            }
            catch { return .2; }
        }
    }
}
