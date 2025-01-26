namespace UrlCleaner
{
    partial class FindDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FindDialog));
            this.whatCombo = new System.Windows.Forms.ComboBox();
            this.optionsGrp = new System.Windows.Forms.GroupBox();
            this.regularExpCk = new System.Windows.Forms.CheckBox();
            this.matchCaseCk = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.findAllBtn = new System.Windows.Forms.Button();
            this.findNextBtn = new System.Windows.Forms.Button();
            this.findFirstBtn = new System.Windows.Forms.Button();
            this.optionsGrp.SuspendLayout();
            this.SuspendLayout();
            // 
            // whatCombo
            // 
            this.whatCombo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.whatCombo.FormattingEnabled = true;
            this.whatCombo.Location = new System.Drawing.Point(14, 33);
            this.whatCombo.Name = "whatCombo";
            this.whatCombo.Size = new System.Drawing.Size(228, 21);
            this.whatCombo.TabIndex = 0;
            // 
            // optionsGrp
            // 
            this.optionsGrp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.optionsGrp.BackColor = System.Drawing.Color.Transparent;
            this.optionsGrp.Controls.Add(this.regularExpCk);
            this.optionsGrp.Controls.Add(this.matchCaseCk);
            this.optionsGrp.ForeColor = System.Drawing.Color.White;
            this.optionsGrp.Location = new System.Drawing.Point(14, 75);
            this.optionsGrp.Name = "optionsGrp";
            this.optionsGrp.Size = new System.Drawing.Size(227, 71);
            this.optionsGrp.TabIndex = 3;
            this.optionsGrp.TabStop = false;
            this.optionsGrp.Text = "Find options";
            // 
            // regularExpCk
            // 
            this.regularExpCk.AutoSize = true;
            this.regularExpCk.Location = new System.Drawing.Point(16, 42);
            this.regularExpCk.Name = "regularExpCk";
            this.regularExpCk.Size = new System.Drawing.Size(117, 17);
            this.regularExpCk.TabIndex = 4;
            this.regularExpCk.Text = "Regular Expression";
            this.regularExpCk.UseVisualStyleBackColor = true;
            // 
            // matchCaseCk
            // 
            this.matchCaseCk.AutoSize = true;
            this.matchCaseCk.Location = new System.Drawing.Point(16, 19);
            this.matchCaseCk.Name = "matchCaseCk";
            this.matchCaseCk.Size = new System.Drawing.Size(82, 17);
            this.matchCaseCk.TabIndex = 0;
            this.matchCaseCk.Text = "Match case";
            this.matchCaseCk.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Gray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(12, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Find what:";
            // 
            // findAllBtn
            // 
            this.findAllBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.findAllBtn.AutoSize = true;
            this.findAllBtn.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.findAllBtn.Location = new System.Drawing.Point(160, 171);
            this.findAllBtn.Name = "findAllBtn";
            this.findAllBtn.Size = new System.Drawing.Size(56, 23);
            this.findAllBtn.TabIndex = 5;
            this.findAllBtn.Text = "Find All";
            this.findAllBtn.UseVisualStyleBackColor = true;
            this.findAllBtn.Click += new System.EventHandler(this.findAllBtn_Click);
            // 
            // findNextBtn
            // 
            this.findNextBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.findNextBtn.AutoSize = true;
            this.findNextBtn.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.findNextBtn.Location = new System.Drawing.Point(85, 171);
            this.findNextBtn.Name = "findNextBtn";
            this.findNextBtn.Size = new System.Drawing.Size(69, 23);
            this.findNextBtn.TabIndex = 6;
            this.findNextBtn.Text = "Find Next";
            this.findNextBtn.UseVisualStyleBackColor = true;
            this.findNextBtn.Click += new System.EventHandler(this.findNextBtn_Click);
            // 
            // findFirstBtn
            // 
            this.findFirstBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.findFirstBtn.AutoSize = true;
            this.findFirstBtn.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.findFirstBtn.Location = new System.Drawing.Point(15, 171);
            this.findFirstBtn.Name = "findFirstBtn";
            this.findFirstBtn.Size = new System.Drawing.Size(64, 23);
            this.findFirstBtn.TabIndex = 7;
            this.findFirstBtn.Text = "Find First";
            this.findFirstBtn.UseVisualStyleBackColor = true;
            this.findFirstBtn.Click += new System.EventHandler(this.findFirstBtn_Click);
            // 
            // FindDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(254, 219);
            this.Controls.Add(this.findFirstBtn);
            this.Controls.Add(this.findNextBtn);
            this.Controls.Add(this.findAllBtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.optionsGrp);
            this.Controls.Add(this.whatCombo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(240, 240);
            this.Name = "FindDialog";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "Find - UrlCleaner";
            this.optionsGrp.ResumeLayout(false);
            this.optionsGrp.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox whatCombo;
        private System.Windows.Forms.GroupBox optionsGrp;
        private System.Windows.Forms.CheckBox regularExpCk;
        private System.Windows.Forms.CheckBox matchCaseCk;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button findAllBtn;
        private System.Windows.Forms.Button findNextBtn;
        private System.Windows.Forms.Button findFirstBtn;
    }
}