namespace HastaneRandevuSistemi.Forms
{
    partial class DoktorForm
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
            cmbPoliklinik = new ComboBox();
            dgvDoktorlar = new DataGridView();
            dtpDogumTarihi = new DateTimePicker();
            txtAdSoyad = new TextBox();
            txtTcNo = new TextBox();
            txtTelefon = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            cmbUnvan = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDoktorlar).BeginInit();
            SuspendLayout();
            // 
            // cmbPoliklinik
            // 
            cmbPoliklinik.FormattingEnabled = true;
            cmbPoliklinik.Location = new Point(445, 125);
            cmbPoliklinik.Name = "cmbPoliklinik";
            cmbPoliklinik.Size = new Size(198, 23);
            cmbPoliklinik.TabIndex = 0;
            cmbPoliklinik.SelectedIndexChanged += cmbPoliklinik_SelectedIndexChanged;
            cmbPoliklinik.Enter += cmbPoliklinik_Enter;
            cmbPoliklinik.Leave += cmbPoliklinik_Leave;
            cmbPoliklinik.MouseEnter += cmbPoliklinik_MouseEnter;
            cmbPoliklinik.MouseLeave += cmbPoliklinik_MouseLeave;
            // 
            // dgvDoktorlar
            // 
            dgvDoktorlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoktorlar.Location = new Point(663, 125);
            dgvDoktorlar.Name = "dgvDoktorlar";
            dgvDoktorlar.Size = new Size(709, 395);
            dgvDoktorlar.TabIndex = 1;
            // 
            // dtpDogumTarihi
            // 
            dtpDogumTarihi.Location = new Point(65, 259);
            dtpDogumTarihi.Name = "dtpDogumTarihi";
            dtpDogumTarihi.Size = new Size(198, 23);
            dtpDogumTarihi.TabIndex = 2;
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(65, 125);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(198, 23);
            txtAdSoyad.TabIndex = 3;
            txtAdSoyad.Text = "Ad Soyad";
            // 
            // txtTcNo
            // 
            txtTcNo.Location = new Point(65, 168);
            txtTcNo.Name = "txtTcNo";
            txtTcNo.Size = new Size(198, 23);
            txtTcNo.TabIndex = 4;
            txtTcNo.Text = "TC No";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(65, 214);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(198, 23);
            txtTelefon.TabIndex = 5;
            txtTelefon.Text = "Telefon No";
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(169, 471);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(92, 49);
            btnEkle.TabIndex = 7;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(267, 471);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(83, 49);
            btnGuncelle.TabIndex = 8;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(356, 471);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(83, 49);
            btnSil.TabIndex = 9;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(445, 471);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(88, 49);
            btnTemizle.TabIndex = 10;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // cmbUnvan
            // 
            cmbUnvan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnvan.FormattingEnabled = true;
            cmbUnvan.Location = new Point(445, 259);
            cmbUnvan.Name = "cmbUnvan";
            cmbUnvan.Size = new Size(198, 23);
            cmbUnvan.TabIndex = 11;
            cmbUnvan.SelectedIndexChanged += cmbUnvan_SelectedIndexChanged;
            cmbUnvan.Enter += cmbUnvan_Enter;
            cmbUnvan.Leave += cmbUnvan_Leave;
            cmbUnvan.MouseEnter += cmbUnvan_MouseEnter;
            cmbUnvan.MouseLeave += cmbUnvan_MouseLeave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(375, 129);
            label1.Name = "label1";
            label1.Size = new Size(64, 19);
            label1.TabIndex = 12;
            label1.Text = "Poliklinik:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(383, 263);
            label2.Name = "label2";
            label2.Size = new Size(56, 19);
            label2.TabIndex = 13;
            label2.Text = "Unvan: ";
            // 
            // DoktorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1394, 769);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbUnvan);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(txtTelefon);
            Controls.Add(txtTcNo);
            Controls.Add(txtAdSoyad);
            Controls.Add(dtpDogumTarihi);
            Controls.Add(dgvDoktorlar);
            Controls.Add(cmbPoliklinik);
            Name = "DoktorForm";
            Text = "DoktorForm";
            Load += DoktorForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDoktorlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbPoliklinik;
        private DataGridView dgvDoktorlar;
        private DateTimePicker dtpDogumTarihi;
        private TextBox txtAdSoyad;
        private TextBox txtTcNo;
        private TextBox txtTelefon;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private ComboBox cmbUnvan;
        private Label label1;
        private Label label2;
    }
}