using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using IGExtensionCS;

namespace MazillaFirafox
{
    public class IGExtHandle : IExtension, ITab, ICommands, IExtensionContent, ISettingsProvider, IWindow
    {
        IHostContext Host;
        IGExtension ext;
        Assembly asm = Assembly.GetExecutingAssembly();

        public string Id => "18303b0f-2a7b-4237-844d-2d0c2c4191ec";//created with c# interactive. must be unique
        public string Name => ((AssemblyTitleAttribute)Attribute.GetCustomAttribute(asm, typeof(AssemblyTitleAttribute))).Title ?? "IGExtV2 extension";
        public string Version => asm.GetName().Version.ToString() ?? "";
        public string Author => ((AssemblyCompanyAttribute)Attribute.GetCustomAttribute(asm, typeof(AssemblyCompanyAttribute))).Company ?? "";
        public string Description => ((AssemblyDescriptionAttribute)Attribute.GetCustomAttribute(asm, typeof(AssemblyDescriptionAttribute))).Description ?? "";
        public string MinVersion => "1.2.6";

        public bool SupportsHistory => true;
        public bool ProcessesSettings => true;
        public bool HasShellCommands => true;
        public bool LoadsExtensions => false;
        public bool SupportsFullScreen => false;
        public bool SupportsResize => true;

        public void Initialize(IHostContext host) { ext = new IGExtension(this); Host = host; host.Log(Name + " version " + Version + " initialized" + Environment.NewLine + Environment.NewLine + Id); }
        public void OnLoaded() { }
        public void OnUnloaded() { }

        // ITab
        public string Title => "Maz Fira tab";
        public string Favicon => "";
        public event Action<string> TitleChanged;
        public event Action<string> FaviconChanged;
        public event Action<int, int> Resize;
        public event Action<bool> Maximize;
        public event Action<bool> Minimize;
        public event Action<int, int> Restore;
        public event Action<bool> Closing;

        public void ChangedTitle(string title) { TitleChanged?.Invoke(title); }
        public void ChangedFavicon(string favicon) { FaviconChanged?.Invoke(favicon); }
        public void OnTabOpened() { ext.CreateTab(); }
        public void OnTabLoaded() { }
        public void OnTabUnloaded() { }
        public void OnTabClosing() { }
        public void OnResize(int width, int height) { ext.Resize(width, height); }
        public void OnMinimize() { }
        public void OnRestore() { }

        // ICommands
        public IEnumerable<ExtensionCommand> GetCommands() { return null; }

        //IExtensionContent
        public IntPtr CreateContentHandle() { return ext.displayElem; }

        //isettingsprovider
        public string Get(string setting, string defaultvalue) { return defaultvalue; }
        public void Set(string setting, string value) { }
        public void Save() { }

        //iwindow
        public void OnWindowOpened() { ext.CreateWindow(); }
        public void OnWindowClosing() { }

        //extras
        public void Log(string message) { Host.Log(message + Environment.NewLine + Environment.NewLine + Id); }
        public void AddToHistory(string entry) { Host.AddToHistory(new HistoryEntry { Time = new DateTime().ToString(), Url = entry }); }

        // Extra metadata
        public string Icon => "icons/notes.png";
    }
    public class IGExtension
    {
        IGExtHandle handler;
        public IntPtr displayElem;
        [DllImport("user32.dll")]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
        const uint SWP_NOZORDER = 0x0004;
        const uint SWP_NOACTIVATE = 0x0010;
        public IGExtension(IGExtHandle handle)
        {
            handler = handle;
        }

        public void CreateTab()
        {
            FFBrowserTab ftab = new FFBrowserTab(handler);
            string home = handler.Get("home", "http://google.com");
            ftab.SetHome(home);
            displayElem = ftab.Handle;
        }

        public void CreateWindow()
        {
            FFbrowser form1 = new FFbrowser(handler);
            string home = handler.Get("home", "http://google.com");
            form1.SetHome(home);
            form1.Show();
        }

        public void Resize(int width, int height)
        {
            SetWindowPos(
                displayElem,
                IntPtr.Zero,
                0, 0,
                width, height,
                SWP_NOZORDER | SWP_NOACTIVATE
            );
        }

        //private static extern IntPtr LoadLibraryEx(string lpFileName, IntPtr hFile, uint dwFlags);

        private static uint LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR = 0x00000100;

        private static void LoadWin32Library(string libPath)
        {
            //IntPtr moduleHandle = LoadLibraryEx(libPath, IntPtr.Zero, LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR);
            //Console.WriteLine(moduleHandle);
        }
    }
}
