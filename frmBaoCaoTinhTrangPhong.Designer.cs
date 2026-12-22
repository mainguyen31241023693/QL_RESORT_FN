namespace QL_RESORT
{
    partial class frmBaoCaoTinhTrangPhong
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
            this.reportViewerTinhTrangPhong = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // reportViewerTinhTrangPhong
            // 
            this.reportViewerTinhTrangPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewerTinhTrangPhong.Location = new System.Drawing.Point(0, 0);
            this.reportViewerTinhTrangPhong.Name = "reportViewerTinhTrangPhong";
            this.reportViewerTinhTrangPhong.ServerReport.BearerToken = null;
            this.reportViewerTinhTrangPhong.Size = new System.Drawing.Size(1297, 738);
            this.reportViewerTinhTrangPhong.TabIndex = 0;
            this.reportViewerTinhTrangPhong.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
            // 
            // frmBaoCaoTinhTrangPhong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1297, 738);
            this.Controls.Add(this.reportViewerTinhTrangPhong);
            this.Name = "frmBaoCaoTinhTrangPhong";
            this.Text = "frmBaoCaoTinhTrangPhong";
            this.Load += new System.EventHandler(this.frmBaoCaoTinhTrangPhong_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewerTinhTrangPhong;
    }
}