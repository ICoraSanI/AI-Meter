using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
using System.Runtime.InteropServices;
[assembly:AssemblyVersion("1.0.2.0")]
[assembly:AssemblyTitle("AI Meter Setup")]
class Setup {
    const string Version = "1.0.2";
    static readonly string[] Required = {
        "AI-Meter.exe", "Bridge.exe", "AI-Meter.ico", "index.html",
        "Microsoft.Web.WebView2.Core.dll", "Microsoft.Web.WebView2.WinForms.dll", "WebView2Loader.dll",
        "README.md", "START HERE.txt", "THIRD-PARTY-NOTICES.txt", "extension/manifest.json",
        "extension/limits.js","extension/worker.js","extension/icon16.png","extension/icon32.png",
        "extension/icon48.png","extension/icon128.png"
    };
    [STAThread] static int Main(string[] args) {
        Application.EnableVisualStyles();
        bool verify = args.Length == 1 && args[0] == "--verify";
        string stage = Path.Combine(Path.GetTempPath(), "AIMeterSetup-" + Guid.NewGuid().ToString("N"));
        try {
            if (!verify && !Environment.Is64BitOperatingSystem)
                throw new InvalidOperationException("This release requires 64-bit Windows.");
            string target = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "AI Meter", Version);
            if (!verify) {
                if (Process.GetProcessesByName("AI-Meter").Length > 0 || Process.GetProcessesByName("Bridge").Length > 0)
                    throw new InvalidOperationException("Exit AI Meter and close any linked provider sessions before installing.");
                string message = "Install AI Meter " + Version + " for your Windows user?\n\nLocation: " + target
                    + "\n\nA Start menu shortcut will be created. No administrator access is required. "
                    + "If moving from an older copy, disconnect Gemini and disable Start with Windows there first. "
                    + "You may need Microsoft Edge WebView2 Runtime if it is not installed."
                    + (Directory.Exists(target) ? "\n\nExisting application files in this folder will be replaced." : "");
                if (MessageBox.Show(message, "AI Meter Setup", MessageBoxButtons.OKCancel, MessageBoxIcon.Information) != DialogResult.OK) return 0;
            }
            Directory.CreateDirectory(stage);
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip"))
            using (ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Read)) {
                if (archive.Entries.Count != Required.Length) throw new InvalidDataException("Unexpected package contents.");
                foreach (string name in Required) {
                    ZipArchiveEntry entry = archive.GetEntry(name);
                    if (entry == null || entry.Length == 0) throw new InvalidDataException("Missing package file: " + name);
                    string file = Path.Combine(stage, name.Replace('/', Path.DirectorySeparatorChar));
                    Directory.CreateDirectory(Path.GetDirectoryName(file));
                    using (Stream input = entry.Open())
                    using (FileStream output = File.Create(file)) input.CopyTo(output);
                }
            }
            if (verify) return 0;
            Directory.CreateDirectory(target);
            foreach (string name in Required) {
                string relative = name.Replace('/', Path.DirectorySeparatorChar);
                string dest = Path.Combine(target, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                File.Copy(Path.Combine(stage, relative), dest, true);
            }
            string exe = Path.Combine(target,"AI-Meter.exe");
            string shortcutPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs),"AI Meter.lnk");
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            object shell = Activator.CreateInstance(shellType);
            object shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[]{shortcutPath});
            Type sk = shortcut.GetType();
            sk.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[]{exe});
            sk.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[]{target});
            sk.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[]{exe+",0"});
            sk.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
            Marshal.FinalReleaseComObject(shortcut);
            Marshal.FinalReleaseComObject(shell);
            MessageBox.Show("AI Meter is installed. Open AI Meter from the Start menu.\n\nSee START HERE.txt and README.md in the installed folder for provider setup.", "AI Meter Setup", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return 0;
        } catch (Exception ex) {
            if (!verify) MessageBox.Show(ex.Message, "AI Meter Setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return 1;
        } finally {
            // Only a unique temporary extraction directory created by this process is removed.
            try {
                string full = Path.GetFullPath(stage);
                string prefix = Path.GetFullPath(Path.GetTempPath()).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar + "AIMeterSetup-";
                if (full.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && Directory.Exists(full)) Directory.Delete(full, true);
            } catch {}
        }
    }
}
