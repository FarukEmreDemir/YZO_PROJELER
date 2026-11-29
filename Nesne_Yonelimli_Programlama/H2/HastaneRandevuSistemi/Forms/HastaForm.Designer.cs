namespace HastaneRandevuSistemi.Forms
{
    partial class HastaForm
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
            txtAdSoyad = new TextBox();
            txtTcNo = new TextBox();
            txtTelefon = new TextBox();
            dtpDogumTarihi = new DateTimePicker();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            dgvHastalar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvHastalar).BeginInit();
            SuspendLayout();
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(138, 81);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(152, 23);
            txtAdSoyad.TabIndex = 0;
            txtAdSoyad.Text = "Ad Soyad";
            // 
            // txtTcNo
            // 
            txtTcNo.Location = new Point(138, 134);
            txtTcNo.Name = "txtTcNo";
            txtTcNo.Size = new Size(152, 23);
            txtTcNo.TabIndex = 1;
            txtTcNo.Text = "TC Kimlik No";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(138, 186);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(152, 23);
            txtTelefon.TabIndex = 2;
            txtTelefon.Text = "Telefon No";
            // 
            // dtpDogumTarihi
            // 
            dtpDogumTarihi.Location = new Point(330, 81);
            dtpDogumTarihi.Name = "dtpDogumTarihi";
            dtpDogumTarihi.Size = new Size(237, 23);
            dtpDogumTarihi.TabIndex = 3;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(164, 248);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(95, 38);
            btnEkle.TabIndex = 4;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(164, 304);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(95, 43);
            btnGuncelle.TabIndex = 5;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(164, 364);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(95, 41);
            btnSil.TabIndex = 6;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(164, 422);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(95, 40);
            btnTemizle.TabIndex = 7;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // dgvHastalar
            // 
            dgvHastalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHastalar.Location = new Point(611, 81);
            dgvHastalar.Name = "dgvHastalar";
            dgvHastalar.Size = new Size(613, 496);
            dgvHastalar.TabIndex = 8;
            dgvHastalar.CellClick += dgvHastalar_CellClick;
            // 
            // HastaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1395, 735);
            Controls.Add(dgvHastalar);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(dtpDogumTarihi);
            Controls.Add(txtTelefon);
            Controls.Add(txtTcNo);
            Controls.Add(txtAdSoyad);
            Name = "HastaForm";
            Text = "HastaForm";
            Load += HastaForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHastalar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAdSoyad;
        private TextBox txtTcNo;
        private TextBox txtTelefon;
        private DateTimePicker dtpDogumTarihi;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private DataGridView dgvHastalar;
    }
}