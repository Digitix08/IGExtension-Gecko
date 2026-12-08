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
        TextBox textBox1 = new TextBox() { Multiline = true };
        DateTime time = new DateTime();

        public void log(string s)
        {
            time = DateTime.Now;
            GetText(time.ToString(), s);
            miscs++;
            miscsLabel.Text = miscs.ToString() + " Misc";
        }
        public void info(string s)
        {
            string[] row = { s };
            var listViewItem = logList.Items.Add("Info:");
            listViewItem.SubItems.AddRange(row);
            listViewItem.BackColor = Color.Aqua;
            infos++;
            infosLabel.Text = infos.ToString() + " Info";
        }
        public void warn(string s)
        {
            string[] row = { s };
            var listViewItem = logList.Items.Add("Warn:");
            listViewItem.SubItems.AddRange(row);
            listViewItem.BackColor = Color.Orange;
            warns++;
            warnsLabel.Text = warns.ToString() + " Warn";
        }
        public void error(string s)
        {
            string[] row = { s };
            var listViewItem = logList.Items.Add("ERROR:");
            listViewItem.SubItems.AddRange(row);
            listViewItem.BackColor = Color.Red;
            listViewItem.ForeColor = Color.White;
            errors++;
            errorsLabel.Text = errors.ToString() + " Error";
        }
        public void LogError(string page, string row, string column, string error, string text)
        {
            string errorText = "Page:" + Environment.NewLine
                + page + Environment.NewLine
                + "Row: " + row + Environment.NewLine
                + "Character: " + column + Environment.NewLine
                + "Error Code: " + error + Environment.NewLine
                + "Description: " + text;
            string[] line = { text, errorText };
            var listViewItem = logList.Items.Add("Script Error");
            listViewItem.SubItems.AddRange(line);
            listViewItem.BackColor = Color.Red;
            listViewItem.ForeColor = Color.White;
        }
        public void LogNaviChange(string page)
        {
            string[] line = { page };
            var listViewItem = logList.Items.Add("Navigated");
            listViewItem.SubItems.AddRange(line);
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
        public void GetText(string desc, string text)
        {
            string[] row = { text };
            var listViewItem = logList.Items.Add(desc);
            listViewItem.SubItems.AddRange(row);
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
            logList.Items.Clear();
            infos = 0; warns = 0; errors = 0; miscs = 0;
            errorsLabel.Text = errors.ToString() + " Error";
            warnsLabel.Text = warns.ToString() + " Warn";
            infosLabel.Text = infos.ToString() + " Info";
            miscsLabel.Text = miscs.ToString() + " Misc";
        }

        private void logList_Click(object sender, EventArgs e)
        {
            if (LogLayoutPanel.Controls.Contains(textBox1))
            {
                LogLayoutPanel.Controls.Remove(textBox1);
                LogLayoutPanel.SetColumnSpan(logList, 2);
            }
        }

        private void FFConsole_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Escape)
            {
                if (LogLayoutPanel.Controls.Contains(textBox1))
                {
                    LogLayoutPanel.Controls.Remove(textBox1);
                    LogLayoutPanel.SetColumnSpan(logList, 2);
                }
            }
        }

        private void logList_KeyUp(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Return) GetItem(); }
        private void logList_DoubleClick(object sender, EventArgs e) => GetItem();
        private void GetItem()
        {
            if (!LogLayoutPanel.Controls.Contains(textBox1))
            {
                if (logList.SelectedItems.Count > 0)
                {
                    LogLayoutPanel.SetColumnSpan(logList, 1);
                    LogLayoutPanel.Controls.Add(textBox1, 1, 2);
                    textBox1.Multiline = true;
                    textBox1.Dock = DockStyle.Fill;
                    textBox1.Text = logList.SelectedItems[0].SubItems[logList.SelectedItems[0].SubItems.Count - 1].Text;
                }
            }
            else
            {
                LogLayoutPanel.Controls.Remove(textBox1);
                LogLayoutPanel.SetColumnSpan(logList, 2);
            }
        }
    }
}
