using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using HastaneRandevuSistemi.Data;
using HastaneRandevuSistemi.Models;
using Microsoft.Data.SqlClient;

namespace HastaneRandevuSistemi.Forms
{
    public partial class PoliklinikForm : Form
    {
        private const string PlaceholderAd = "Poliklinik Adı";
        private const string PlaceholderUcret = "Ücret";

        private readonly VeriTabani _veriTabani = new VeriTabani();
        private int _seciliPoliklinikId = 0;

        public PoliklinikForm()
        {
            InitializeComponent();
            PlaceholderOlaylariniBagla();
            this.Shown += (_, _) =>
            {
                if (txtPoliklinikAd.ForeColor == Color.Gray && string.IsNullOrEmpty(txtPoliklinikAd.Text))
                    PlaceholderAyarla(txtPoliklinikAd, PlaceholderAd);

                if (txtMuayeneUcreti.ForeColor == Color.Gray && string.IsNullOrEmpty(txtMuayeneUcreti.Text))
                    PlaceholderAyarla(txtMuayeneUcreti, PlaceholderUcret);

                dgvPoliklinikler.ClearSelection();
                this.ActiveControl = dgvPoliklinikler;
            };
        }

        private void PoliklinikForm_Load(object sender, EventArgs e)
        {
            PoliklinikleriListele();
            AlanlariTemizle();
            dgvPoliklinikler.ClearSelection();
            this.ActiveControl = dgvPoliklinikler;
        }

        private void PlaceholderOlaylariniBagla()
        {
            txtPoliklinikAd.Enter += TxtPoliklinikAd_Enter;
            txtPoliklinikAd.Leave += TxtPoliklinikAd_Leave;
            txtPoliklinikAd.KeyPress += TxtPoliklinikAd_KeyPress;
            txtPoliklinikAd.TextChanged += TxtPoliklinikAd_TextChanged;

            txtMuayeneUcreti.Enter += TxtMuayeneUcreti_Enter;
            txtMuayeneUcreti.Leave += TxtMuayeneUcreti_Leave;
        }

        private void TxtPoliklinikAd_Enter(object? sender, EventArgs e)
        {
            if (txtPoliklinikAd.Text == PlaceholderAd && txtPoliklinikAd.ForeColor == Color.Gray)
            {
                txtPoliklinikAd.Text = string.Empty;
                txtPoliklinikAd.ForeColor = SystemColors.WindowText;
            }
        }

