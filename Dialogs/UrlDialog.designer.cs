namespace UrlCleaner 
{
    partial class UrlDlg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UrlDlg));
            this.closeBtn = new System.Windows.Forms.Button();
            this.title = new System.Windows.Forms.Label();
            this.clearBtn = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.lengthTx = new System.Windows.Forms.TextBox();
            this.saveBtn = new System.Windows.Forms.Button();
            this.urlListView = new System.Windows.Forms.ListView();
            this.colNum = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTag = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colUrl = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.urlText = new System.Windows.Forms.TextBox();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // closeBtn
            // 
            this.closeBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.closeBtn.Location = new System.Drawing.Point(1004, 499);
            this.closeBtn.Name = "closeBtn";
            this.closeBtn.Size = new System.Drawing.Size(75, 23);
            this.closeBtn.TabIndex = 1;
            this.closeBtn.Text = "Close";
            this.closeBtn.UseVisualStyleBackColor = true;
            this.closeBtn.Click += new System.EventHandler(this.closeBtn_Click);
            // 
            // title
            // 
            this.title.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.title.BackColor = System.Drawing.Color.LightGray;
            this.title.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title.Location = new System.Drawing.Point(12, 9);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(1067, 27);
            this.title.TabIndex = 2;
            this.title.Text = "Url Query Commands";
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clearBtn
            // 
            this.clearBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.clearBtn.Location = new System.Drawing.Point(118, 497);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(75, 23);
            this.clearBtn.TabIndex = 3;
            this.clearBtn.Text = "Clear";
            this.toolTip.SetToolTip(this.clearBtn, "Clear Url List");
            this.clearBtn.UseVisualStyleBackColor = true;
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);
            // 
            // lengthTx
            // 
            this.lengthTx.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lengthTx.Location = new System.Drawing.Point(12, 499);
            this.lengthTx.Name = "lengthTx";
            this.lengthTx.ReadOnly = true;
            this.lengthTx.Size = new System.Drawing.Size(100, 20);
            this.lengthTx.TabIndex = 4;
            this.toolTip.SetToolTip(this.lengthTx, "Length of Status Log");
            // 
            // saveBtn
            // 
            this.saveBtn.Location = new System.Drawing.Point(199, 496);
            this.saveBtn.Name = "saveBtn";
            this.saveBtn.Size = new System.Drawing.Size(75, 23);
            this.saveBtn.TabIndex = 8;
            this.saveBtn.Text = "Save";
            this.toolTip.SetToolTip(this.saveBtn, "Save Url List to a File");
            this.saveBtn.UseVisualStyleBackColor = true;
            this.saveBtn.Click += new System.EventHandler(this.saveBtn_Click);
            // 
            // urlListView
            // 
            this.urlListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colNum,
            this.colTag,
            this.colUrl});
            this.urlListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.urlListView.FullRowSelect = true;
            this.urlListView.GridLines = true;
            this.urlListView.Location = new System.Drawing.Point(0, 0);
            this.urlListView.MultiSelect = false;
            this.urlListView.Name = "urlListView";
            this.urlListView.Size = new System.Drawing.Size(1063, 297);
            this.urlListView.TabIndex = 5;
            this.urlListView.UseCompatibleStateImageBehavior = false;
            this.urlListView.View = System.Windows.Forms.View.Details;
            this.urlListView.SelectedIndexChanged += new System.EventHandler(this.urlListView_SelectedIndexChanged);
            this.urlListView.DoubleClick += new System.EventHandler(this.urlListView_DoubleClick);
            // 
            // colNum
            // 
            this.colNum.Text = "#";
            // 
            // colTag
            // 
            this.colTag.Text = "Tag";
            this.colTag.Width = 2;
            // 
            // colUrl
            // 
            this.colUrl.Text = "Url";
            this.colUrl.Width = 2000;
            // 
            // urlText
            // 
            this.urlText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.urlText.Location = new System.Drawing.Point(0, 0);
            this.urlText.Multiline = true;
            this.urlText.Name = "urlText";
            this.urlText.ReadOnly = true;
            this.urlText.Size = new System.Drawing.Size(1063, 139);
            this.urlText.TabIndex = 6;
            this.urlText.DoubleClick += new System.EventHandler(this.urlText_DoubleClick);
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.FileName = "url-list.html";
            this.saveFileDialog.Filter = "Html|*.html|Xml|*.xml|Json|*.json|Text|*.txt";
            this.saveFileDialog.Title = "Save URL List to a File";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(16, 50);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.urlListView);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.urlText);
            this.splitContainer1.Size = new System.Drawing.Size(1063, 440);
            this.splitContainer1.SplitterDistance = 297;
            this.splitContainer1.TabIndex = 9;
            // 
            // UrlDlg
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(60)))), ((int)(((byte)(100)))));
            this.ClientSize = new System.Drawing.Size(1091, 526);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.saveBtn);
            this.Controls.Add(this.lengthTx);
            this.Controls.Add(this.clearBtn);
            this.Controls.Add(this.title);
            this.Controls.Add(this.closeBtn);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "UrlDlg";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.Text = "Url";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button closeBtn;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Button clearBtn;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.TextBox lengthTx;
        private System.Windows.Forms.ListView urlListView;
        private System.Windows.Forms.ColumnHeader colNum;
        private System.Windows.Forms.ColumnHeader colTag;
        private System.Windows.Forms.ColumnHeader colUrl;
        private System.Windows.Forms.TextBox urlText;
        private System.Windows.Forms.Button saveBtn;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.SplitContainer splitContainer1;
    }
}