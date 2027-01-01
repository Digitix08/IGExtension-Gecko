using Gecko;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MazillaFirafox
{
    public partial class FFbrowser : Form
    {
        string home = "google.com";
        string defaultsearch = "http://www.google.com/search?q=";
        string TempPath;
        private readonly string nl = Environment.NewLine;
        FFHistory hist;
        FFConsole cons;
        IGExtHandle Handler;
        bool isLegacy = false;
        internal void SetHome(string mode)
        {
            home = mode;
        }

        public FFbrowser(IGExtHandle handle)
        {
            if (handle != null) Handler = handle;
            else isLegacy = true;
            TempPath = Path.GetTempPath() + "MazillaFirafox";
            string ExtLoc = Path.GetDirectoryName(GetType().Assembly.Location);
            string FFPath = null;
            string mode = MazConfig.mode;
            if (mode == "x64")
                FFPath = Path.Combine(ExtLoc, "Firefox64");
            else if (mode == "x86")
                FFPath = Path.Combine(ExtLoc, "Firefox32");
            else if (mode == "any")
            {
                if (Environment.Is64BitProcess)
                    FFPath = Path.Combine(ExtLoc, "Firefox64");
                else
                    FFPath = Path.Combine(ExtLoc, "Firefox32");
            }

            if (FFPath == null || !Directory.Exists(FFPath))
            {
                if (!isLegacy) Handler.Log($"ERROR: No compatible Firefox runtime found!{nl}Attempted path:{nl}{FFPath}");
                else MessageBox.Show($"No compatible Firefox runtime found!{nl}Attempted path:{nl}{FFPath}", "MazillaFirafox Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (!isLegacy) TempPath = Handler.TempPath;
            Xpcom.Initialize(FFPath);
            InitializeComponent();
            cons = new FFConsole();
            if (isLegacy)
            {
                hist = new FFHistory();
                hist.AttachToForm(this);
                HistElem.Enabled = true;
                HistElem.ToolTipText = "";
                HistElem.Click += HistElem_Click;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!isLegacy) webNavigate("igbrowser://home", true);
            else webNavigate(home);
            aboutToolStripMenuItem.Text += getName() + "...";
        }

        //history
        private void HistElem_Click(object sender, EventArgs e) => hist.Show();

        private void geckoWebBrowser1_HistoryNewEntry(object sender, GeckoHistoryEventArgs e)
        {
            if (!isLegacy) Handler.AddToHistory(e.Url.ToString());
            else hist.add(e.Url.ToString());
            cons.LogNaviChange(e.Url.ToString());
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(isLegacy)hist.Dispose();
        }

        private void ClrHistory()
        {
            ClearHistory();
            if (!isLegacy) Handler.DoEraseHist();
            else hist.ClearHistory();
        }

        public void ClearHistory() => geckoWebBrowser1.History.Clear();
        public void GoToUrL(string URL) => webNavigate(URL);

        private void ExitToolStripMenuItem_Click(object sender, EventArgs e) => Application.Exit();
        private void CloseToolStripMenuItem_Click(object sender, EventArgs e) => Close();

        private void UriChanged(string text)
        {
            if (text.Length > 0)
            {
                CurrentUrl.Text = text;
                if (!GoToUrl.Focused)
                {
                    GoToUrl.Text = text;
                }
            }
        }

        private string getName()
        {
            object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
            if (attributes.Length > 0)
            {
                AssemblyTitleAttribute titleAttribute = (AssemblyTitleAttribute)attributes[0];
                if (titleAttribute.Title != "")
                {
                    return titleAttribute.Title;
                }
            }
            return System.IO.Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().CodeBase);
        }

        private void geckoWebBrowser1_ProgressChanged(object sender, GeckoProgressEventArgs e)
        {
            if (e.CurrentProgress > 0 && e.MaximumProgress > 0 && e.CurrentProgress < e.MaximumProgress)
            {
                long progress = 100 / (e.MaximumProgress / e.CurrentProgress);
                if (progress >= 1) toolStripProgressBar1.Style = ProgressBarStyle.Blocks;
                toolStripProgressBar1.Value = System.Convert.ToInt32(progress);
                UriChanged(Convert.ToString(geckoWebBrowser1.Url));
                status.Text = "Downloading...";
            }
        }

        private void geckoWebBrowser1_DocumentCompleted(object sender, Gecko.Events.GeckoDocumentCompletedEventArgs e)
        {
            if (toolStripProgressBar1.Style != ProgressBarStyle.Blocks)
            {
                toolStripProgressBar1.Style = ProgressBarStyle.Blocks;
                toolStripProgressBar1.Value = 100;
            }
            int oldstep = toolStripProgressBar1.Step;
            int step = oldstep;
            step = toolStripProgressBar1.Maximum - toolStripProgressBar1.Value;
            toolStripProgressBar1.Step = step;
            toolStripProgressBar1.PerformStep();
            toolStripProgressBar1.Step = oldstep;
            Reload.Image = Properties.Resources.arrow_reload;
            Reload.Click += Reload_Click;
            status.Text = "Done";
        }

        private void Back_Click(object sender, EventArgs e) => geckoWebBrowser1.GoBack();

        private void Home_Click(object sender, EventArgs e)
        {
            if (!isLegacy) webNavigate("igbrowser://home", true);
            else webNavigate(home);
        }

        private void Reload_Click(object sender, EventArgs e) => geckoWebBrowser1.Reload();
        private void Forward_Click(object sender, EventArgs e) => geckoWebBrowser1.GoForward();
        private void GoTo_Click(object sender, EventArgs e) => webNavigate(GoToUrl.Text);

        private void Search_Click(object sender, EventArgs e)
        {
            if (!isLegacy) webNavigate("igbrowser://defaultsearch?q=" + GoToUrl.Text);
            else webNavigate(defaultsearch + GoToUrl.Text);
        }

        private async void CurrentUrl_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(CurrentUrl.Text);
            CurrentUrl.Text = "Copied to clipboard";
            await Task.Delay(500);
            CurrentUrl.Text = System.Convert.ToString(geckoWebBrowser1.Url);
        }

        private void geckoWebBrowser1_Navigated(object sender, Gecko.GeckoNavigatedEventArgs e)
        {
            string title = String.Concat(geckoWebBrowser1.Url.ToString());
            if (Convert.ToString(geckoWebBrowser1.Url).IndexOf("\\") == -1)
                if (geckoWebBrowser1.Document.Title.Length > 0) title = geckoWebBrowser1.Document.Title;
            UriChanged(Convert.ToString(geckoWebBrowser1.Url));
            this.Text = title;
            CheckBack();
            CheckForward();
            status.Text = "Downloaded";
        }

        private void CheckBack()
        {
            if (!geckoWebBrowser1.CanGoBack) {
                Back.Image = Properties.Resources.arrow_back_disabled;
                Back.Enabled = false;
                RightClickBack.Enabled = false;
            }
            else {
                Back.Image = Properties.Resources.arrow_back;
                Back.Enabled = true;
                RightClickBack.Enabled = true;
            }
        }

        private void CheckForward()
        {
            if (!geckoWebBrowser1.CanGoForward) {
                Forward.Image = Properties.Resources.arrow_forward_disabled;
                Forward.Enabled = false;
                RightClickForward.Enabled = false;
            }
            else {
                Forward.Image = Properties.Resources.arrow_forward;
                Forward.Enabled = true;
                RightClickForward.Enabled = true;
            }
        }

        private void geckoWebBrowser1_CanGoBackChanged(object sender, EventArgs e) => CheckBack();
        private void geckoWebBrowser1_CanGoForwardChanged(object sender, EventArgs e) => CheckForward();

        private void GoToUrl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                webNavigate(GoToUrl.Text);
            }
        }

        internal void webNavigate(string text, bool RefusePopups = false)
        {
            if (text != null && text.Length > 0)
            {
                string final = text;
                if (!isLegacy)
                {
                    string result = Handler.CheckURI(text, RefusePopups);
                    if (result != "false") final = result;
                }
                geckoWebBrowser1.Navigate(final);
            }
        }

        private void Picture_invert(object sender, MouseEventArgs e)
        {
            Bitmap pic = new Bitmap(((PictureBox)sender).Image);
            for (int y = 0; (y <= (pic.Height - 1)); y++)
            {
                for (int x = 0; (x <= (pic.Width - 1)); x++)
                {
                    Color inv = pic.GetPixel(x, y);
                    inv = Color.FromArgb(inv.A, (255 - inv.R), (255 - inv.G), (255 - inv.B));
                    pic.SetPixel(x, y, inv);
                }
            }
            ((PictureBox)sender).Image = pic;
        }

        /*private void ScrErr_Click(object sender, EventArgs e)
        {
            tableLayoutPanel1.Controls.Remove(geckoWebBrowser1);
            tableLayoutPanel1.Controls.Add(split, 0, 1);
            split.Panel1.Controls.Add(geckoWebBrowser1);
            tableLayoutPanel1.SetColumnSpan(split, 10);
        }

        private void ScrErrClose_Click(object sender, EventArgs e)
        {
            split.Panel1.Controls.Remove(geckoWebBrowser1);
            tableLayoutPanel1.Controls.Remove(split);
            tableLayoutPanel1.Controls.Add(geckoWebBrowser1, 0, 1);
        }*/

        private void geckoWebBrowser1_Navigating(object sender, Gecko.Events.GeckoNavigatingEventArgs e)
        {
            toolStripProgressBar1.Style = ProgressBarStyle.Marquee;
            toolStripProgressBar1.Value = 50;
            status.Text = "Searching for host...";
            Reload.Image = Properties.Resources.cancel;
            Reload.Click += Cancel_Click;
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            geckoWebBrowser1.Stop();
            Reload.Image = Properties.Resources.arrow_reload;
            Reload.Click += Reload_Click;

            Bitmap pic = new Bitmap(((PictureBox)sender).Image);
            for (int y = 0; (y <= (pic.Height - 1)); y++)
            {
                for (int x = 0; (x <= (pic.Width - 1)); x++)
                {
                    Color inv = pic.GetPixel(x, y);
                    inv = Color.FromArgb(inv.A, (255 - inv.R), (255 - inv.G), (255 - inv.B));
                    pic.SetPixel(x, y, inv);
                }
            }
            ((PictureBox)sender).Image = pic;
        }

        private void NewWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FFbrowser newtab = new FFbrowser(Handler);
            newtab.Show();
        }

        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            About abt = new About();
            abt.Show();
        }

        private void JavascriptConsoleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cons.Show();
            cons.BringToFront();
        }

        private void geckoWebBrowser1_ConsoleMessage(object sender, ConsoleMessageEventArgs e)
        {
            cons.LogMessage(e.Message);
        }

        private void ClearAllHistoryToolStripMenuItem_Click(object sender, EventArgs e) => ClrHistory();

        private void Undo_Click(object sender, EventArgs e)
        {
            if (geckoWebBrowser1.CanUndo) {
                geckoWebBrowser1.Undo();
            }
        }

        private void Redo_Click(object sender, EventArgs e)
        {
            if (geckoWebBrowser1.CanRedo)
            {
                geckoWebBrowser1.Redo();
            }
        }

        private void Copy_Click(object sender, EventArgs e)
        {
            if (geckoWebBrowser1.CanCopySelection)
            {
                geckoWebBrowser1.CopySelection();
            }
        }

        private void Paste_Click(object sender, EventArgs e)
        {
            if (geckoWebBrowser1.CanPaste ){
                geckoWebBrowser1.Paste();
            }
        }

        private void Cut_Click(object sender, EventArgs e) => geckoWebBrowser1.CutSelection(); 
        
        private void SelectAll_Click(object sender, EventArgs e)
        {
            geckoWebBrowser1.SelectAll();
        }

        private void geckoWebBrowser1_CreateWindow(object sender, GeckoCreateWindowEventArgs e)
        {
            FFbrowser browser = new FFbrowser(Handler);
            browser.webNavigate(e.WebBrowser.Url.ToString());
            e.Cancel = true;
        }

        private void ViewSource_Click(object sender, EventArgs e)
        {
            string name = string.Join("_", geckoWebBrowser1.DocumentTitle.Split(Path.GetInvalidFileNameChars()));
            string path = Path.Combine(TempPath, name + ".txt");
            nsIDOMDocument html = geckoWebBrowser1.Document.NativeDomDocument;
            nsAString retval = new nsAString();
            nsIDOMSerializer serializer = Xpcom.CreateInstance<nsIDOMSerializer>("@mozilla.org/xmlextras/xmlserializer;1");
            serializer.SerializeToString(html, retval);
            File.WriteAllText(path, retval.ToString());
            Process.Start("notepad", path);
        }

        private void FFbrowser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.F12)
            {
                cons.Show();
                cons.BringToFront();
            }
        }

        private void geckoWebBrowser1_NavigationError(object sender, Gecko.Events.GeckoNavigationErrorEventArgs e)
        {
            if (e.Uri.ToString() != geckoWebBrowser1.Url.ToString())
            {
                string message = $"Navigation error: Code {e.ErrorCode} on {e.Uri}{nl}{nl}Note that igbrowser:// urls are not supported on ExtV1 and that they may only be submitted via the navibox";
                cons.error(message);
            }
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog diag = new SaveFileDialog()
            {
                Title = "Save Webpage...",
                InitialDirectory = "%homedir%",
                Filter = "All files (*.*)|*.*|Html files (*.htm, *.html)|*.htm; *.html",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if(diag.ShowDialog() == DialogResult.OK)
                geckoWebBrowser1.SaveDocument(diag.FileName);
        }

        private void pageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog diag = new OpenFileDialog()
            {
                Title = "Open Webpage...",
                InitialDirectory = "%homedir%",
                Filter = "All files (*.*)|*.*|Html files (*.htm, *.html)|*.htm; *.html",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (diag.ShowDialog() == DialogResult.OK)
                geckoWebBrowser1.Navigate(diag.FileName);
        }
    }
}
