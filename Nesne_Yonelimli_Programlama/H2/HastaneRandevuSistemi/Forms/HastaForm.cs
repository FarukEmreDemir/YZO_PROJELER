using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HastaneRandevuSistemi.Data;
using HastaneRandevuSistemi.Models;
using Microsoft.Data.SqlClient;

namespace HastaneRandevuSistemi.Forms
{
    public partial class HastaForm : Form
    {
        private const string PlaceholderAdSoyad = "Ad Soyad";
        private const string PlaceholderTcNo = "TC Kimlik No";
        private const string PlaceholderTelefon = "Telefon No";

        private readonly VeriTabani _veriTabani = new VeriTabani();
        private int _seciliKisiId = 0;

        public HastaForm()
        {
            InitializeComponent();
            GirisKurallariniAyarla();
            this.Shown += (_, _) =>
            {
                AlanlariTemizle();
                SecimiTemizle();
            };
        }

        private void HastaForm_Load(object sender, EventArgs e)
        {
            dtpDogumTarihi.ShowCheckBox = true;
            dtpDogumTarihi.Checked = false;
            HastalariListele();
            AlanlariTemizle();
            SecimiTemizle();
        }

        private void GirisKurallariniAyarla()
        {
            txtTcNo.MaxLength = 11;
            txtTelefon.MaxLength = 11;

            txtAdSoyad.Enter += (_, _) => PlaceholderSil(txtAdSoyad, PlaceholderAdSoyad);
            txtAdSoyad.Leave += (_, _) => PlaceholderGeriGetir(txtAdSoyad, PlaceholderAdSoyad);
            txtAdSoyad.KeyPress += SadeceHarfVeBosluk_KeyPress;
            txtAdSoyad.TextChanged += SadeceHarfVeBosluk_TextChanged;

            txtTcNo.Enter += (_, _) => PlaceholderSil(txtTcNo, PlaceholderTcNo);
            txtTcNo.Leave += (_, _) => PlaceholderGeriGetir(txtTcNo, PlaceholderTcNo);
            txtTcNo.KeyPress += SadeceRakam_KeyPress;
            txtTcNo.TextChanged += SadeceRakam_TextChanged;

            txtTelefon.Enter += (_, _) => PlaceholderSil(txtTelefon, PlaceholderTelefon);
            txtTelefon.Leave += (_, _) => PlaceholderGeriGetir(txtTelefon, PlaceholderTelefon);
            txtTelefon.KeyPress += SadeceRakam_KeyPress;
            txtTelefon.TextChanged += SadeceRakam_TextChanged;
        }

        private void SecimiTemizle()
        {
            this.ActiveControl = null;

            void TemizleGrid()
            {
                if (dgvHastalar.IsDisposed)
                    return;

                dgvHastalar.ClearSelection();
                dgvHastalar.CurrentCell = null;
            }

            TemizleGrid();
            if (this.IsHandleCreated)
            {
                this.BeginInvoke(TemizleGrid);
            }
        }

        private void PlaceholderSil(TextBox kutu, string placeholder)
        {
            if (kutu.ForeColor == Color.Gray || kutu.Text == placeholder)
            {
                kutu.ForeColor = SystemColors.WindowText;
                kutu.Text = string.Empty;
            }
        }

        private void PlaceholderGeriGetir(TextBox kutu, string placeholder)
        {
            if (string.IsNullOrWhiteSpace(kutu.Text))
            {
                PlaceholderAyarla(kutu, placeholder);
            }
        }

