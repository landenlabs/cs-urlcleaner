using System;
using System.Windows.Forms;

namespace UrlCleaner {
	public partial class HelpDlg : Form {
		public HelpDlg() {
			InitializeComponent();
		}

		private void closeBtn_Click(object sender, EventArgs e) {
			this.Close();
		}
	}
}
