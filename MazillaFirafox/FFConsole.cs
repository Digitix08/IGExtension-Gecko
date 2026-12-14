using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MazillaFirafox
{
    public partial class FFConsole : Form
    {
        public FFConsole()
        {
            InitializeComponent();
        }
        long errors = 0, warns = 0, infos = 0, miscs = 0;
        SortOrder[] SortedCols = new SortOrder[3];
        string DateTimeFormat = "yyyy-MM-dd HH:mm:ss.fff";
        TextBox LoggedInfo = new TextBox() { Multiline = true };
        DateTime time = new DateTime();

        public void log(string s)
        {
            time = DateTime.Now;
            ListViewItem item = SetText(time.ToString(DateTimeFormat), "Log", s);
            LogList.Items.Add(item);
            miscs++;
            miscsLabel.Text = miscs.ToString() + " Misc";
        }
        public void info(string s)
        {
            time = DateTime.Now;
            ListViewItem item = SetText(time.ToString(DateTimeFormat), "Info", s);
            item.BackColor = Color.Aqua;
            LogList.Items.Add(item);
            infos++;
            infosLabel.Text = infos.ToString() + " Info";
        }
        public void warn(string s)
        {
            time = DateTime.Now;
            ListViewItem item = SetText(time.ToString(DateTimeFormat), "Warn", s);
            item.BackColor = Color.Orange;
            LogList.Items.Add(item);
            warns++;
            warnsLabel.Text = warns.ToString() + " Warn";
        }
        public void error(string s)
        {
            time = DateTime.Now;
            ListViewItem item = SetText(time.ToString(DateTimeFormat), "ERROR", s);
            item.BackColor = Color.Red;
            item.ForeColor = Color.White;
            LogList.Items.Add(item);
            errors++;
            errorsLabel.Text = errors.ToString() + " Error";
        }
        public void LogNaviChange(string page)
        {
            time = DateTime.Now;
            ListViewItem item = SetText(time.ToString(DateTimeFormat), "Navigated", page);
            item.BackColor = Color.Aqua;
            LogList.Items.Add(item);
            miscs++;
            miscsLabel.Text = miscs.ToString() + " Misc";
        }
        public void LogMessage(string message)
        {
            string actualInfo = message.Substring(12);
            if(actualInfo.Contains(":")) actualInfo = actualInfo.Substring(0, actualInfo.IndexOf(':'));
            switch (actualInfo)
            {
                case "Warning": warn(message); break;
                case "Error": error(message); break;
                default: log(message); break;
            }
        }
        public ListViewItem SetText(string time, string desc, string text)
        {
            string[] row = { desc, text };
            ListViewItem listViewItem = new ListViewItem(time);
            listViewItem.SubItems.AddRange(row);
            return listViewItem;
        }

        private void SCRErrorIE_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                this.Hide();
                e.Cancel = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LogList.Items.Clear();
            infos = 0; warns = 0; errors = 0; miscs = 0;
            errorsLabel.Text = errors.ToString() + " Error";
            warnsLabel.Text = warns.ToString() + " Warn";
            infosLabel.Text = infos.ToString() + " Info";
            miscsLabel.Text = miscs.ToString() + " Misc";
        }

        private void LogList_Click(object sender, EventArgs e)
        {
            if (LogLayoutPanel.Controls.Contains(LoggedInfo))
            {
                LogLayoutPanel.Controls.Remove(LoggedInfo);
                LogLayoutPanel.SetColumnSpan(LogList, 2);
            }
        }

        private void FFConsole_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Escape)
            {
                if (LogLayoutPanel.Controls.Contains(LoggedInfo))
                {
                    LogLayoutPanel.Controls.Remove(LoggedInfo);
                    LogLayoutPanel.SetColumnSpan(LogList, 2);
                }
            }
        }

        private void LogList_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            int col = e.Column;
            if (col > 0 && col < 3)
            {
                IEnumerable<ListViewItem> items = LogList.Items.Cast<ListViewItem>().OrderBy(x => x.SubItems[col].Text);
                LogList.BeginUpdate();
                LogList.Sorting = SortOrder.None;
                if (SortedCols[col] == SortOrder.Ascending)
                {
                    SortedCols[col] = SortOrder.Descending;
                    LogList.Columns[col].ImageIndex = 2;
                    items = items.Reverse();
                }
                else
                {
                    SortedCols[col] = SortOrder.Ascending;
                    LogList.Columns[col].ImageIndex = 1;
                }
                for (int i = 0; i < 3; i++)
                {
                    if(i != col)
                    {
                        SortedCols[i] = SortOrder.None;
                        LogList.Columns[i].ImageIndex = 0;
                    }
                }
                var SortedCol = items.ToArray();
                LogList.Items.Clear();
                LogList.Items.AddRange(SortedCol);
                LogList.EndUpdate();
            }
            else
            {
                if (LogList.Sorting == SortOrder.Descending)
                {
                    LogList.Sorting = SortOrder.Ascending;
                    SortedCols[col] = SortOrder.Ascending;
                    LogList.Columns[col].ImageIndex = 1;
                }
                else
                {
                    LogList.Sorting = SortOrder.Descending;
                    SortedCols[col] = SortOrder.Descending;
                    LogList.Columns[col].ImageIndex = 2;
                }
                LogList.BeginUpdate();
                for (int i = 1; i < 3; i++)
                {
                    SortedCols[i] = SortOrder.None;
                    LogList.Columns[i].ImageIndex = 0;
                }
                LogList.EndUpdate();
            }
        }

        private void FFConsole_Load(object sender, EventArgs e)
        {
            for (int i = 1; i < 3; i++)
            {
                LogList.Columns[i].ImageIndex = 0;
            }
            LogList.Columns[0].ImageIndex = 1;
            SortedCols[0] = SortOrder.Descending;
            LogList.Sorting = SortOrder.None;
        }

        private void LogList_KeyUp(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Return) GetItem(); }
        private void LogList_DoubleClick(object sender, EventArgs e) => GetItem();
        private void GetItem()
        {
            if (!LogLayoutPanel.Controls.Contains(LoggedInfo))
            {
                if (LogList.SelectedItems.Count > 0)
                {
                    LogLayoutPanel.SetColumnSpan(LogList, 1);
                    LogLayoutPanel.Controls.Add(LoggedInfo, 1, 2);
                    LoggedInfo.Multiline = true;
                    LoggedInfo.Dock = DockStyle.Fill;
                    LoggedInfo.Text = LogList.SelectedItems[0].SubItems[LogList.SelectedItems[0].SubItems.Count - 1].Text;
                }
            }
            else
            {
                LogLayoutPanel.Controls.Remove(LoggedInfo);
                LogLayoutPanel.SetColumnSpan(LogList, 2);
            }
        }
    }
}
