namespace UrlCleaner
{
    partial class OptionsDlg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OptionsDlg));
            this.cancelBtn = new System.Windows.Forms.Button();
            this.mainSplit = new System.Windows.Forms.SplitContainer();
            this.includeUI = new FilterUI();
            this.excludeUI = new FilterUI();
            this.title = new System.Windows.Forms.Label();
            this.acceptBtn = new System.Windows.Forms.Button();
            this.helpTx = new System.Windows.Forms.TextBox();
            this.mainSplit.Panel1.SuspendLayout();
            this.mainSplit.Panel2.SuspendLayout();
            this.mainSplit.SuspendLayout();
            this.SuspendLayout();
            // 
            // cancelBtn
            // 
            this.cancelBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelBtn.Location = new System.Drawing.Point(362, 373);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(75, 23);
            this.cancelBtn.TabIndex = 0;
            this.cancelBtn.Text = "Cancel";
            this.cancelBtn.UseVisualStyleBackColor = true;
            this.cancelBtn.Click += new System.EventHandler(this.cancelBtn_Click);
            // 
            // mainSplit
            // 
            this.mainSplit.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mainSplit.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("mainSplit.BackgroundImage")));
            this.mainSplit.Location = new System.Drawing.Point(12, 129);
            this.mainSplit.Name = "mainSplit";
            // 
            // mainSplit.Panel1
            // 
            this.mainSplit.Panel1.Controls.Add(this.includeUI);
            // 
            // mainSplit.Panel2
            // 
            this.mainSplit.Panel2.Controls.Add(this.excludeUI);
            this.mainSplit.Size = new System.Drawing.Size(425, 238);
            this.mainSplit.SplitterDistance = 221;
            this.mainSplit.TabIndex = 1;
            // 
            // includeUI
            // 
            this.includeUI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(210)))), ((int)(((byte)(192)))));
            this.includeUI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.includeUI.List = new FilterUI.CheckedValue[0];
            this.includeUI.Location = new System.Drawing.Point(0, 0);
            this.includeUI.Name = "includeUI";
            this.includeUI.Size = new System.Drawing.Size(221, 238);
            this.includeUI.TabIndex = 1;
            this.includeUI.Title = "Include Pattern";
            // 
            // excludeUI
            // 
            this.excludeUI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(192)))), ((int)(((byte)(210)))));
            this.excludeUI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.excludeUI.List = new FilterUI.CheckedValue[0];
            this.excludeUI.Location = new System.Drawing.Point(0, 0);
            this.excludeUI.Name = "excludeUI";
            this.excludeUI.Size = new System.Drawing.Size(200, 238);
            this.excludeUI.TabIndex = 0;
            this.excludeUI.Title = "Exclude Pattern";
            // 
            // title
            // 
            this.title.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.title.BackColor = System.Drawing.Color.Silver;
            this.title.Location = new System.Drawing.Point(12, 9);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(425, 24);
            this.title.TabIndex = 2;
            this.title.Text = "Scan Match Patterns";
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // acceptBtn
            // 
            this.acceptBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.acceptBtn.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.acceptBtn.Location = new System.Drawing.Point(281, 373);
            this.acceptBtn.Name = "acceptBtn";
            this.acceptBtn.Size = new System.Drawing.Size(75, 23);
            this.acceptBtn.TabIndex = 3;
            this.acceptBtn.Text = "Accept";
            this.acceptBtn.UseVisualStyleBackColor = true;
            this.acceptBtn.Click += new System.EventHandler(this.acceptBtn_Click);
            // 
            // helpTx
            // 
            this.helpTx.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.helpTx.Location = new System.Drawing.Point(15, 36);
            this.helpTx.Multiline = true;
            this.helpTx.Name = "helpTx";
            this.helpTx.ReadOnly = true;
            this.helpTx.Size = new System.Drawing.Size(422, 87);
            this.helpTx.TabIndex = 5;
            this.helpTx.Text = resources.GetString("helpTx.Text");
            // 
            // OptionsDlg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(449, 408);
            this.Controls.Add(this.helpTx);
            this.Controls.Add(this.acceptBtn);
            this.Controls.Add(this.title);
            this.Controls.Add(this.mainSplit);
            this.Controls.Add(this.cancelBtn);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "OptionsDlg";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "UrlCleaner Options";
            this.mainSplit.Panel1.ResumeLayout(false);
            this.mainSplit.Panel2.ResumeLayout(false);
            this.mainSplit.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cancelBtn;
        private System.Windows.Forms.SplitContainer mainSplit;
        private FilterUI excludeUI;
        private FilterUI includeUI;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Button acceptBtn;
        private System.Windows.Forms.TextBox helpTx;
    }
}