namespace UrlCleaner
{
    partial class UrlCleaner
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UrlCleaner));
            this.pathTx = new System.Windows.Forms.TextBox();
            this.urlListMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.openInBrowserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openContainerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openInNotepadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.clearColorsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resetCountersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.verifyLoadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeFromListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.checkDuplicatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.smallImages = new System.Windows.Forms.ImageList(this.components);
            this.closeBtn = new System.Windows.Forms.Button();
            this.statusTx = new System.Windows.Forms.TextBox();
            this.pathBtn = new System.Windows.Forms.Button();
            this.folderDlg = new System.Windows.Forms.FolderBrowserDialog();
            this.viewCount = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.statusGrp = new System.Windows.Forms.GroupBox();
            this.setWebBtn = new System.Windows.Forms.Button();
            this.setIconBtn = new System.Windows.Forms.Button();
            this.saveIconBtn = new System.Windows.Forms.Button();
            this.timeoutGb = new System.Windows.Forms.GroupBox();
            this.timeoutTx = new System.Windows.Forms.TextBox();
            this.muteBtn = new System.Windows.Forms.Button();
            this.webIcon = new System.Windows.Forms.Panel();
            this.orgIcon = new System.Windows.Forms.Panel();
            this.clearColorsBtn = new System.Windows.Forms.Button();
            this.clearCntBtn = new System.Windows.Forms.Button();
            this.badTx = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.goodTx = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.mainTip = new System.Windows.Forms.ToolTip(this.components);
            this.aboutBtn = new System.Windows.Forms.Button();
            this.configBtn = new System.Windows.Forms.Button();
            this.autoScrollCk = new System.Windows.Forms.CheckBox();
            this.verifyAllBtn = new System.Windows.Forms.Button();
            this.verifySelBtn = new System.Windows.Forms.Button();
            this.abortBtn = new System.Windows.Forms.Button();
            this.scanBtn = new System.Windows.Forms.Button();
            this.copyBtn = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.helpBtn = new System.Windows.Forms.Button();
            this.mainSplit = new System.Windows.Forms.SplitContainer();
            this.urlListView = new OAKListView();
            this.colDir = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colURL = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colOrgIcon = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colWebIcon = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colImages = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colLinks = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colPages = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colBlankPages = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDuration = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.overlay = new System.Windows.Forms.Panel();
            this.webBrowser = new Microsoft.Web.WebView2.WinForms.WebView2();
			this.panel = new System.Windows.Forms.Panel();
            this.verifyAbortGrp = new System.Windows.Forms.GroupBox();
            this.bannerRight = new System.Windows.Forms.Panel();
            this.delMovGrp = new System.Windows.Forms.GroupBox();
            this.saveIconDlg = new System.Windows.Forms.SaveFileDialog();
            this.urlBtn = new System.Windows.Forms.Button();
            this.urlListMenu.SuspendLayout();
            this.statusGrp.SuspendLayout();
            this.timeoutGb.SuspendLayout();
            this.mainSplit.Panel1.SuspendLayout();
            this.mainSplit.Panel2.SuspendLayout();
            this.mainSplit.SuspendLayout();
            this.panel.SuspendLayout();
            this.verifyAbortGrp.SuspendLayout();
            this.bannerRight.SuspendLayout();
            this.delMovGrp.SuspendLayout();
            this.SuspendLayout();
            // 
            // pathTx
            // 
            this.pathTx.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pathTx.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.pathTx.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.pathTx.Location = new System.Drawing.Point(106, 28);
            this.pathTx.Name = "pathTx";
            this.pathTx.Size = new System.Drawing.Size(817, 20);
            this.pathTx.TabIndex = 1;
            this.pathTx.TextChanged += new System.EventHandler(this.pathTx_TextChanged);
            this.pathTx.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.pathTx_PreviewKeyDown);
            // 
            // urlListMenu
            // 
            this.urlListMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openInBrowserToolStripMenuItem,
            this.openContainerToolStripMenuItem,
            this.openInNotepadToolStripMenuItem,
            this.toolStripSeparator2,
            this.clearColorsToolStripMenuItem,
            this.resetCountersToolStripMenuItem,
            this.toolStripSeparator1,
            this.verifyLoadToolStripMenuItem,
            this.deleteToolStripMenuItem,
            this.removeFromListToolStripMenuItem,
            this.checkDuplicatesToolStripMenuItem});
            this.urlListMenu.Name = "urlListMenu";
            this.urlListMenu.Size = new System.Drawing.Size(189, 214);
            // 
            // openInBrowserToolStripMenuItem
            // 
            this.openInBrowserToolStripMenuItem.Name = "openInBrowserToolStripMenuItem";
            this.openInBrowserToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.openInBrowserToolStripMenuItem.Text = "Open in Browser";
            this.openInBrowserToolStripMenuItem.Click += new System.EventHandler(this.openInBrowserToolStripMenuItem_Click);
            // 
            // openContainerToolStripMenuItem
            // 
            this.openContainerToolStripMenuItem.Name = "openContainerToolStripMenuItem";
            this.openContainerToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.openContainerToolStripMenuItem.Text = "Open Container";
            this.openContainerToolStripMenuItem.Click += new System.EventHandler(this.openContainerToolStripMenuItem_Click);
            // 
            // openInNotepadToolStripMenuItem
            // 
            this.openInNotepadToolStripMenuItem.Name = "openInNotepadToolStripMenuItem";
            this.openInNotepadToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.openInNotepadToolStripMenuItem.Text = "Open in Notepad";
            this.openInNotepadToolStripMenuItem.Click += new System.EventHandler(this.openInNotepadToolStripMenuItem_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(185, 6);
            // 
            // clearColorsToolStripMenuItem
            // 
            this.clearColorsToolStripMenuItem.Name = "clearColorsToolStripMenuItem";
            this.clearColorsToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.clearColorsToolStripMenuItem.Text = "Clear Colors";
            this.clearColorsToolStripMenuItem.Click += new System.EventHandler(this.clearColors_Click);
            // 
            // resetCountersToolStripMenuItem
            // 
            this.resetCountersToolStripMenuItem.Name = "resetCountersToolStripMenuItem";
            this.resetCountersToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.resetCountersToolStripMenuItem.Text = "Reset Counters";
            this.resetCountersToolStripMenuItem.Click += new System.EventHandler(this.clearCntBtn_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(185, 6);
            // 
            // verifyLoadToolStripMenuItem
            // 
            this.verifyLoadToolStripMenuItem.Name = "verifyLoadToolStripMenuItem";
            this.verifyLoadToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.verifyLoadToolStripMenuItem.Text = "Verify (Load) Selected";
            this.verifyLoadToolStripMenuItem.ToolTipText = "Verify selected rows";
            this.verifyLoadToolStripMenuItem.Click += new System.EventHandler(this.verifyLoadToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.deleteToolStripMenuItem.Text = "Delete Selected";
            this.deleteToolStripMenuItem.ToolTipText = "Permenantly Delete Selected files.";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // removeFromListToolStripMenuItem
            // 
            this.removeFromListToolStripMenuItem.Name = "removeFromListToolStripMenuItem";
            this.removeFromListToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.removeFromListToolStripMenuItem.Text = "Remove from List";
            this.removeFromListToolStripMenuItem.ToolTipText = "Remove Selected from List (files are Not deleted)";
            this.removeFromListToolStripMenuItem.Click += new System.EventHandler(this.removeFromListToolStripMenuItem_Click);
            // 
            // checkDuplicatesToolStripMenuItem
            // 
            this.checkDuplicatesToolStripMenuItem.Name = "checkDuplicatesToolStripMenuItem";
            this.checkDuplicatesToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.checkDuplicatesToolStripMenuItem.Text = "Check Duplicates";
            this.checkDuplicatesToolStripMenuItem.Click += new System.EventHandler(this.checkDuplicatesToolStripMenuItem_Click);
            // 
            // smallImages
            // 
            this.smallImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("smallImages.ImageStream")));
            this.smallImages.TransparentColor = System.Drawing.Color.Transparent;
            this.smallImages.Images.SetKeyName(0, "upBW.png");
            this.smallImages.Images.SetKeyName(1, "downBW.png");
            this.smallImages.Images.SetKeyName(2, "up2BW.png");
            this.smallImages.Images.SetKeyName(3, "down2BW.png");
            this.smallImages.Images.SetKeyName(4, "empty16.png");
            // 
            // closeBtn
            // 
            this.closeBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.closeBtn.Location = new System.Drawing.Point(969, 433);
            this.closeBtn.Name = "closeBtn";
            this.closeBtn.Size = new System.Drawing.Size(75, 23);
            this.closeBtn.TabIndex = 3;
            this.closeBtn.Text = "Close";
            this.closeBtn.UseVisualStyleBackColor = true;
            this.closeBtn.Click += new System.EventHandler(this.closeBtn_Click);
            // 
            // statusTx
            // 
            this.statusTx.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.statusTx.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.statusTx.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.FileSystem;
            this.statusTx.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.statusTx.Location = new System.Drawing.Point(17, 435);
            this.statusTx.Name = "statusTx";
            this.statusTx.ReadOnly = true;
            this.statusTx.Size = new System.Drawing.Size(889, 20);
            this.statusTx.TabIndex = 4;
            // 
            // pathBtn
            // 
            this.pathBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pathBtn.Location = new System.Drawing.Point(15, 26);
            this.pathBtn.Name = "pathBtn";
            this.pathBtn.Size = new System.Drawing.Size(75, 23);
            this.pathBtn.TabIndex = 7;
            this.pathBtn.Text = "Path...";
            this.mainTip.SetToolTip(this.pathBtn, "Select Folder Path to scan");
            this.pathBtn.UseVisualStyleBackColor = true;
            this.pathBtn.Click += new System.EventHandler(this.pathBtn_Click);
            // 
            // viewCount
            // 
            this.viewCount.AutoSize = true;
            this.viewCount.BackColor = System.Drawing.Color.Transparent;
            this.viewCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewCount.Location = new System.Drawing.Point(611, 16);
            this.viewCount.Name = "viewCount";
            this.viewCount.Size = new System.Drawing.Size(58, 42);
            this.viewCount.TabIndex = 3;
            this.viewCount.Text = "__";
            this.viewCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.mainTip.SetToolTip(this.viewCount, "# URL Files");
            // 
            // progressBar
            // 
            this.progressBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progressBar.Location = new System.Drawing.Point(17, 417);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(934, 10);
            this.progressBar.TabIndex = 12;
            this.progressBar.Visible = false;
            // 
            // statusGrp
            // 
            this.statusGrp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.statusGrp.Controls.Add(this.setWebBtn);
            this.statusGrp.Controls.Add(this.setIconBtn);
            this.statusGrp.Controls.Add(this.saveIconBtn);
            this.statusGrp.Controls.Add(this.timeoutGb);
            this.statusGrp.Controls.Add(this.muteBtn);
            this.statusGrp.Controls.Add(this.viewCount);
            this.statusGrp.Controls.Add(this.webIcon);
            this.statusGrp.Controls.Add(this.orgIcon);
            this.statusGrp.Controls.Add(this.clearColorsBtn);
            this.statusGrp.Controls.Add(this.clearCntBtn);
            this.statusGrp.Controls.Add(this.badTx);
            this.statusGrp.Controls.Add(this.label2);
            this.statusGrp.Controls.Add(this.goodTx);
            this.statusGrp.Controls.Add(this.label1);
            this.statusGrp.Location = new System.Drawing.Point(15, 97);
            this.statusGrp.Margin = new System.Windows.Forms.Padding(0);
            this.statusGrp.Name = "statusGrp";
            this.statusGrp.Padding = new System.Windows.Forms.Padding(0);
            this.statusGrp.Size = new System.Drawing.Size(1029, 71);
            this.statusGrp.TabIndex = 14;
            this.statusGrp.TabStop = false;
            // 
            // setWebBtn
            // 
            this.setWebBtn.Location = new System.Drawing.Point(366, 47);
            this.setWebBtn.Name = "setWebBtn";
            this.setWebBtn.Size = new System.Drawing.Size(75, 20);
            this.setWebBtn.TabIndex = 25;
            this.setWebBtn.Text = "Set to Web";
            this.mainTip.SetToolTip(this.setWebBtn, "Set URL icon to web icon by setting icon to web address.");
            this.setWebBtn.UseVisualStyleBackColor = true;
            this.setWebBtn.Click += new System.EventHandler(this.setWebBtn_Click);
            // 
            // setIconBtn
            // 
            this.setIconBtn.Location = new System.Drawing.Point(366, 28);
            this.setIconBtn.Name = "setIconBtn";
            this.setIconBtn.Size = new System.Drawing.Size(75, 20);
            this.setIconBtn.TabIndex = 24;
            this.setIconBtn.Text = "Set to Icon";
            this.mainTip.SetToolTip(this.setIconBtn, "Set URL icon to web icon by storing icon in My Pictures and pointing to it.");
            this.setIconBtn.UseVisualStyleBackColor = true;
            this.setIconBtn.Click += new System.EventHandler(this.setIconBtn_Click);
            // 
            // saveIconBtn
            // 
            this.saveIconBtn.Location = new System.Drawing.Point(366, 10);
            this.saveIconBtn.Name = "saveIconBtn";
            this.saveIconBtn.Size = new System.Drawing.Size(75, 20);
            this.saveIconBtn.TabIndex = 23;
            this.saveIconBtn.Text = "Save Icon...";
            this.saveIconBtn.UseVisualStyleBackColor = true;
            this.saveIconBtn.Click += new System.EventHandler(this.saveIconBtn_Click);
            // 
            // timeoutGb
            // 
            this.timeoutGb.Controls.Add(this.timeoutTx);
            this.timeoutGb.Location = new System.Drawing.Point(496, 14);
            this.timeoutGb.Name = "timeoutGb";
            this.timeoutGb.Size = new System.Drawing.Size(109, 44);
            this.timeoutGb.TabIndex = 22;
            this.timeoutGb.TabStop = false;
            this.timeoutGb.Text = "TimeOut Seconds";
            // 
            // timeoutTx
            // 
            this.timeoutTx.Location = new System.Drawing.Point(6, 18);
            this.timeoutTx.Name = "timeoutTx";
            this.timeoutTx.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.timeoutTx.Size = new System.Drawing.Size(92, 20);
            this.timeoutTx.TabIndex = 21;
            this.timeoutTx.Text = "10";
            this.timeoutTx.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.timeoutTx.TextChanged += new System.EventHandler(this.timeoutTx_TextChanged);
            // 
            // muteBtn
            // 
            this.muteBtn.BackgroundImage = global::UrlCleaner.Properties.Resources.muteOff;
            this.muteBtn.Location = new System.Drawing.Point(446, 12);
            this.muteBtn.Name = "muteBtn";
            this.muteBtn.Size = new System.Drawing.Size(50, 50);
            this.muteBtn.TabIndex = 20;
            this.mainTip.SetToolTip(this.muteBtn, "Turn sound on/off.");
            this.muteBtn.UseVisualStyleBackColor = true;
            this.muteBtn.Click += new System.EventHandler(this.muteBtn_Click);
            // 
            // webIcon
            // 
            this.webIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.webIcon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.webIcon.Location = new System.Drawing.Point(312, 14);
            this.webIcon.Name = "webIcon";
            this.webIcon.Size = new System.Drawing.Size(48, 48);
            this.webIcon.TabIndex = 19;
            this.mainTip.SetToolTip(this.webIcon, "Web Image");
            // 
            // orgIcon
            // 
            this.orgIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.orgIcon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.orgIcon.Location = new System.Drawing.Point(249, 14);
            this.orgIcon.Name = "orgIcon";
            this.orgIcon.Size = new System.Drawing.Size(48, 48);
            this.orgIcon.TabIndex = 18;
            this.mainTip.SetToolTip(this.orgIcon, "Icon Image");
            // 
            // clearColorsBtn
            // 
            this.clearColorsBtn.Location = new System.Drawing.Point(158, 36);
            this.clearColorsBtn.Name = "clearColorsBtn";
            this.clearColorsBtn.Size = new System.Drawing.Size(75, 23);
            this.clearColorsBtn.TabIndex = 17;
            this.clearColorsBtn.Text = "Clear Colors";
            this.mainTip.SetToolTip(this.clearColorsBtn, "Clear Counters");
            this.clearColorsBtn.UseVisualStyleBackColor = true;
            this.clearColorsBtn.Click += new System.EventHandler(this.clearColors_Click);
            // 
            // clearCntBtn
            // 
            this.clearCntBtn.Location = new System.Drawing.Point(158, 12);
            this.clearCntBtn.Name = "clearCntBtn";
            this.clearCntBtn.Size = new System.Drawing.Size(75, 23);
            this.clearCntBtn.TabIndex = 16;
            this.clearCntBtn.Text = "Clear#";
            this.mainTip.SetToolTip(this.clearCntBtn, "Clear Counters");
            this.clearCntBtn.UseVisualStyleBackColor = true;
            this.clearCntBtn.Click += new System.EventHandler(this.clearCntBtn_Click);
            // 
            // badTx
            // 
            this.badTx.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.badTx.Location = new System.Drawing.Point(45, 38);
            this.badTx.Name = "badTx";
            this.badTx.ReadOnly = true;
            this.badTx.Size = new System.Drawing.Size(100, 20);
            this.badTx.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label2.Location = new System.Drawing.Point(3, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Bad:";
            // 
            // goodTx
            // 
            this.goodTx.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.goodTx.Location = new System.Drawing.Point(45, 14);
            this.goodTx.Name = "goodTx";
            this.goodTx.ReadOnly = true;
            this.goodTx.Size = new System.Drawing.Size(100, 20);
            this.goodTx.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Green;
            this.label1.Location = new System.Drawing.Point(3, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Good:";
            // 
            // aboutBtn
            // 
            this.aboutBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.aboutBtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("aboutBtn.BackgroundImage")));
            this.aboutBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.aboutBtn.Location = new System.Drawing.Point(948, 12);
            this.aboutBtn.Name = "aboutBtn";
            this.aboutBtn.Size = new System.Drawing.Size(84, 84);
            this.aboutBtn.TabIndex = 15;
            this.mainTip.SetToolTip(this.aboutBtn, "About Author");
            this.aboutBtn.UseVisualStyleBackColor = true;
            this.aboutBtn.Click += new System.EventHandler(this.aboutBtn_Click);
            // 
            // configBtn
            // 
            this.configBtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("configBtn.BackgroundImage")));
            this.configBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.configBtn.Location = new System.Drawing.Point(106, 58);
            this.configBtn.Name = "configBtn";
            this.configBtn.Size = new System.Drawing.Size(38, 36);
            this.configBtn.TabIndex = 16;
            this.mainTip.SetToolTip(this.configBtn, "Scan Options");
            this.configBtn.UseVisualStyleBackColor = true;
            this.configBtn.Click += new System.EventHandler(this.configBtn_Click);
            // 
            // autoScrollCk
            // 
            this.autoScrollCk.AutoSize = true;
            this.autoScrollCk.Checked = true;
            this.autoScrollCk.CheckState = System.Windows.Forms.CheckState.Checked;
            this.autoScrollCk.Location = new System.Drawing.Point(279, 22);
            this.autoScrollCk.Name = "autoScrollCk";
            this.autoScrollCk.Size = new System.Drawing.Size(52, 17);
            this.autoScrollCk.TabIndex = 11;
            this.autoScrollCk.Text = "Scroll";
            this.mainTip.SetToolTip(this.autoScrollCk, "Auto Scroll during Validation.");
            this.autoScrollCk.UseVisualStyleBackColor = true;
            // 
            // verifyAllBtn
            // 
            this.verifyAllBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.verifyAllBtn.Location = new System.Drawing.Point(10, 18);
            this.verifyAllBtn.Name = "verifyAllBtn";
            this.verifyAllBtn.Size = new System.Drawing.Size(75, 23);
            this.verifyAllBtn.TabIndex = 8;
            this.verifyAllBtn.Text = "Verify All";
            this.mainTip.SetToolTip(this.verifyAllBtn, "Verify All url\'s in list by trying to load resource.");
            this.verifyAllBtn.UseVisualStyleBackColor = true;
            this.verifyAllBtn.Click += new System.EventHandler(this.verifyAllBtn_Click);
            // 
            // verifySelBtn
            // 
            this.verifySelBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.verifySelBtn.Location = new System.Drawing.Point(91, 18);
            this.verifySelBtn.Name = "verifySelBtn";
            this.verifySelBtn.Size = new System.Drawing.Size(101, 23);
            this.verifySelBtn.TabIndex = 10;
            this.verifySelBtn.Text = "Verify Selected";
            this.mainTip.SetToolTip(this.verifySelBtn, "Verify only selected url\'s by trying to load resource.");
            this.verifySelBtn.UseVisualStyleBackColor = true;
            this.verifySelBtn.Click += new System.EventHandler(this.verifySelBtn_Click);
            // 
            // abortBtn
            // 
            this.abortBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.abortBtn.Location = new System.Drawing.Point(198, 18);
            this.abortBtn.Name = "abortBtn";
            this.abortBtn.Size = new System.Drawing.Size(75, 23);
            this.abortBtn.TabIndex = 6;
            this.abortBtn.Text = "Abort";
            this.mainTip.SetToolTip(this.abortBtn, "Abort verification. Partial results will be shown.");
            this.abortBtn.UseVisualStyleBackColor = true;
            this.abortBtn.Click += new System.EventHandler(this.abortBtn_Click);
            // 
            // scanBtn
            // 
            this.scanBtn.Enabled = false;
            this.scanBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.scanBtn.Location = new System.Drawing.Point(15, 65);
            this.scanBtn.Name = "scanBtn";
            this.scanBtn.Size = new System.Drawing.Size(75, 23);
            this.scanBtn.TabIndex = 5;
            this.scanBtn.Text = "Scan";
            this.mainTip.SetToolTip(this.scanBtn, "Scan Folder Path for *.url Files and add them to list view below.");
            this.scanBtn.UseVisualStyleBackColor = true;
            this.scanBtn.Click += new System.EventHandler(this.scanBtn_Click);
            // 
            // copyBtn
            // 
            this.copyBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.copyBtn.Location = new System.Drawing.Point(88, 17);
            this.copyBtn.Name = "copyBtn";
            this.copyBtn.Size = new System.Drawing.Size(63, 23);
            this.copyBtn.TabIndex = 14;
            this.copyBtn.Text = "Copy";
            this.mainTip.SetToolTip(this.copyBtn, "Copy Checked URL file names to Paste Buffer");
            this.copyBtn.UseVisualStyleBackColor = true;
            this.copyBtn.Click += new System.EventHandler(this.copyBtn_Click);
            // 
            // deleteBtn
            // 
            this.deleteBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteBtn.Location = new System.Drawing.Point(6, 17);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(60, 23);
            this.deleteBtn.TabIndex = 13;
            this.deleteBtn.Text = "Delete";
            this.mainTip.SetToolTip(this.deleteBtn, "Delete Checked URL files.");
            this.deleteBtn.UseVisualStyleBackColor = true;
            this.deleteBtn.Click += new System.EventHandler(this.deleteBtn_Click);
            // 
            // helpBtn
            // 
            this.helpBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.helpBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.helpBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.helpBtn.Location = new System.Drawing.Point(969, 410);
            this.helpBtn.Name = "helpBtn";
            this.helpBtn.Size = new System.Drawing.Size(75, 23);
            this.helpBtn.TabIndex = 15;
            this.helpBtn.Text = "Help";
            this.mainTip.SetToolTip(this.helpBtn, "Copy Checked URL file names to Paste Buffer");
            this.helpBtn.UseVisualStyleBackColor = false;
            this.helpBtn.Click += new System.EventHandler(this.helpBtn_Click);
            // 
            // mainSplit
            // 
            this.mainSplit.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mainSplit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.mainSplit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("mainSplit.BackgroundImage")));
            this.mainSplit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.mainSplit.Location = new System.Drawing.Point(15, 171);
            this.mainSplit.Name = "mainSplit";
            // 
            // mainSplit.Panel1
            // 
            this.mainSplit.Panel1.Controls.Add(this.urlListView);
            // 
            // mainSplit.Panel2
            // 
            this.mainSplit.Panel2.Controls.Add(this.overlay);
            this.mainSplit.Panel2.Controls.Add(this.webBrowser);
            this.mainSplit.Size = new System.Drawing.Size(1029, 235);
            this.mainSplit.SplitterDistance = 824;
            this.mainSplit.SplitterWidth = 8;
            this.mainSplit.TabIndex = 9;
            // 
            // urlListView
            // 
            this.urlListView.BackColor = System.Drawing.SystemColors.Window;
            this.urlListView.CheckBoxes = true;
            this.urlListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colDir,
            this.colName,
            this.colDate,
            this.colURL,
            this.colStatus,
            this.colOrgIcon,
            this.colWebIcon,
            this.colImages,
            this.colLinks,
            this.colPages,
            this.colBlankPages,
            this.colDuration});
            this.urlListView.ContextMenuStrip = this.urlListMenu;
            this.urlListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.urlListView.FullRowSelect = true;
            this.urlListView.GridLines = true;
            this.urlListView.HideSelection = false;
            this.urlListView.Location = new System.Drawing.Point(0, 0);
            this.urlListView.Name = "urlListView";
            this.urlListView.Size = new System.Drawing.Size(820, 231);
            this.urlListView.SmallImageList = this.smallImages;
            this.urlListView.TabIndex = 2;
            this.urlListView.UseCompatibleStateImageBehavior = false;
            this.urlListView.View = System.Windows.Forms.View.Details;
            this.urlListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ColumnSort_Click);
            this.urlListView.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.urlListView_ItemChecked);
            this.urlListView.ItemMouseHover += new System.Windows.Forms.ListViewItemMouseHoverEventHandler(this.urlListView_ItemMouseHover);
			this.urlListView.ItemSelectionChanged += new System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.urlListView_ItemSelectionChanged);
			this.urlListView.DoubleClick += new System.EventHandler(this.urlListView_SelectedIndexChanged);
            this.urlListView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.urlListView_KeyUp);
            this.urlListView.MouseMove += new System.Windows.Forms.MouseEventHandler(this.urlListView_MouseMove);
            // 
            // colDir
            // 
            this.colDir.Text = "Directory";
            this.colDir.Width = 100;
            // 
            // colName
            // 
            this.colName.Text = "Name";
            this.colName.Width = 100;
            // 
            // colDate
            // 
            this.colDate.Text = "Date";
            this.colDate.Width = 100;
            // 
            // colURL
            // 
            this.colURL.Text = "URL";
            this.colURL.Width = 200;
            // 
            // colStatus
            // 
            this.colStatus.Text = "Status";
            // 
            // colOrgIcon
            // 
            this.colOrgIcon.Text = "Org Icon";
            // 
            // colWebIcon
            // 
            this.colWebIcon.Text = "WebIcon";
            // 
            // colImages
            // 
            this.colImages.Text = "#Images";
            this.colImages.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // colLinks
            // 
            this.colLinks.Text = "#Links";
            this.colLinks.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // colPages
            // 
            this.colPages.Text = "#Pages";
            this.colPages.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // colBlankPages
            // 
            this.colBlankPages.Text = "#Blank";
            this.colBlankPages.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // colDuration
            // 
            this.colDuration.Text = "Seconds";
            this.colDuration.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // overlay
            // 
            this.overlay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.overlay.BackColor = System.Drawing.Color.Gray;
            this.overlay.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("overlay.BackgroundImage")));
            this.overlay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.overlay.Location = new System.Drawing.Point(0, 0);
            this.overlay.Name = "overlay";
            this.overlay.Size = new System.Drawing.Size(193, 231);
            this.overlay.TabIndex = 1;
            // 
            // webBrowser
            // 
            this.webBrowser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowser.Location = new System.Drawing.Point(0, 0);
            this.webBrowser.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser.Name = "webBrowser";
            this.webBrowser.Size = new System.Drawing.Size(193, 231);
            this.webBrowser.TabIndex = 0;
            // 
            // panel
            // 
            this.panel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel.BackgroundImage")));
            this.panel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.panel.Controls.Add(this.configBtn);
            this.panel.Controls.Add(this.verifyAbortGrp);
            this.panel.Controls.Add(this.scanBtn);
            this.panel.Location = new System.Drawing.Point(0, 0);
            this.panel.Name = "panel";
            this.panel.Size = new System.Drawing.Size(527, 178);
            this.panel.TabIndex = 4;
            // 
            // verifyAbortGrp
            // 
            this.verifyAbortGrp.BackColor = System.Drawing.Color.Transparent;
            this.verifyAbortGrp.Controls.Add(this.autoScrollCk);
            this.verifyAbortGrp.Controls.Add(this.verifyAllBtn);
            this.verifyAbortGrp.Controls.Add(this.verifySelBtn);
            this.verifyAbortGrp.Controls.Add(this.abortBtn);
            this.verifyAbortGrp.Location = new System.Drawing.Point(159, 47);
            this.verifyAbortGrp.Margin = new System.Windows.Forms.Padding(0);
            this.verifyAbortGrp.Name = "verifyAbortGrp";
            this.verifyAbortGrp.Padding = new System.Windows.Forms.Padding(0);
            this.verifyAbortGrp.Size = new System.Drawing.Size(359, 47);
            this.verifyAbortGrp.TabIndex = 11;
            this.verifyAbortGrp.TabStop = false;
            // 
            // bannerRight
            // 
            this.bannerRight.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bannerRight.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bannerRight.BackgroundImage")));
            this.bannerRight.Controls.Add(this.delMovGrp);
            this.bannerRight.Location = new System.Drawing.Point(500, 0);
            this.bannerRight.Margin = new System.Windows.Forms.Padding(0);
            this.bannerRight.Name = "bannerRight";
            this.bannerRight.Size = new System.Drawing.Size(542, 97);
            this.bannerRight.TabIndex = 16;
            // 
            // delMovGrp
            // 
            this.delMovGrp.BackColor = System.Drawing.Color.Transparent;
            this.delMovGrp.Controls.Add(this.copyBtn);
            this.delMovGrp.Controls.Add(this.deleteBtn);
            this.delMovGrp.Location = new System.Drawing.Point(33, 48);
            this.delMovGrp.Name = "delMovGrp";
            this.delMovGrp.Size = new System.Drawing.Size(175, 46);
            this.delMovGrp.TabIndex = 0;
            this.delMovGrp.TabStop = false;
            this.delMovGrp.Text = "Checked";
            // 
            // saveIconDlg
            // 
            this.saveIconDlg.Filter = "Icon|*.ico|Png|*.png";
            this.saveIconDlg.Title = "Save Icon Image";
            // 
            // urlBtn
            // 
            this.urlBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.urlBtn.Location = new System.Drawing.Point(923, 433);
            this.urlBtn.Name = "urlBtn";
            this.urlBtn.Size = new System.Drawing.Size(40, 23);
            this.urlBtn.TabIndex = 17;
            this.urlBtn.Text = "Url";
            this.urlBtn.UseVisualStyleBackColor = true;
            this.urlBtn.Click += new System.EventHandler(this.urlBtn_Click);
            // 
            // UrlCleaner
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(210)))));
            this.ClientSize = new System.Drawing.Size(1056, 465);
            this.Controls.Add(this.urlBtn);
            this.Controls.Add(this.helpBtn);
            this.Controls.Add(this.aboutBtn);
            this.Controls.Add(this.statusGrp);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.pathBtn);
            this.Controls.Add(this.mainSplit);
            this.Controls.Add(this.statusTx);
            this.Controls.Add(this.closeBtn);
            this.Controls.Add(this.pathTx);
            this.Controls.Add(this.panel);
            this.Controls.Add(this.bannerRight);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "UrlCleaner";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "Url Cleaner v1.0 - DLang";
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.UrlCleaner_KeyUp);
            this.urlListMenu.ResumeLayout(false);
            this.statusGrp.ResumeLayout(false);
            this.statusGrp.PerformLayout();
            this.timeoutGb.ResumeLayout(false);
            this.timeoutGb.PerformLayout();
            this.mainSplit.Panel1.ResumeLayout(false);
            this.mainSplit.Panel2.ResumeLayout(false);
            this.mainSplit.ResumeLayout(false);
            this.panel.ResumeLayout(false);
            this.verifyAbortGrp.ResumeLayout(false);
            this.verifyAbortGrp.PerformLayout();
            this.bannerRight.ResumeLayout(false);
            this.delMovGrp.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox pathTx;
        private OAKListView urlListView;
        private System.Windows.Forms.Button closeBtn;
        private System.Windows.Forms.ColumnHeader colDir;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colDate;
        private System.Windows.Forms.TextBox statusTx;
        private System.Windows.Forms.Button scanBtn;
        private System.Windows.Forms.Button abortBtn;
        private System.Windows.Forms.Button pathBtn;
        private System.Windows.Forms.FolderBrowserDialog folderDlg;
        private System.Windows.Forms.ColumnHeader colURL;
        private System.Windows.Forms.Button verifyAllBtn;
        private System.Windows.Forms.SplitContainer mainSplit;
        private Microsoft.Web.WebView2.WinForms.WebView2 webBrowser;
        private System.Windows.Forms.Button verifySelBtn;
        private System.Windows.Forms.GroupBox verifyAbortGrp;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.ColumnHeader colImages;
        private System.Windows.Forms.ColumnHeader colLinks;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Button deleteBtn;
        private System.Windows.Forms.GroupBox statusGrp;
        private System.Windows.Forms.TextBox badTx;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox goodTx;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ContextMenuStrip urlListMenu;
        private System.Windows.Forms.ToolStripMenuItem openContainerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openInNotepadToolStripMenuItem;
        private System.Windows.Forms.ToolTip mainTip;
        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.Button aboutBtn;
        private System.Windows.Forms.Panel overlay;
        private System.Windows.Forms.ToolStripMenuItem clearColorsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resetCountersToolStripMenuItem;
        private System.Windows.Forms.Button clearColorsBtn;
        private System.Windows.Forms.Button clearCntBtn;
        private System.Windows.Forms.Button configBtn;
        private System.Windows.Forms.ColumnHeader colOrgIcon;
        private System.Windows.Forms.ColumnHeader colWebIcon;
        private System.Windows.Forms.ImageList smallImages;
        private System.Windows.Forms.Panel webIcon;
        private System.Windows.Forms.Panel orgIcon;
        private System.Windows.Forms.ToolStripMenuItem openInBrowserToolStripMenuItem;
        private System.Windows.Forms.Panel bannerRight;
        private System.Windows.Forms.GroupBox delMovGrp;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem verifyLoadToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem removeFromListToolStripMenuItem;
        private System.Windows.Forms.Button copyBtn;
        private System.Windows.Forms.ColumnHeader colDuration;
        private System.Windows.Forms.ToolStripMenuItem checkDuplicatesToolStripMenuItem;
        private System.Windows.Forms.ColumnHeader colPages;
        private System.Windows.Forms.CheckBox autoScrollCk;
        private System.Windows.Forms.Label viewCount;
        private System.Windows.Forms.Button muteBtn;
        private System.Windows.Forms.GroupBox timeoutGb;
        private System.Windows.Forms.TextBox timeoutTx;
        private System.Windows.Forms.Button setIconBtn;
        private System.Windows.Forms.Button saveIconBtn;
        private System.Windows.Forms.SaveFileDialog saveIconDlg;
        private System.Windows.Forms.Button setWebBtn;
        private System.Windows.Forms.Button helpBtn;
        private System.Windows.Forms.ColumnHeader colBlankPages;
        private System.Windows.Forms.Button urlBtn;
    }
}

