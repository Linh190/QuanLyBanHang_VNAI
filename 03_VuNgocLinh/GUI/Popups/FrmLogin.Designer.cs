namespace _02_VuNgocLinh.GUI.Popups
{
    partial class FrmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            this.pnlRight = new System.Windows.Forms.Panel();
            this.btnThoat = new System.Windows.Forms.Button();
            this.pnlCard = new _02_VuNgocLinh.GUI.Popups.RoundedPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.tabLoai = new _02_VuNgocLinh.GUI.Popups.SegmentedTabs();
            this.lblUserCap = new System.Windows.Forms.Label();
            this.txtUsername = new _02_VuNgocLinh.GUI.Popups.IconTextBox();
            this.lblPassCap = new System.Windows.Forms.Label();
            this.txtPassword = new _02_VuNgocLinh.GUI.Popups.IconTextBox();
            this.lblNotification = new System.Windows.Forms.Label();
            this.chkSave = new System.Windows.Forms.CheckBox();
            this.lnkQuenMatKhau = new System.Windows.Forms.LinkLabel();
            this.btnLogin = new _02_VuNgocLinh.GUI.Popups.RoundedButton();
            this.lblNote = new _02_VuNgocLinh.GUI.Popups.GlyphLabel();
            this.lnkHuongDan = new _02_VuNgocLinh.GUI.Popups.GlyphLabel();
            this.pnlBrand = new _02_VuNgocLinh.GUI.Popups.BrandPanel();
            this.pnlRight.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.pnlRight.Controls.Add(this.btnThoat);
            this.pnlRight.Controls.Add(this.pnlCard);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(620, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(460, 660);
            this.pnlRight.TabIndex = 0;
            // 
            // btnThoat
            // 
            this.btnThoat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThoat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.btnThoat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThoat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnThoat.FlatAppearance.BorderSize = 0;
            this.btnThoat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(213)))), ((int)(((byte)(219)))));
            this.btnThoat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.btnThoat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.btnThoat.Location = new System.Drawing.Point(414, 12);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(36, 36);
            this.btnThoat.TabIndex = 20;
            this.btnThoat.TabStop = false;
            this.btnThoat.Text = "×";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblSubtitle);
            this.pnlCard.Controls.Add(this.tabLoai);
            this.pnlCard.Controls.Add(this.lblUserCap);
            this.pnlCard.Controls.Add(this.txtUsername);
            this.pnlCard.Controls.Add(this.lblPassCap);
            this.pnlCard.Controls.Add(this.txtPassword);
            this.pnlCard.Controls.Add(this.lblNotification);
            this.pnlCard.Controls.Add(this.chkSave);
            this.pnlCard.Controls.Add(this.lnkQuenMatKhau);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Controls.Add(this.lnkHuongDan);
            this.pnlCard.Controls.Add(this.lblNote);
            this.pnlCard.Location = new System.Drawing.Point(20, 55);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(420, 572);
            this.pnlCard.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(24)))), ((int)(((byte)(39)))));
            this.lblTitle.Location = new System.Drawing.Point(38, 40);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(344, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Đăng nhập";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.White;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblSubtitle.Location = new System.Drawing.Point(38, 82);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(344, 22);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Chào mừng bạn quay trở lại";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabLoai
            // 
            this.tabLoai.Location = new System.Drawing.Point(38, 120);
            this.tabLoai.Name = "tabLoai";
            this.tabLoai.Size = new System.Drawing.Size(344, 44);
            this.tabLoai.TabIndex = 0;
            // 
            // lblUserCap
            // 
            this.lblUserCap.BackColor = System.Drawing.Color.White;
            this.lblUserCap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblUserCap.Location = new System.Drawing.Point(38, 184);
            this.lblUserCap.Name = "lblUserCap";
            this.lblUserCap.Size = new System.Drawing.Size(344, 20);
            this.lblUserCap.TabIndex = 3;
            this.lblUserCap.Text = "Tên đăng nhập";
            // 
            // txtUsername
            // 
            this.txtUsername.Icon = _02_VuNgocLinh.GUI.Popups.LoginIcon.User;
            this.txtUsername.Location = new System.Drawing.Point(38, 206);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderText = "Tên đăng nhập";
            this.txtUsername.Size = new System.Drawing.Size(344, 46);
            this.txtUsername.TabIndex = 1;
            // 
            // lblPassCap
            // 
            this.lblPassCap.BackColor = System.Drawing.Color.White;
            this.lblPassCap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPassCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.lblPassCap.Location = new System.Drawing.Point(38, 266);
            this.lblPassCap.Name = "lblPassCap";
            this.lblPassCap.Size = new System.Drawing.Size(344, 20);
            this.lblPassCap.TabIndex = 5;
            this.lblPassCap.Text = "Mật khẩu";
            // 
            // txtPassword
            // 
            this.txtPassword.Icon = _02_VuNgocLinh.GUI.Popups.LoginIcon.Lock;
            this.txtPassword.IsPassword = true;
            this.txtPassword.Location = new System.Drawing.Point(38, 288);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderText = "Mật khẩu";
            this.txtPassword.Size = new System.Drawing.Size(344, 46);
            this.txtPassword.TabIndex = 2;
            // 
            // lblNotification
            // 
            this.lblNotification.BackColor = System.Drawing.Color.White;
            this.lblNotification.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNotification.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblNotification.Location = new System.Drawing.Point(38, 342);
            this.lblNotification.Name = "lblNotification";
            this.lblNotification.Size = new System.Drawing.Size(344, 34);
            this.lblNotification.TabIndex = 7;
            this.lblNotification.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkSave
            // 
            this.chkSave.AutoSize = true;
            this.chkSave.BackColor = System.Drawing.Color.White;
            this.chkSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkSave.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.chkSave.Location = new System.Drawing.Point(38, 382);
            this.chkSave.Name = "chkSave";
            this.chkSave.Size = new System.Drawing.Size(164, 19);
            this.chkSave.TabIndex = 3;
            this.chkSave.Text = "Ghi nhớ tên đăng nhập";
            this.chkSave.UseVisualStyleBackColor = false;
            // 
            // lnkQuenMatKhau
            // 
            this.lnkQuenMatKhau.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(48)))), ((int)(((byte)(163)))));
            this.lnkQuenMatKhau.BackColor = System.Drawing.Color.White;
            this.lnkQuenMatKhau.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkQuenMatKhau.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkQuenMatKhau.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lnkQuenMatKhau.Location = new System.Drawing.Point(252, 381);
            this.lnkQuenMatKhau.Name = "lnkQuenMatKhau";
            this.lnkQuenMatKhau.Size = new System.Drawing.Size(130, 20);
            this.lnkQuenMatKhau.TabIndex = 4;
            this.lnkQuenMatKhau.TabStop = true;
            this.lnkQuenMatKhau.Text = "Quên mật khẩu?";
            this.lnkQuenMatKhau.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lnkQuenMatKhau.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkQuenMatKhau_LinkClicked);
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(38, 414);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(344, 48);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "Đăng nhập";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblNote
            // 
            this.lblNote.BackColor = System.Drawing.Color.White;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblNote.Glyph = _02_VuNgocLinh.GUI.Popups.LoginGlyph.Shield;
            this.lblNote.GlyphColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblNote.Location = new System.Drawing.Point(38, 482);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(344, 22);
            this.lblNote.TabIndex = 12;
            this.lblNote.Text = "Dành cho nhân viên, khách hàng và quản trị viên VNAI";
            // 
            // lnkHuongDan
            // 
            this.lnkHuongDan.BackColor = System.Drawing.Color.White;
            this.lnkHuongDan.Clickable = true;
            this.lnkHuongDan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lnkHuongDan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lnkHuongDan.Glyph = _02_VuNgocLinh.GUI.Popups.LoginGlyph.Book;
            this.lnkHuongDan.GlyphColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(70)))), ((int)(((byte)(229)))));
            this.lnkHuongDan.Location = new System.Drawing.Point(38, 510);
            this.lnkHuongDan.Name = "lnkHuongDan";
            this.lnkHuongDan.Size = new System.Drawing.Size(344, 24);
            this.lnkHuongDan.TabIndex = 13;
            this.lnkHuongDan.Text = "Hướng dẫn sử dụng";
            this.lnkHuongDan.Click += new System.EventHandler(this.lnkHuongDan_Click);
            // 
            // pnlBrand
            // 
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(620, 660);
            this.pnlBrand.TabIndex = 1;
            this.pnlBrand.TabStop = false;
            // 
            // FrmLogin
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.CancelButton = this.btnThoat;
            this.ClientSize = new System.Drawing.Size(1080, 660);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlBrand);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập - VNAI";
            this.Load += new System.EventHandler(this.FrmLogin_Load);
            this.pnlRight.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlRight;
        private BrandPanel pnlBrand;
        private RoundedPanel pnlCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private SegmentedTabs tabLoai;
        private System.Windows.Forms.Label lblUserCap;
        private IconTextBox txtUsername;
        private System.Windows.Forms.Label lblPassCap;
        private IconTextBox txtPassword;
        private System.Windows.Forms.Label lblNotification;
        private System.Windows.Forms.CheckBox chkSave;
        private System.Windows.Forms.LinkLabel lnkQuenMatKhau;
        private RoundedButton btnLogin;
        private GlyphLabel lblNote;
        private GlyphLabel lnkHuongDan;
        private System.Windows.Forms.Button btnThoat;
    }
}
