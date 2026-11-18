using DivaModManager.Common.Helpers;
using DivaModManager.Features.Debug;
using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Tomlyn;
using Tomlyn.Model;

namespace DivaModManager.Misk
{
    public partial class CreateModWindow : Window
    {
        public TomlTable config;
        public CreateModWindow()
        {
            InitializeComponent();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string MeInfo = Logger.GetMeInfo(new StackFrame());
            string ParamInfo = $"id:{Thread.CurrentThread.ManagedThreadId}";
            var path = string.Join(string.Empty, NameBox.Text.Split(Path.GetInvalidFileNameChars()));
            if (Directory.Exists(Path.Combine(Global.ConfigJson.Configs[Global.ConfigJson.CurrentGame].ModsFolder, path)))
            {
                Logger.WriteLine($"{path} already exists in your mod folder, please choose another name", LoggerType.Warning);
                return;
            }
            config = new()
            {
                { "enabled", true },
                { "include", new string[1] { "." } }
            };
            if (!string.IsNullOrWhiteSpace(NameBox.Text))
                config.Add("name", NameBox.Text);
            if (!string.IsNullOrWhiteSpace(AuthorBox.Text))
                config.Add("author", AuthorBox.Text);
            if (!string.IsNullOrWhiteSpace(VersionBox.Text))
                config.Add("version", VersionBox.Text);
            if (!string.IsNullOrWhiteSpace(DateBox.Text))
                config.Add("date", DateBox.Text);
            if (!string.IsNullOrWhiteSpace(DescriptionBox.Text))
                config.Add("description", DescriptionBox.Text);
            var modDir = Path.Combine(Global.ConfigJson.Configs[Global.ConfigJson.CurrentGame].ModsFolder, path);
            Directory.CreateDirectory(modDir);
            var configFile = Toml.FromModel(config);
            File.WriteAllText(Path.Combine(modDir, "config.toml"), configFile);
            if (!string.IsNullOrEmpty(PreviewBox.Text) && File.Exists(PreviewBox.Text))
                File.Copy(PreviewBox.Text, Path.Combine(modDir, $"Preview{Path.GetExtension(PreviewBox.Text)}"), true);
            Logger.WriteLine($"Created {NameBox.Text}!", LoggerType.Info);
            ProcessHelper.TryStartProcess(modDir);
            Logger.WriteLine($@"Opened {modDir}.", LoggerType.Info);
            Close();
        }

        private void NameBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NameBox.Text))
                SaveButton.IsEnabled = true;
            else
                SaveButton.IsEnabled = false;
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new()
            {
                Filter = $"Image Files (*.*)|*.*",
                Title = $"Select Preview",
                Multiselect = false,
                InitialDirectory = Global.assemblyLocation
            };
            dialog.ShowDialog();
            if (!string.IsNullOrEmpty(dialog.FileName) && File.Exists(dialog.FileName))
                PreviewBox.Text = dialog.FileName;
            // Bring Create Package window back to foreground after closing dialog
            Activate();
        }
        private void CreateModWindow_SourceInitialized(object? sender, EventArgs e)
        {
            var hwnd = new WindowInteropHelper(this).Handle;

            SolidColorBrush brush = new SolidColorBrush(Color.FromRgb(20, 20, 20));
            WindowHelper.SetTitleBarColorFromBrush(hwnd, brush);
        }
    }
}
