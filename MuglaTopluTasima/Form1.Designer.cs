namespace MuglaTopluTasima
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlUst = new Panel();
            lblBaslik = new Label();
            grpYeniArac = new GroupBox();
            btnEkle = new Button();
            numKapasite = new NumericUpDown();
            lblKapasite = new Label();
            txtHat = new TextBox();
            lblHat = new Label();
            cmbAracTuru = new ComboBox();
            lblAracTuru = new Label();
            grpFilo = new GroupBox();
            dgvFilo = new DataGridView();
            grpOperasyon = new GroupBox();
            lstLog = new ListBox();
            lblLogBaslik = new Label();
            lblGelir = new Label();
            btnBakim = new Button();
            btnUcret = new Button();
            btnIndir = new Button();
            btnYolcuAl = new Button();
            prgDoluluk = new ProgressBar();
            lblDoluluk = new Label();
            pnlUst.SuspendLayout();
            grpYeniArac.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numKapasite).BeginInit();
            grpFilo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFilo).BeginInit();
            grpOperasyon.SuspendLayout();
            SuspendLayout();
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.MidnightBlue;
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1112, 56);
            pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(18, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(517, 28);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Muğla Büyükşehir Belediyesi - Toplu Taşıma Yönetimi";
            // 
            // grpYeniArac
            // 
            grpYeniArac.BackColor = Color.White;
            grpYeniArac.Controls.Add(btnEkle);
            grpYeniArac.Controls.Add(numKapasite);
            grpYeniArac.Controls.Add(lblKapasite);
            grpYeniArac.Controls.Add(txtHat);
            grpYeniArac.Controls.Add(lblHat);
            grpYeniArac.Controls.Add(cmbAracTuru);
            grpYeniArac.Controls.Add(lblAracTuru);
            grpYeniArac.Location = new Point(14, 70);
            grpYeniArac.Name = "grpYeniArac";
            grpYeniArac.Size = new Size(240, 456);
            grpYeniArac.TabIndex = 1;
            grpYeniArac.TabStop = false;
            grpYeniArac.Text = "Yeni Araç Tanımla";
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.MidnightBlue;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(16, 240);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(208, 38);
            btnEkle.TabIndex = 6;
            btnEkle.Text = "Filoya Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            // 
            // numKapasite
            // 
            numKapasite.Location = new Point(16, 190);
            numKapasite.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            numKapasite.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            numKapasite.Name = "numKapasite";
            numKapasite.Size = new Size(208, 25);
            numKapasite.TabIndex = 5;
            numKapasite.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // lblKapasite
            // 
            lblKapasite.AutoSize = true;
            lblKapasite.Location = new Point(16, 168);
            lblKapasite.Name = "lblKapasite";
            lblKapasite.Size = new Size(108, 19);
            lblKapasite.TabIndex = 4;
            lblKapasite.Text = "Yolcu Kapasitesi:";
            // 
            // txtHat
            // 
            txtHat.Location = new Point(16, 124);
            txtHat.Name = "txtHat";
            txtHat.Size = new Size(208, 25);
            txtHat.TabIndex = 3;
            // 
            // lblHat
            // 
            lblHat.AutoSize = true;
            lblHat.Location = new Point(16, 102);
            lblHat.Name = "lblHat";
            lblHat.Size = new Size(106, 19);
            lblHat.TabIndex = 2;
            lblHat.Text = "Hat / Güzergah:";
            // 
            // cmbAracTuru
            // 
            cmbAracTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAracTuru.FormattingEnabled = true;
            cmbAracTuru.Location = new Point(16, 58);
            cmbAracTuru.Name = "cmbAracTuru";
            cmbAracTuru.Size = new Size(208, 25);
            cmbAracTuru.TabIndex = 1;
            cmbAracTuru.SelectedIndexChanged += cmbAracTuru_SelectedIndexChanged;
            // 
            // lblAracTuru
            // 
            lblAracTuru.AutoSize = true;
            lblAracTuru.Location = new Point(16, 36);
            lblAracTuru.Name = "lblAracTuru";
            lblAracTuru.Size = new Size(71, 19);
            lblAracTuru.TabIndex = 0;
            lblAracTuru.Text = "Araç Türü:";
            // 
            // grpFilo
            // 
            grpFilo.BackColor = Color.White;
            grpFilo.Controls.Add(dgvFilo);
            grpFilo.Location = new Point(268, 70);
            grpFilo.Name = "grpFilo";
            grpFilo.Size = new Size(448, 456);
            grpFilo.TabIndex = 2;
            grpFilo.TabStop = false;
            grpFilo.Text = "Aktif Filo Durumu";
            // 
            // dgvFilo
            // 
            dgvFilo.AllowUserToAddRows = false;
            dgvFilo.AllowUserToDeleteRows = false;
            dgvFilo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFilo.BackgroundColor = Color.White;
            dgvFilo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFilo.Location = new Point(12, 28);
            dgvFilo.MultiSelect = false;
            dgvFilo.Name = "dgvFilo";
            dgvFilo.ReadOnly = true;
            dgvFilo.RowHeadersVisible = false;
            dgvFilo.RowHeadersWidth = 45;
            dgvFilo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFilo.Size = new Size(424, 414);
            dgvFilo.TabIndex = 0;
            // 
            // grpOperasyon
            // 
            grpOperasyon.BackColor = Color.White;
            grpOperasyon.Controls.Add(lstLog);
            grpOperasyon.Controls.Add(lblLogBaslik);
            grpOperasyon.Controls.Add(lblGelir);
            grpOperasyon.Controls.Add(btnBakim);
            grpOperasyon.Controls.Add(btnUcret);
            grpOperasyon.Controls.Add(btnIndir);
            grpOperasyon.Controls.Add(btnYolcuAl);
            grpOperasyon.Controls.Add(prgDoluluk);
            grpOperasyon.Controls.Add(lblDoluluk);
            grpOperasyon.Location = new Point(730, 70);
            grpOperasyon.Name = "grpOperasyon";
            grpOperasyon.Size = new Size(290, 456);
            grpOperasyon.TabIndex = 3;
            grpOperasyon.TabStop = false;
            grpOperasyon.Text = "Canlı Operasyon";
            // 
            // lstLog
            // 
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(15, 248);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(260, 191);
            lstLog.TabIndex = 8;
            // 
            // lblLogBaslik
            // 
            lblLogBaslik.AutoSize = true;
            lblLogBaslik.Location = new Point(15, 226);
            lblLogBaslik.Name = "lblLogBaslik";
            lblLogBaslik.Size = new Size(106, 19);
            lblLogBaslik.TabIndex = 7;
            lblLogBaslik.Text = "Canlı Akış (Log):";
            // 
            // lblGelir
            // 
            lblGelir.AutoSize = true;
            lblGelir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGelir.ForeColor = Color.MidnightBlue;
            lblGelir.Location = new Point(15, 192);
            lblGelir.Name = "lblGelir";
            lblGelir.Size = new Size(155, 23);
            lblGelir.TabIndex = 6;
            lblGelir.Text = "Günlük Gelir: 0 TL";
            // 
            // btnBakim
            // 
            btnBakim.BackColor = Color.WhiteSmoke;
            btnBakim.FlatStyle = FlatStyle.Flat;
            btnBakim.Location = new Point(150, 138);
            btnBakim.Name = "btnBakim";
            btnBakim.Size = new Size(125, 36);
            btnBakim.TabIndex = 5;
            btnBakim.Text = "Bakıma Al";
            btnBakim.UseVisualStyleBackColor = false;
            // 
            // btnUcret
            // 
            btnUcret.BackColor = Color.WhiteSmoke;
            btnUcret.FlatStyle = FlatStyle.Flat;
            btnUcret.Location = new Point(15, 138);
            btnUcret.Name = "btnUcret";
            btnUcret.Size = new Size(125, 36);
            btnUcret.TabIndex = 4;
            btnUcret.Text = "Ücret Tahsil Et";
            btnUcret.UseVisualStyleBackColor = false;
            // 
            // btnIndir
            // 
            btnIndir.BackColor = Color.WhiteSmoke;
            btnIndir.FlatStyle = FlatStyle.Flat;
            btnIndir.Location = new Point(150, 92);
            btnIndir.Name = "btnIndir";
            btnIndir.Size = new Size(125, 36);
            btnIndir.TabIndex = 3;
            btnIndir.Text = "Yolcu İndir";
            btnIndir.UseVisualStyleBackColor = false;
            // 
            // btnYolcuAl
            // 
            btnYolcuAl.BackColor = Color.WhiteSmoke;
            btnYolcuAl.FlatStyle = FlatStyle.Flat;
            btnYolcuAl.Location = new Point(15, 92);
            btnYolcuAl.Name = "btnYolcuAl";
            btnYolcuAl.Size = new Size(125, 36);
            btnYolcuAl.TabIndex = 2;
            btnYolcuAl.Text = "Yolcu Al";
            btnYolcuAl.UseVisualStyleBackColor = false;
            // 
            // prgDoluluk
            // 
            prgDoluluk.Location = new Point(15, 54);
            prgDoluluk.Name = "prgDoluluk";
            prgDoluluk.Size = new Size(260, 22);
            prgDoluluk.TabIndex = 1;
            // 
            // lblDoluluk
            // 
            lblDoluluk.AutoSize = true;
            lblDoluluk.Location = new Point(15, 32);
            lblDoluluk.Name = "lblDoluluk";
            lblDoluluk.Size = new Size(146, 19);
            lblDoluluk.TabIndex = 0;
            lblDoluluk.Text = "Seçili Araç Doluluk: %0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1112, 558);
            Controls.Add(grpOperasyon);
            Controls.Add(grpFilo);
            Controls.Add(grpYeniArac);
            Controls.Add(pnlUst);
            Font = new Font("Segoe UI", 9F);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Muğla Büyükşehir Belediyesi - Toplu Taşıma";
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            grpYeniArac.ResumeLayout(false);
            grpYeniArac.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numKapasite).EndInit();
            grpFilo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFilo).EndInit();
            grpOperasyon.ResumeLayout(false);
            grpOperasyon.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.GroupBox grpYeniArac;
        private System.Windows.Forms.Label lblAracTuru;
        private System.Windows.Forms.ComboBox cmbAracTuru;
        private System.Windows.Forms.Label lblHat;
        private System.Windows.Forms.TextBox txtHat;
        private System.Windows.Forms.Label lblKapasite;
        private System.Windows.Forms.NumericUpDown numKapasite;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.GroupBox grpFilo;
        private System.Windows.Forms.DataGridView dgvFilo;
        private System.Windows.Forms.GroupBox grpOperasyon;
        private System.Windows.Forms.Label lblDoluluk;
        private System.Windows.Forms.ProgressBar prgDoluluk;
        private System.Windows.Forms.Button btnYolcuAl;
        private System.Windows.Forms.Button btnIndir;
        private System.Windows.Forms.Button btnUcret;
        private System.Windows.Forms.Button btnBakim;
        private System.Windows.Forms.Label lblGelir;
        private System.Windows.Forms.Label lblLogBaslik;
        private System.Windows.Forms.ListBox lstLog;
    }
}