        private void PlaceholderAyarla(TextBox kutu, string placeholder)
        {
            kutu.ForeColor = Color.Gray;
            kutu.Text = placeholder;
            kutu.Refresh();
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

        private string DegerAl(TextBox kutu, string placeholder)
        {
            if (kutu.ForeColor == Color.Gray || kutu.Text == placeholder)
                return string.Empty;

            return kutu.Text.Trim();
        }

        private void SadeceHarfVeBosluk_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void SadeceHarfVeBosluk_TextChanged(object? sender, EventArgs e)
        {
            if (sender is not TextBox kutu || kutu.ForeColor == Color.Gray)
                return;

            if (kutu.Text.Any(char.IsDigit))
            {
                int konum = kutu.SelectionStart;
                kutu.Text = new string(kutu.Text.Where(c => !char.IsDigit(c)).ToArray());
                kutu.SelectionStart = Math.Min(konum, kutu.Text.Length);
            }
        }

        private void SadeceRakam_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void SadeceRakam_TextChanged(object? sender, EventArgs e)
        {
            if (sender is not TextBox kutu || kutu.ForeColor == Color.Gray)
                return;

            if (kutu.Text.Any(c => !char.IsDigit(c)))
            {
                int konum = kutu.SelectionStart;
                kutu.Text = new string(kutu.Text.Where(char.IsDigit).ToArray());
                kutu.SelectionStart = Math.Min(konum, kutu.Text.Length);
            }
        }

        private void HastalariListele()
        {
            string sql = @"
                SELECT KisiId, AdSoyad, TcNo, Telefon, DogumTarihi
                FROM Kisiler
                WHERE KisiTuru = 'Hasta'
                ORDER BY KisiId DESC;";

            DataTable dt = _veriTabani.ExecuteQuery(sql);
            dgvHastalar.DataSource = dt;

            dgvHastalar.ReadOnly = true;
            dgvHastalar.AllowUserToAddRows = false;
            dgvHastalar.AllowUserToDeleteRows = false;
            dgvHastalar.MultiSelect = false;
            dgvHastalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (dgvHastalar.Columns["KisiId"] != null)
            {
                dgvHastalar.Columns["KisiId"].HeaderText = "ID";
                dgvHastalar.Columns["KisiId"].Width = 60;
            }

            if (dgvHastalar.Columns["AdSoyad"] != null)
                dgvHastalar.Columns["AdSoyad"].HeaderText = "Ad Soyad";

            if (dgvHastalar.Columns["TcNo"] != null)
                dgvHastalar.Columns["TcNo"].HeaderText = "TC Kimlik No";

            if (dgvHastalar.Columns["Telefon"] != null)
                dgvHastalar.Columns["Telefon"].HeaderText = "Telefon";

            if (dgvHastalar.Columns["DogumTarihi"] != null)
            {
                dgvHastalar.Columns["DogumTarihi"].HeaderText = "Doğum Tarihi";
                dgvHastalar.Columns["DogumTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }

            SecimiTemizle();
        }

        private Hasta HastaNesnesiOlustur()
        {
            if (!dtpDogumTarihi.Checked)
                throw new ArgumentException("Lütfen doğum tarihini seçin.");

            string adSoyad = DegerAl(txtAdSoyad, PlaceholderAdSoyad);
            string tcNo = DegerAl(txtTcNo, PlaceholderTcNo);
            string telefon = DegerAl(txtTelefon, PlaceholderTelefon);
            DateTime? dogumTarihi = dtpDogumTarihi.Value.Date;

            return new Hasta(adSoyad, tcNo, dogumTarihi, telefon);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Hasta yeniHasta = HastaNesnesiOlustur();

                string sql = @"
                    INSERT INTO Kisiler (AdSoyad, TcNo, Telefon, DogumTarihi, KisiTuru)
                    VALUES (@AdSoyad, @TcNo, @Telefon, @DogumTarihi, @KisiTuru);";

                SqlParameter[] parametreler =
                {
                    new SqlParameter("@AdSoyad", yeniHasta.AdSoyad),
                    new SqlParameter("@TcNo", yeniHasta.TcNo),
                    new SqlParameter("@Telefon", string.IsNullOrWhiteSpace(yeniHasta.Telefon) ? DBNull.Value : yeniHasta.Telefon),
                    new SqlParameter("@DogumTarihi", yeniHasta.DogumTarihi.HasValue ? yeniHasta.DogumTarihi.Value : DBNull.Value),
                    new SqlParameter("@KisiTuru", yeniHasta.KisiTuru)
                };

                _veriTabani.ExecuteNonQuery(sql, parametreler);
                MessageBox.Show("Hasta kaydı başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                HastalariListele();
                AlanlariTemizle();
                SecimiTemizle();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Doğrulama Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Bu TC Kimlik Numarası ile kayıtlı bir kişi zaten mevcut.", "Tekrarlanan Kayıt",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (_seciliKisiId <= 0)
            {
                MessageBox.Show("Lütfen listeden güncellenecek bir hasta seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Hasta guncelHasta = HastaNesnesiOlustur();

                string sql = @"
                    UPDATE Kisiler
                    SET AdSoyad = @AdSoyad,
                        TcNo = @TcNo,
                        Telefon = @Telefon,
                        DogumTarihi = @DogumTarihi
                    WHERE KisiId = @KisiId AND KisiTuru = 'Hasta';";

                SqlParameter[] parametreler =
                {
                    new SqlParameter("@AdSoyad", guncelHasta.AdSoyad),
                    new SqlParameter("@TcNo", guncelHasta.TcNo),
                    new SqlParameter("@Telefon", string.IsNullOrWhiteSpace(guncelHasta.Telefon) ? DBNull.Value : guncelHasta.Telefon),
                    new SqlParameter("@DogumTarihi", guncelHasta.DogumTarihi.HasValue ? guncelHasta.DogumTarihi.Value : DBNull.Value),
                    new SqlParameter("@KisiId", _seciliKisiId)
                };

                _veriTabani.ExecuteNonQuery(sql, parametreler);
                MessageBox.Show("Hasta bilgileri güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                HastalariListele();
                AlanlariTemizle();
                SecimiTemizle();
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
            if (_seciliKisiId <= 0)
            {
                MessageBox.Show("Lütfen listeden silinecek bir hasta seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili hasta kaydını silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                string sql = "DELETE FROM Kisiler WHERE KisiId = @KisiId AND KisiTuru = 'Hasta';";
                SqlParameter[] parametreler =
                {
                    new SqlParameter("@KisiId", _seciliKisiId)
                };

                _veriTabani.ExecuteNonQuery(sql, parametreler);
                MessageBox.Show("Hasta kaydı silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                HastalariListele();
                AlanlariTemizle();
                SecimiTemizle();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Bu hastaya ait randevu kayıtları bulunduğu için silinemez.",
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
            SecimiTemizle();
        }

        private void dgvHastalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvHastalar.Rows[e.RowIndex];

            if (satir.Cells["KisiId"].Value != null &&
                int.TryParse(satir.Cells["KisiId"].Value.ToString(), out int id))
            {
                _seciliKisiId = id;
            }

            DegerAta(txtAdSoyad, satir.Cells["AdSoyad"].Value?.ToString() ?? string.Empty, PlaceholderAdSoyad);
            DegerAta(txtTcNo, satir.Cells["TcNo"].Value?.ToString() ?? string.Empty, PlaceholderTcNo);
            DegerAta(txtTelefon, satir.Cells["Telefon"].Value?.ToString() ?? string.Empty, PlaceholderTelefon);

            if (satir.Cells["DogumTarihi"].Value != null &&
                satir.Cells["DogumTarihi"].Value != DBNull.Value &&
                DateTime.TryParse(satir.Cells["DogumTarihi"].Value.ToString(), out DateTime dt))
            {
                dtpDogumTarihi.Checked = true;
                dtpDogumTarihi.Value = dt;
            }
            else
            {
                dtpDogumTarihi.Checked = false;
            }
        }

        private void AlanlariTemizle()
        {
            _seciliKisiId = 0;
            this.ActiveControl = null;
            PlaceholderAyarla(txtAdSoyad, PlaceholderAdSoyad);
            PlaceholderAyarla(txtTcNo, PlaceholderTcNo);
            PlaceholderAyarla(txtTelefon, PlaceholderTelefon);
            dtpDogumTarihi.Checked = false;
        }
    }
}