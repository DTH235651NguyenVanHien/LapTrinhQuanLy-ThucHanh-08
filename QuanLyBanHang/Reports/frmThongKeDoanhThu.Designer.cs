namespace QuanLyBanHang.Reports
{
    partial class frmThongKeDoanhThu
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
            reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            panel1 = new Panel();
            dtpDenNgay = new DateTimePicker();
            dtpTuNgay = new DateTimePicker();
            btnHIenThiTatCa = new Button();
            btnLocKetQua = new Button();
            label2 = new Label();
            Tu = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // reportViewer
            // 
            reportViewer.Dock = DockStyle.Fill;
            reportViewer.Location = new Point(0, 0);
            reportViewer.Name = "reportViewer";
            reportViewer.ServerReport.BearerToken = null;
            reportViewer.Size = new Size(1538, 587);
            reportViewer.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(dtpDenNgay);
            panel1.Controls.Add(dtpTuNgay);
            panel1.Controls.Add(btnHIenThiTatCa);
            panel1.Controls.Add(btnLocKetQua);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(Tu);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1538, 106);
            panel1.TabIndex = 1;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Location = new Point(743, 33);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(400, 39);
            dtpDenNgay.TabIndex = 5;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Location = new Point(158, 33);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(400, 39);
            dtpTuNgay.TabIndex = 4;
            // 
            // btnHIenThiTatCa
            // 
            btnHIenThiTatCa.Location = new Point(1361, 33);
            btnHIenThiTatCa.Name = "btnHIenThiTatCa";
            btnHIenThiTatCa.Size = new Size(150, 46);
            btnHIenThiTatCa.TabIndex = 3;
            btnHIenThiTatCa.Text = "Hiển thị tất cả";
            btnHIenThiTatCa.UseVisualStyleBackColor = true;
            btnHIenThiTatCa.Click += btnHIenThiTatCa_Click;
            // 
            // btnLocKetQua
            // 
            btnLocKetQua.Location = new Point(1177, 33);
            btnLocKetQua.Name = "btnLocKetQua";
            btnLocKetQua.Size = new Size(150, 46);
            btnLocKetQua.TabIndex = 2;
            btnLocKetQua.Text = "Lọc kết quả";
            btnLocKetQua.UseVisualStyleBackColor = true;
            btnLocKetQua.Click += btnLocKetQua_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(592, 33);
            label2.Name = "label2";
            label2.Size = new Size(117, 32);
            label2.TabIndex = 1;
            label2.Text = "Đến ngày";
            // 
            // Tu
            // 
            Tu.AutoSize = true;
            Tu.Location = new Point(24, 33);
            Tu.Name = "Tu";
            Tu.Size = new Size(100, 32);
            Tu.TabIndex = 0;
            Tu.Text = "Từ ngày";
            // 
            // frmThongKeDoanhThu
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1538, 587);
            Controls.Add(panel1);
            Controls.Add(reportViewer);
            Name = "frmThongKeDoanhThu";
            Text = "frmThongKeDoanhThu";
            Load += frmThongKeDoanhThu_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
        private Panel panel1;
        private DateTimePicker dtpDenNgay;
        private DateTimePicker dtpTuNgay;
        private Button btnHIenThiTatCa;
        private Button btnLocKetQua;
        private Label label2;
        private Label Tu;
    }
}