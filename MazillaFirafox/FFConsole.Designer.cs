
namespace MazillaFirafox
{
    partial class FFConsole
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FFConsole));
            this.LogList = new System.Windows.Forms.ListView();
            this.TimeDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Desc = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.LogLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.clearLogs = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.infosLabel = new System.Windows.Forms.Label();
            this.miscsLabel = new System.Windows.Forms.Label();
            this.errorsLabel = new System.Windows.Forms.Label();
            this.warnsLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.LogLayoutPanel.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // LogList
            // 
            this.LogList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.TimeDate,
            this.Type,
            this.Desc});
            this.LogLayoutPanel.SetColumnSpan(this.LogList, 2);
            this.LogList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogList.FullRowSelect = true;
            this.LogList.HideSelection = false;
            this.LogList.Location = new System.Drawing.Point(3, 48);
            this.LogList.Name = "LogList";
            this.LogList.Size = new System.Drawing.Size(794, 369);
            this.LogList.SmallImageList = this.imageList1;
            this.LogList.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.LogList.TabIndex = 3;
            this.LogList.UseCompatibleStateImageBehavior = false;
            this.LogList.View = System.Windows.Forms.View.Details;
            this.LogList.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.LogList_ColumnClick);
            this.LogList.Click += new System.EventHandler(this.LogList_Click);
            this.LogList.DoubleClick += new System.EventHandler(this.LogList_DoubleClick);
            this.LogList.KeyUp += new System.Windows.Forms.KeyEventHandler(this.LogList_KeyUp);
            // 
            // TimeDate
            // 
            this.TimeDate.Text = "Date/Time";
            this.TimeDate.Width = 165;
            // 
            // Type
            // 
            this.Type.Text = "Type";
            this.Type.Width = 95;
            // 
            // Desc
            // 
            this.Desc.Text = "Description";
            this.Desc.Width = 445;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "none");
            this.imageList1.Images.SetKeyName(1, "up");
            this.imageList1.Images.SetKeyName(2, "down");
            // 
            // LogLayoutPanel
            // 
            this.LogLayoutPanel.ColumnCount = 2;
            this.LogLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.LogLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.LogLayoutPanel.Controls.Add(this.clearLogs, 0, 3);
            this.LogLayoutPanel.Controls.Add(this.LogList, 0, 2);
            this.LogLayoutPanel.Controls.Add(this.tableLayoutPanel1, 1, 1);
            this.LogLayoutPanel.Controls.Add(this.label1, 0, 1);
            this.LogLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LogLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this.LogLayoutPanel.Name = "LogLayoutPanel";
            this.LogLayoutPanel.RowCount = 4;
            this.LogLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.LogLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.LogLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.LogLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.LogLayoutPanel.Size = new System.Drawing.Size(800, 450);
            this.LogLayoutPanel.TabIndex = 4;
            // 
            // clearLogs
            // 
            this.clearLogs.Location = new System.Drawing.Point(3, 423);
            this.clearLogs.Name = "clearLogs";
            this.clearLogs.Size = new System.Drawing.Size(75, 23);
            this.clearLogs.TabIndex = 2;
            this.clearLogs.Text = "Clear";
            this.clearLogs.UseVisualStyleBackColor = true;
            this.clearLogs.Click += new System.EventHandler(this.button1_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.infosLabel, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.miscsLabel, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.errorsLabel, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.warnsLabel, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(103, 23);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 19F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(694, 19);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // infosLabel
            // 
            this.infosLabel.AutoSize = true;
            this.infosLabel.BackColor = System.Drawing.Color.Aqua;
            this.infosLabel.Cursor = System.Windows.Forms.Cursors.Default;
            this.infosLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.infosLabel.Location = new System.Drawing.Point(349, 0);
            this.infosLabel.Name = "infosLabel";
            this.infosLabel.Size = new System.Drawing.Size(167, 19);
            this.infosLabel.TabIndex = 9;
            this.infosLabel.Text = "0 Info";
            this.infosLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // miscsLabel
            // 
            this.miscsLabel.AutoSize = true;
            this.miscsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.miscsLabel.Location = new System.Drawing.Point(522, 0);
            this.miscsLabel.Name = "miscsLabel";
            this.miscsLabel.Size = new System.Drawing.Size(169, 19);
            this.miscsLabel.TabIndex = 8;
            this.miscsLabel.Text = "0 Misc";
            this.miscsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // errorsLabel
            // 
            this.errorsLabel.AutoSize = true;
            this.errorsLabel.BackColor = System.Drawing.Color.Red;
            this.errorsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.errorsLabel.ForeColor = System.Drawing.Color.White;
            this.errorsLabel.Location = new System.Drawing.Point(3, 0);
            this.errorsLabel.Name = "errorsLabel";
            this.errorsLabel.Size = new System.Drawing.Size(167, 19);
            this.errorsLabel.TabIndex = 7;
            this.errorsLabel.Text = "0 Error";
            this.errorsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // warnsLabel
            // 
            this.warnsLabel.AutoSize = true;
            this.warnsLabel.BackColor = System.Drawing.Color.Orange;
            this.warnsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.warnsLabel.Location = new System.Drawing.Point(176, 0);
            this.warnsLabel.Name = "warnsLabel";
            this.warnsLabel.Size = new System.Drawing.Size(167, 19);
            this.warnsLabel.TabIndex = 6;
            this.warnsLabel.Text = "0 Warn";
            this.warnsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "Statistics:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FFConsole
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LogLayoutPanel);
            this.KeyPreview = true;
            this.Name = "FFConsole";
            this.Text = "Javascript console";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.SCRErrorIE_FormClosing);
            this.Load += new System.EventHandler(this.FFConsole_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FFConsole_KeyDown);
            this.LogLayoutPanel.ResumeLayout(false);
            this.LogLayoutPanel.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView LogList;
        private System.Windows.Forms.ColumnHeader Type;
        private System.Windows.Forms.ColumnHeader Desc;
        private System.Windows.Forms.TableLayoutPanel LogLayoutPanel;
        private System.Windows.Forms.Button clearLogs;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label errorsLabel;
        private System.Windows.Forms.Label warnsLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label infosLabel;
        private System.Windows.Forms.Label miscsLabel;
        private System.Windows.Forms.ColumnHeader TimeDate;
        private System.Windows.Forms.ImageList imageList1;
    }
}