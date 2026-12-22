namespace QL_RESORT
{
    partial class frmXuatPhieuDatPhong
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
            this.reportViewerPhieuDatPhong = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // reportViewerPhieuDatPhong
            // 
            this.reportViewerPhieuDatPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewerPhieuDatPhong.Location = new System.Drawing.Point(15, 15);
            this.reportViewerPhieuDatPhong.Name = "reportViewerPhieuDatPhong";
            this.reportViewerPhieuDatPhong.ServerReport.BearerToken = null;
            this.reportViewerPhieuDatPhong.Size = new System.Drawing.Size(1267, 708);
            this.reportViewerPhieuDatPhong.TabIndex = 0;
            this.reportViewerPhieuDatPhong.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.PageWidth;
            // 
            // frmXuatPhieuDatPhong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1297, 738);
            this.Controls.Add(this.reportViewerPhieuDatPhong);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmXuatPhieuDatPhong";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.Text = "frmXuatPhieuDatPhong";
            this.Load += new System.EventHandler(this.frmXuatPhieuDatPhong_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewerPhieuDatPhong;
    }
}