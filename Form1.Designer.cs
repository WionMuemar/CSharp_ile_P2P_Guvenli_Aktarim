namespace P2P_Guvenli_Aktarim
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnBaslat = new System.Windows.Forms.Button();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.lblDurum = new System.Windows.Forms.Label();
            this.btnBaglan = new System.Windows.Forms.Button();
            this.btnGonder = new System.Windows.Forms.Button();
            this.txtMesaj = new System.Windows.Forms.TextBox();
            this.lstMesajlar = new System.Windows.Forms.ListBox();
            this.picEkran = new System.Windows.Forms.PictureBox();
            this.btnEkranPaylas = new System.Windows.Forms.Button();
            this.btnDurdur = new System.Windows.Forms.Button();
            this.btnKapat = new System.Windows.Forms.Button();
            this.btnSesBaslat = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.btnDosyaSec = new System.Windows.Forms.Button();
            this.DevamEt = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picEkran)).BeginInit();
            this.SuspendLayout();
            // 
            // btnBaslat
            // 
            this.btnBaslat.Location = new System.Drawing.Point(24, 640);
            this.btnBaslat.Name = "btnBaslat";
            this.btnBaslat.Size = new System.Drawing.Size(75, 23);
            this.btnBaslat.TabIndex = 0;
            this.btnBaslat.Text = "Yayını Başlat";
            this.btnBaslat.UseVisualStyleBackColor = true;
            this.btnBaslat.Click += new System.EventHandler(this.btnBaslat_Click);
            // 
            // txtIP
            // 
            this.txtIP.Location = new System.Drawing.Point(12, 698);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(100, 20);
            this.txtIP.TabIndex = 1;
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.Location = new System.Drawing.Point(48, 624);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(35, 13);
            this.lblDurum.TabIndex = 2;
            this.lblDurum.Text = "label1";
            // 
            // btnBaglan
            // 
            this.btnBaglan.Location = new System.Drawing.Point(24, 669);
            this.btnBaglan.Name = "btnBaglan";
            this.btnBaglan.Size = new System.Drawing.Size(75, 23);
            this.btnBaglan.TabIndex = 3;
            this.btnBaglan.Text = "Bağlan";
            this.btnBaglan.UseVisualStyleBackColor = true;
            this.btnBaglan.Click += new System.EventHandler(this.btnBaglan_Click);
            // 
            // btnGonder
            // 
            this.btnGonder.Location = new System.Drawing.Point(939, 581);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(75, 23);
            this.btnGonder.TabIndex = 4;
            this.btnGonder.Text = "Gönder";
            this.btnGonder.UseVisualStyleBackColor = true;
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // txtMesaj
            // 
            this.txtMesaj.Location = new System.Drawing.Point(823, 555);
            this.txtMesaj.Name = "txtMesaj";
            this.txtMesaj.Size = new System.Drawing.Size(236, 20);
            this.txtMesaj.TabIndex = 5;
            // 
            // lstMesajlar
            // 
            this.lstMesajlar.FormattingEnabled = true;
            this.lstMesajlar.Location = new System.Drawing.Point(823, 12);
            this.lstMesajlar.Name = "lstMesajlar";
            this.lstMesajlar.Size = new System.Drawing.Size(236, 537);
            this.lstMesajlar.TabIndex = 6;
            // 
            // picEkran
            // 
            this.picEkran.BackColor = System.Drawing.SystemColors.Desktop;
            this.picEkran.Location = new System.Drawing.Point(24, 12);
            this.picEkran.Name = "picEkran";
            this.picEkran.Size = new System.Drawing.Size(734, 546);
            this.picEkran.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picEkran.TabIndex = 7;
            this.picEkran.TabStop = false;
            this.picEkran.Click += new System.EventHandler(this.picEkran_Click);
            // 
            // btnEkranPaylas
            // 
            this.btnEkranPaylas.Location = new System.Drawing.Point(24, 564);
            this.btnEkranPaylas.Name = "btnEkranPaylas";
            this.btnEkranPaylas.Size = new System.Drawing.Size(97, 48);
            this.btnEkranPaylas.TabIndex = 8;
            this.btnEkranPaylas.Text = "EkranPaylaş";
            this.btnEkranPaylas.UseVisualStyleBackColor = true;
            this.btnEkranPaylas.Click += new System.EventHandler(this.btnEkranPaylas_Click);
            // 
            // btnDurdur
            // 
            this.btnDurdur.Location = new System.Drawing.Point(105, 640);
            this.btnDurdur.Name = "btnDurdur";
            this.btnDurdur.Size = new System.Drawing.Size(75, 23);
            this.btnDurdur.TabIndex = 9;
            this.btnDurdur.Text = "Durdur";
            this.btnDurdur.UseVisualStyleBackColor = true;
            this.btnDurdur.Click += new System.EventHandler(this.btnDurdur_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.Location = new System.Drawing.Point(105, 669);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(75, 23);
            this.btnKapat.TabIndex = 11;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // btnSesBaslat
            // 
            this.btnSesBaslat.Location = new System.Drawing.Point(858, 581);
            this.btnSesBaslat.Name = "btnSesBaslat";
            this.btnSesBaslat.Size = new System.Drawing.Size(75, 23);
            this.btnSesBaslat.TabIndex = 12;
            this.btnSesBaslat.Text = "Ses Başlat";
            this.btnSesBaslat.UseVisualStyleBackColor = true;
            this.btnSesBaslat.Click += new System.EventHandler(this.btnSesBaslat_Click);
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(485, 610);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(574, 118);
            this.txtLog.TabIndex = 13;
            this.txtLog.TextChanged += new System.EventHandler(this.txtLog_TextChanged);
            // 
            // btnDosyaSec
            // 
            this.btnDosyaSec.Location = new System.Drawing.Point(127, 577);
            this.btnDosyaSec.Name = "btnDosyaSec";
            this.btnDosyaSec.Size = new System.Drawing.Size(75, 23);
            this.btnDosyaSec.TabIndex = 14;
            this.btnDosyaSec.Text = "Dosya Seç";
            this.btnDosyaSec.UseVisualStyleBackColor = true;
            this.btnDosyaSec.Click += new System.EventHandler(this.btnDosyaSec_Click);
            // 
            // DevamEt
            // 
            this.DevamEt.Location = new System.Drawing.Point(186, 655);
            this.DevamEt.Name = "DevamEt";
            this.DevamEt.Size = new System.Drawing.Size(75, 23);
            this.DevamEt.TabIndex = 15;
            this.DevamEt.Text = "Devam Et";
            this.DevamEt.UseVisualStyleBackColor = true;
            this.DevamEt.Click += new System.EventHandler(this.DevamEt_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1071, 732);
            this.Controls.Add(this.DevamEt);
            this.Controls.Add(this.btnDosyaSec);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.btnSesBaslat);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.btnDurdur);
            this.Controls.Add(this.btnEkranPaylas);
            this.Controls.Add(this.picEkran);
            this.Controls.Add(this.lstMesajlar);
            this.Controls.Add(this.txtMesaj);
            this.Controls.Add(this.btnGonder);
            this.Controls.Add(this.btnBaglan);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.txtIP);
            this.Controls.Add(this.btnBaslat);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picEkran)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBaslat;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Button btnBaglan;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.TextBox txtMesaj;
        private System.Windows.Forms.ListBox lstMesajlar;
        private System.Windows.Forms.PictureBox picEkran;
        private System.Windows.Forms.Button btnEkranPaylas;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Button btnSesBaslat;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Button btnDosyaSec;
        private System.Windows.Forms.Button DevamEt;
    }
}

