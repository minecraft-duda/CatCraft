using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;

namespace CatCraft
{
    public class DebugConsole : Form
    {
        private TextBox _textBox;
        private TextBox _inputBox;
        private static DebugConsole _instance;
        private static bool _isVisible = false;

        // 命令注册表：命令名(小写) -> (说明, 处理器)
        private static readonly Dictionary<string, (string Desc, Action<string[]> Handler)> _commands
            = new Dictionary<string, (string, Action<string[]>)>();

        /// <summary>注册调试命令（同名覆盖）。参数 args 为按空格拆分后的参数数组，args[0] 是命令名本身。</summary>
        public static void RegisterCommand(string name, string desc, Action<string[]> handler)
        {
            _commands[name.ToLowerInvariant()] = (desc, handler);
        }

        private DebugConsole()
        {
            this.Text = "CatCraft 调试控制台";
            this.Size = new Size(680, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.SizableToolWindow;

            _textBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                BackColor = Color.Black,
                ForeColor = Color.Lime,
                Font = new Font("Consolas", 9),
                WordWrap = false
            };

            _inputBox = new TextBox
            {
                Dock = DockStyle.Bottom,
                BackColor = Color.Black,
                ForeColor = Color.White,
                Font = new Font("Consolas", 9)
            };
            _inputBox.KeyDown += InputBox_KeyDown;

            this.Controls.Add(_textBox);
            this.Controls.Add(_inputBox);
            this.FormClosing += (s, e) => { this.Hide(); e.Cancel = true; _isVisible = false; };
        }

        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            string input = _inputBox.Text.Trim();
            if (string.IsNullOrEmpty(input)) return;
            _inputBox.Clear();

            Log($"> {input}");
            ExecuteCommand(input);
        }

        private static void ExecuteCommand(string input)
        {
            string[] args = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (args.Length == 0) return;

            string name = args[0].ToLowerInvariant();

            // 内置清屏命令（兼容 Console.clear / console.clear）
            if (name == "console.clear")
            {
                Clear();
                return;
            }

            if (name == "help")
            {
                Log("可用命令：");
                Log("  help                 显示本帮助");
                Log("  Console.clear        清屏");
                foreach (var kv in _commands)
                    Log($"  {kv.Key,-22} {kv.Value.Desc}");
                return;
            }

            if (_commands.TryGetValue(name, out var cmd))
            {
                try
                {
                    cmd.Handler(args);
                }
                catch (Exception ex)
                {
                    Log($"[命令执行出错] {ex.Message}");
                }
            }
            else
            {
                Log($"未知命令: {args[0]}，输入 help 查看可用命令");
            }
        }

        public static void ShowConsole()
        {
            if (!Config.IS_DEV) return;

            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new DebugConsole();
            }
            _instance.Show();
            _instance.BringToFront();
            _instance._inputBox.Focus();
            _isVisible = true;
        }

        public static void HideConsole()
        {
            if (_instance != null && !_instance.IsDisposed)
            {
                _instance.Hide();
                _isVisible = false;
            }
        }

        public static void ToggleConsole()
        {
            if (_isVisible)
                HideConsole();
            else
                ShowConsole();
        }

        public static void Log(string message)
        {
            if (_instance != null && !_instance.IsDisposed && _isVisible)
            {
                if (_instance._textBox.InvokeRequired)
                {
                    _instance._textBox.Invoke(new Action(() => Log(message)));
                    return;
                }
                _instance._textBox.AppendText($"[{DateTime.Now.ToString("HH:mm:ss")}] {message}\r\n");
                _instance._textBox.ScrollToCaret();
            }
        }

        public static void Clear()
        {
            if (_instance != null && !_instance.IsDisposed && _isVisible)
            {
                if (_instance._textBox.InvokeRequired)
                {
                    _instance._textBox.Invoke(new Action(() => Clear()));
                    return;
                }
                _instance._textBox.Clear();
            }
        }
    }
}
