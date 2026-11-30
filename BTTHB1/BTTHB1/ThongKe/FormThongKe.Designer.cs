namespace HotelManagement.ThongKe
{
    partial class FormThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            pnlTop = new Panel();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            btnXemThongKe = new Button();

            pnlCards = new TableLayoutPanel();
            pnlCardPhong = new Panel();
            picCardPhong = new PictureBox();
            lblCardPhongTitle = new Label();
            lblDoanhThuPhong = new Label();

            pnlCardDichVu = new Panel();
            picCardDichVu = new PictureBox();
            lblCardDichVuTitle = new Label();
            lblDoanhThuDV = new Label();

            pnlCardSoPhong = new Panel();
            picCardSoPhong = new PictureBox();
            lblCardSoPhongTitle = new Label();
            lblSoPhongDat = new Label();

            pnlBody = new TableLayoutPanel();
            pnlLeft = new TableLayoutPanel();
            pnlTop1 = new Panel();
            picTop1 = new PictureBox();
            lblTop1Title = new Label();
            lblTop1Value = new Label();

            pnlTop2 = new Panel();
            picTop2 = new PictureBox();
            lblTop2Title = new Label();
            lblTop2Value = new Label();

            pnlTop3 = new Panel();
            picTop3 = new PictureBox();
            lblTop3Title = new Label();
            lblTop3Value = new Label();

            pnlPieChart = new Panel();

            pnlRight = new TableLayoutPanel();
            pnlBarDoanhThu = new Panel();
            pnlBarSoPhong = new Panel();

            pnlTop.SuspendLayout();
            pnlCards.SuspendLayout();
            pnlCardPhong.SuspendLayout();
            pnlCardDichVu.SuspendLayout();
            pnlCardSoPhong.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlLeft.SuspendLayout();
            pnlTop1.SuspendLayout();
            pnlTop2.SuspendLayout();
            pnlTop3.SuspendLayout();
            pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCardPhong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCardDichVu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCardSoPhong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picTop1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picTop2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picTop3).BeginInit();
            SuspendLayout();

            // pnlTop
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 52;
            pnlTop.Padding = new Padding(12, 10, 12, 6);
            pnlTop.BackColor = Color.FromArgb(245, 247, 250);
            pnlTop.Controls.Add(btnXemThongKe);
            pnlTop.Controls.Add(dtpDenNgay);
            pnlTop.Controls.Add(lblDenNgay);
            pnlTop.Controls.Add(dtpTuNgay);
            pnlTop.Controls.Add(lblTuNgay);

            lblTuNgay.AutoSize = true;
            lblTuNgay.Location = new Point(20, 16);
            lblTuNgay.Font = new Font("Segoe UI", 10F);
            lblTuNgay.Text = "Từ ngày";

            dtpTuNgay.Location = new Point(88, 12);
            dtpTuNgay.Size = new Size(245, 27);
            dtpTuNgay.Font = new Font("Segoe UI", 9.5F);
            dtpTuNgay.Format = DateTimePickerFormat.Long;

            lblDenNgay.AutoSize = true;
            lblDenNgay.Location = new Point(365, 16);
            lblDenNgay.Font = new Font("Segoe UI", 10F);
            lblDenNgay.Text = "Đến ngày";

            dtpDenNgay.Location = new Point(442, 12);
            dtpDenNgay.Size = new Size(245, 27);
            dtpDenNgay.Font = new Font("Segoe UI", 9.5F);
            dtpDenNgay.Format = DateTimePickerFormat.Long;

            btnXemThongKe.Location = new Point(725, 10);
            btnXemThongKe.Size = new Size(145, 32);
            btnXemThongKe.BackColor = Color.FromArgb(215, 232, 247);
            btnXemThongKe.ForeColor = Color.Black;
            btnXemThongKe.FlatStyle = FlatStyle.Flat;
            btnXemThongKe.FlatAppearance.BorderColor = Color.SteelBlue;
            btnXemThongKe.FlatAppearance.BorderSize = 2;
            btnXemThongKe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXemThongKe.Text = "Xem thống kê";
            btnXemThongKe.Click += btnXemThongKe_Click;

            // pnlCards
            pnlCards.Dock = DockStyle.Top;
            pnlCards.Height = 96;
            pnlCards.ColumnCount = 3;
            pnlCards.RowCount = 1;
            pnlCards.Padding = new Padding(12, 4, 12, 4);
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            pnlCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            pnlCards.Controls.Add(pnlCardPhong, 0, 0);
            pnlCards.Controls.Add(pnlCardDichVu, 1, 0);
            pnlCards.Controls.Add(pnlCardSoPhong, 2, 0);

            // Card 1: Doanh thu thuê phòng
            pnlCardPhong.Dock = DockStyle.Fill;
            pnlCardPhong.Margin = new Padding(6);
            pnlCardPhong.BackColor = Color.FromArgb(245, 128, 120);
            pnlCardPhong.Controls.Add(lblDoanhThuPhong);
            pnlCardPhong.Controls.Add(lblCardPhongTitle);
            pnlCardPhong.Controls.Add(picCardPhong);

            picCardPhong.Location = new Point(16, 14);
            picCardPhong.Size = new Size(48, 48);
            picCardPhong.SizeMode = PictureBoxSizeMode.Zoom;
            picCardPhong.Image = Properties.Resources.ThuePhongChart;

            lblCardPhongTitle.AutoSize = true;
            lblCardPhongTitle.Location = new Point(76, 12);
            lblCardPhongTitle.ForeColor = Color.White;
            lblCardPhongTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardPhongTitle.Text = "Doanh thu thuê phòng";

            lblDoanhThuPhong.AutoSize = true;
            lblDoanhThuPhong.Location = new Point(76, 39);
            lblDoanhThuPhong.ForeColor = Color.White;
            lblDoanhThuPhong.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblDoanhThuPhong.Text = "0 VND";

            // Card 2: Doanh thu dịch vụ
            pnlCardDichVu.Dock = DockStyle.Fill;
            pnlCardDichVu.Margin = new Padding(6);
            pnlCardDichVu.BackColor = Color.FromArgb(186, 178, 92);
            pnlCardDichVu.Controls.Add(lblDoanhThuDV);
            pnlCardDichVu.Controls.Add(lblCardDichVuTitle);
            pnlCardDichVu.Controls.Add(picCardDichVu);

            picCardDichVu.Location = new Point(16, 14);
            picCardDichVu.Size = new Size(48, 48);
            picCardDichVu.SizeMode = PictureBoxSizeMode.Zoom;
            picCardDichVu.Image = Properties.Resources.DichVuChart;

            lblCardDichVuTitle.AutoSize = true;
            lblCardDichVuTitle.Location = new Point(76, 12);
            lblCardDichVuTitle.ForeColor = Color.White;
            lblCardDichVuTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardDichVuTitle.Text = "Doanh thu dịch vụ";

            lblDoanhThuDV.AutoSize = true;
            lblDoanhThuDV.Location = new Point(76, 39);
            lblDoanhThuDV.ForeColor = Color.White;
            lblDoanhThuDV.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblDoanhThuDV.Text = "0 VND";

            // Card 3: Số phòng đặt
            pnlCardSoPhong.Dock = DockStyle.Fill;
            pnlCardSoPhong.Margin = new Padding(6);
            pnlCardSoPhong.BackColor = Color.FromArgb(132, 186, 124);
            pnlCardSoPhong.Controls.Add(lblSoPhongDat);
            pnlCardSoPhong.Controls.Add(lblCardSoPhongTitle);
            pnlCardSoPhong.Controls.Add(picCardSoPhong);

            picCardSoPhong.Location = new Point(16, 14);
            picCardSoPhong.Size = new Size(48, 48);
            picCardSoPhong.SizeMode = PictureBoxSizeMode.Zoom;
            picCardSoPhong.Image = Properties.Resources.DatPhongChart;

            lblCardSoPhongTitle.AutoSize = true;
            lblCardSoPhongTitle.Location = new Point(76, 12);
            lblCardSoPhongTitle.ForeColor = Color.White;
            lblCardSoPhongTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCardSoPhongTitle.Text = "Số phòng đặt";

            lblSoPhongDat.AutoSize = true;
            lblSoPhongDat.Location = new Point(76, 39);
            lblSoPhongDat.ForeColor = Color.White;
            lblSoPhongDat.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblSoPhongDat.Text = "0";

            // pnlBody
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.BackColor = Color.FromArgb(245, 247, 250);
            pnlBody.ColumnCount = 2;
            pnlBody.RowCount = 1;
            pnlBody.Padding = new Padding(12, 4, 12, 12);
            pnlBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
            pnlBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
            pnlBody.Controls.Add(pnlLeft, 0, 0);
            pnlBody.Controls.Add(pnlRight, 1, 0);

            // pnlLeft
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Margin = new Padding(6);
            pnlLeft.ColumnCount = 1;
            pnlLeft.RowCount = 4;
            pnlLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            pnlLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            pnlLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            pnlLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlLeft.Controls.Add(pnlTop1, 0, 0);
            pnlLeft.Controls.Add(pnlTop2, 0, 1);
            pnlLeft.Controls.Add(pnlTop3, 0, 2);
            pnlLeft.Controls.Add(pnlPieChart, 0, 3);

            Color mauNenCard = Color.FromArgb(216, 191, 216);
            ConfigureTopCard(pnlTop1, picTop1, lblTop1Title, lblTop1Value, Properties.Resources.top1, "Loại phòng doanh thu cao nhất", mauNenCard);
            ConfigureTopCard(pnlTop2, picTop2, lblTop2Title, lblTop2Value, Properties.Resources.top1, "Loại phòng được đặt nhiều nhất", mauNenCard);
            ConfigureTopCard(pnlTop3, picTop3, lblTop3Title, lblTop3Value, Properties.Resources.top1, "Dịch vụ doanh thu cao nhất", mauNenCard);

            pnlPieChart.Dock = DockStyle.Fill;
            pnlPieChart.Margin = new Padding(0, 6, 0, 0);
            pnlPieChart.BackColor = mauNenCard;
            pnlPieChart.Paint += pnlPieChart_Paint;

            // pnlRight
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Margin = new Padding(6);
            pnlRight.ColumnCount = 1;
            pnlRight.RowCount = 2;
            pnlRight.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRight.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRight.Controls.Add(pnlBarDoanhThu, 0, 0);
            pnlRight.Controls.Add(pnlBarSoPhong, 0, 1);

            pnlBarDoanhThu.Dock = DockStyle.Fill;
            pnlBarDoanhThu.Margin = new Padding(0, 0, 0, 6);
            pnlBarDoanhThu.BackColor = mauNenCard;
            pnlBarDoanhThu.Paint += pnlBarDoanhThu_Paint;

            pnlBarSoPhong.Dock = DockStyle.Fill;
            pnlBarSoPhong.Margin = new Padding(0, 6, 0, 0);
            pnlBarSoPhong.BackColor = mauNenCard;
            pnlBarSoPhong.Paint += pnlBarSoPhong_Paint;

            // FormThongKe
            AutoScaleDimensions = new SizeF(8F, 16F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(996, 700);
            Controls.Add(pnlBody);
            Controls.Add(pnlCards);
            Controls.Add(pnlTop);
            Name = "FormThongKe";
            Text = "Thống kê tình hình kinh doanh";
            Load += FormThongKe_Load;

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlCards.ResumeLayout(false);
            pnlCardPhong.ResumeLayout(false);
            pnlCardPhong.PerformLayout();
            pnlCardDichVu.ResumeLayout(false);
            pnlCardDichVu.PerformLayout();
            pnlCardSoPhong.ResumeLayout(false);
            pnlCardSoPhong.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            pnlTop1.ResumeLayout(false);
            pnlTop1.PerformLayout();
            pnlTop2.ResumeLayout(false);
            pnlTop2.PerformLayout();
            pnlTop3.ResumeLayout(false);
            pnlTop3.PerformLayout();
            pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCardPhong).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCardDichVu).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCardSoPhong).EndInit();
            ((System.ComponentModel.ISupportInitialize)picTop1).EndInit();
            ((System.ComponentModel.ISupportInitialize)picTop2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picTop3).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureTopCard(Panel card, PictureBox pic, Label title, Label val, Image icon, string titleText, Color backColor)
        {
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(0, 0, 0, 8);
            card.BackColor = backColor;

            pic.Location = new Point(14, 12);
            pic.Size = new Size(44, 44);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.Image = icon;

            title.AutoSize = true;
            title.Location = new Point(70, 12);
            title.ForeColor = Color.FromArgb(64, 64, 64);
            title.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            title.Text = titleText;

            val.AutoSize = true;
            val.Location = new Point(70, 35);
            val.ForeColor = Color.DarkBlue;
            val.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            val.Text = "Chưa có dữ liệu";

            card.Controls.Add(val);
            card.Controls.Add(title);
            card.Controls.Add(pic);
        }
        #endregion

        private Panel pnlTop, pnlCardPhong, pnlCardDichVu, pnlCardSoPhong;
        private Panel pnlTop1, pnlTop2, pnlTop3, pnlPieChart, pnlBarDoanhThu, pnlBarSoPhong;
        private TableLayoutPanel pnlCards, pnlBody, pnlLeft, pnlRight;
        private Label lblTuNgay, lblDenNgay, lblCardPhongTitle, lblDoanhThuPhong, lblCardDichVuTitle, lblDoanhThuDV, lblCardSoPhongTitle, lblSoPhongDat;
        private Label lblTop1Title, lblTop1Value, lblTop2Title, lblTop2Value, lblTop3Title, lblTop3Value;
        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private Button btnXemThongKe;
        private PictureBox picCardPhong, picCardDichVu, picCardSoPhong, picTop1, picTop2, picTop3;
    }
}