        private void TxtPoliklinikAd_Leave(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPoliklinikAd.Text))
            {
                PlaceholderAyarla(txtPoliklinikAd, PlaceholderAd);
            }
        }

        private void TxtPoliklinikAd_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void TxtPoliklinikAd_TextChanged(object? sender, EventArgs e)
        {
            if (txtPoliklinikAd.ForeColor == Color.Gray)
                return;

            if (txtPoliklinikAd.Text.Any(char.IsDigit))
            {
                int imlecKonumu = txtPoliklinikAd.SelectionStart;
                string sadeceHarf = new string(txtPoliklinikAd.Text.Where(c => !char.IsDigit(c)).ToArray());
                txtPoliklinikAd.Text = sadeceHarf;
                txtPoliklinikAd.SelectionStart = Math.Min(imlecKonumu, txtPoliklinikAd.Text.Length);
            }
        }

        private void TxtMuayeneUcreti_Enter(object? sender, EventArgs e)
        {
            if (txtMuayeneUcreti.Text == PlaceholderUcret && txtMuayeneUcreti.ForeColor == Color.Gray)
            {
                txtMuayeneUcreti.Text = string.Empty;
                txtMuayeneUcreti.ForeColor = SystemColors.WindowText;
            }
        }

        private void TxtMuayeneUcreti_Leave(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMuayeneUcreti.Text))
            {
                PlaceholderAyarla(txtMuayeneUcreti, PlaceholderUcret);
            }
        }

        private void PlaceholderAyarla(TextBox kutu, string placeholder)
        {
            kutu.Text = placeholder;
            kutu.ForeColor = Color.Gray;
        }

        private void DegerAta(TextBox kutu, string deger, string placeholder)
        {
            if (string.IsNullOrWhiteSpace(deger))
            {
                PlaceholderAyarla(kutu, placeholder);
            }
            else
            {
                kutu.ForeColor = SystemColors.WindowText;
                kutu.Text = deger;
            }
        }

        private string PoliklinikAdiniAl()
        {
            if (txtPoliklinikAd.ForeColor == Color.Gray || txtPoliklinikAd.Text == PlaceholderAd)
                return string.Empty;

            return txtPoliklinikAd.Text.Trim();
        }

        private bool UcretDegeriAl(out decimal ucret)
        {
            string hamMetin = (txtMuayeneUcreti.ForeColor == Color.Gray || txtMuayeneUcreti.Text == PlaceholderUcret)
                ? string.Empty
                : txtMuayeneUcreti.Text.Trim();

            if (string.IsNullOrWhiteSpace(hamMetin))
            {
                ucret = 0;
                MessageBox.Show("Lütfen muayene ücretini girin.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            hamMetin = hamMetin
                .Replace("TL", "", StringComparison.OrdinalIgnoreCase)
                .Replace("₺", "")
                .Trim()
                .Replace(',', '.');

            if (decimal.TryParse(hamMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out ucret))
            {
                return true;
            }

            ucret = 0;
            MessageBox.Show("Lütfen geçerli bir sayısal muayene ücreti girin.", "Geçersiz Giriş",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void PoliklinikleriListele()
        {
            string sql = @"
                SELECT PoliklinikId, Ad AS PoliklinikAdi, MuayeneUcreti
                FROM Poliklinikler
                ORDER BY PoliklinikId DESC;";

            DataTable dt = _veriTabani.ExecuteQuery(sql);
            dgvPoliklinikler.DataSource = dt;
            dgvPoliklinikler.ReadOnly = true;
            dgvPoliklinikler.AllowUserToAddRows = false;
            dgvPoliklinikler.AllowUserToDeleteRows = false;

            if (dgvPoliklinikler.Columns["PoliklinikId"] != null)
            {
                dgvPoliklinikler.Columns["PoliklinikId"].HeaderText = "ID";
                dgvPoliklinikler.Columns["PoliklinikId"].Width = 60;
            }

            if (dgvPoliklinikler.Columns["PoliklinikAdi"] != null)
            {
                dgvPoliklinikler.Columns["PoliklinikAdi"].HeaderText = "Poliklinik Adı";
            }

            if (dgvPoliklinikler.Columns["MuayeneUcreti"] != null)
            {
                dgvPoliklinikler.Columns["MuayeneUcreti"].HeaderText = "Muayene Ücreti (TL)";
                dgvPoliklinikler.Columns["MuayeneUcreti"].DefaultCellStyle.Format = "N2";
            }

            dgvPoliklinikler.ClearSelection();
            if (dgvPoliklinikler.CurrentCell != null)
                dgvPoliklinikler.CurrentCell = null;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string ad = PoliklinikAdiniAl();
            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Poliklinik adı boş olamaz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!UcretDegeriAl(out decimal ucret))
                return;

            try
            {
                Poliklinik yeniPoliklinik = new Poliklinik(ad, ucret);

                string sql = @"
                    INSERT INTO Poliklinikler (Ad, MuayeneUcreti)
                    VALUES (@Ad, @MuayeneUcreti);";

                SqlParameter[] parametreler =
                {
                    new SqlParameter("@Ad", yeniPoliklinik.Ad),
                    new SqlParameter("@MuayeneUcreti", yeniPoliklinik.MuayeneUcreti)
                };

                _veriTabani.ExecuteNonQuery(sql, parametreler);
                MessageBox.Show("Poliklinik başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                PoliklinikleriListele();
                AlanlariTemizle();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Bu poliklinik adı zaten kayıtlı.", "Tekrarlanan Kayıt",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliPoliklinikId <= 0)
            {
                MessageBox.Show("Lütfen listeden güncellenecek bir poliklinik seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ad = PoliklinikAdiniAl();
            if (string.IsNullOrWhiteSpace(ad))
            {
                MessageBox.Show("Poliklinik adı boş olamaz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!UcretDegeriAl(out decimal ucret))
                return;

            try
            {
                Poliklinik guncelPoliklinik = new Poliklinik(ad, ucret);

                string sql = @"
                    UPDATE Poliklinikler
                    SET Ad = @Ad, MuayeneUcreti = @MuayeneUcreti
                    WHERE PoliklinikId = @PoliklinikId;";

                SqlParameter[] parametreler =
                {
                    new SqlParameter("@Ad", guncelPoliklinik.Ad),
                    new SqlParameter("@MuayeneUcreti", guncelPoliklinik.MuayeneUcreti),
                    new SqlParameter("@PoliklinikId", _seciliPoliklinikId)
                };

                _veriTabani.ExecuteNonQuery(sql, parametreler);
                MessageBox.Show("Poliklinik bilgileri güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                PoliklinikleriListele();
                AlanlariTemizle();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliPoliklinikId <= 0)
            {
                MessageBox.Show("Lütfen listeden silinecek bir poliklinik seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili polikliniği silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                string sql = "DELETE FROM Poliklinikler WHERE PoliklinikId = @PoliklinikId;";
                SqlParameter[] parametreler =
                {
                    new SqlParameter("@PoliklinikId", _seciliPoliklinikId)
                };

                _veriTabani.ExecuteNonQuery(sql, parametreler);
                MessageBox.Show("Poliklinik silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                PoliklinikleriListele();
                AlanlariTemizle();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Bu polikliniğe bağlı doktor veya randevu kayıtları bulunduğu için silinemez.",
                    "İlişkili Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();
            dgvPoliklinikler.ClearSelection();
            this.ActiveControl = dgvPoliklinikler;
        }

        private void dgvPoliklinikler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvPoliklinikler.Rows[e.RowIndex];

            if (satir.Cells["PoliklinikId"].Value != null &&
                int.TryParse(satir.Cells["PoliklinikId"].Value.ToString(), out int id))
            {
                _seciliPoliklinikId = id;
            }

            DegerAta(txtPoliklinikAd, satir.Cells["PoliklinikAdi"].Value?.ToString() ?? string.Empty, PlaceholderAd);
            DegerAta(txtMuayeneUcreti, satir.Cells["MuayeneUcreti"].Value?.ToString() ?? string.Empty, PlaceholderUcret);
        }

        private void AlanlariTemizle()
        {
            _seciliPoliklinikId = 0;
            PlaceholderAyarla(txtPoliklinikAd, PlaceholderAd);
            PlaceholderAyarla(txtMuayeneUcreti, PlaceholderUcret);
        }
    }
}