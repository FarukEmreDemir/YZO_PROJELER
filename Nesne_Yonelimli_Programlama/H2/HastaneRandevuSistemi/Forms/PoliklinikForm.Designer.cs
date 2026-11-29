namespace HastaneRandevuSistemi.Forms
{
    partial class PoliklinikForm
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
            txtPoliklinikAd = new TextBox();
            txtMuayeneUcreti = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            dgvPoliklinikler = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPoliklinikler).BeginInit();
            SuspendLayout();
            // 
            // txtPoliklinikAd
            // 
            txtPoliklinikAd.Location = new Point(96, 89);
            txtPoliklinikAd.Name = "txtPoliklinikAd";
            txtPoliklinikAd.Size = new Size(196, 23);
            txtPoliklinikAd.TabIndex = 0;
            txtPoliklinikAd.Text = "Poliklinik Adı";
            // 
            // txtMuayeneUcreti
            // 
            txtMuayeneUcreti.Location = new Point(96, 140);
            txtMuayeneUcreti.Name = "txtMuayeneUcreti";
            txtMuayeneUcreti.Size = new Size(196, 23);
            txtMuayeneUcreti.TabIndex = 1;
            txtMuayeneUcreti.Text = "Ücret";
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(152, 190);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(92, 33);
            btnEkle.TabIndex = 2;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(152, 285);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(92, 36);
            btnGuncelle.TabIndex = 3;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(152, 238);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(92, 32);
            btnSil.TabIndex = 4;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(152, 336);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(92, 34);
            btnTemizle.TabIndex = 5;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // dgvPoliklinikler
            // 
            dgvPoliklinikler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPoliklinikler.Location = new Point(342, 89);
            dgvPoliklinikler.Name = "dgvPoliklinikler";
            dgvPoliklinikler.Size = new Size(531, 389);
            dgvPoliklinikler.TabIndex = 6;
            dgvPoliklinikler.CellClick += dgvPoliklinikler_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(298, 148);
            label1.Name = "label1";
            label1.Size = new Size(20, 15);
            label1.TabIndex = 7;
            label1.Text = "TL";
            // 
            // PoliklinikForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 577);
            Controls.Add(label1);
            Controls.Add(dgvPoliklinikler);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(txtMuayeneUcreti);
            Controls.Add(txtPoliklinikAd);
            Name = "PoliklinikForm";
            Text = "PoliklinikForm";
            Load += PoliklinikForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPoliklinikler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPoliklinikAd;
        private TextBox txtMuayeneUcreti;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private DataGridView dgvPoliklinikler;
        private Label label1;
    }
}