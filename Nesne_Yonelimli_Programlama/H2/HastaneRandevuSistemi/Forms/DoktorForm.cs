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
    public partial class DoktorForm : Form
    {
        private const string PlaceholderAdSoyad = "Ad Soyad";
        private const string PlaceholderTcNo = "TC Kimlik No";
        private const string PlaceholderTelefon = "Telefon No";

        private readonly VeriTabani _veriTabani = new VeriTabani();
        private int _seciliKisiId = 0;

        public DoktorForm()
        {
            InitializeComponent();
            GirisKurallariniAyarla();
            this.Shown += (_, _) =>
            {
                AlanlariTemizle();
                SecimiTemizle();
            };
        }

        private void DoktorForm_Load(object sender, EventArgs e)
        {
            dtpDogumTarihi.ShowCheckBox = true;
            dtpDogumTarihi.Checked = false;

            UnvanlariYukle();
            PoliklinikleriYukle();
            DoktorlariListele();
            AlanlariTemizle();
            SecimiTemizle();
        }

        private void UnvanlariYukle()
        {
            cmbUnvan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnvan.Items.Clear();
            cmbUnvan.Items.AddRange(new object[]
            {
                "Pratisyen Dr.",
                "Uzm. Dr.",
                "Op. Dr.",
                "Dr. Öğr. Üyesi",
                "Doç. Dr.",
                "Prof. Dr."
            });
            cmbUnvan.SelectedIndex = -1;
        }

        private void PoliklinikleriYukle()
        {
            cmbPoliklinik.DropDownStyle = ComboBoxStyle.DropDownList;

            string sql = "SELECT PoliklinikId, Ad FROM Poliklinikler ORDER BY Ad ASC;";
            DataTable dt = _veriTabani.ExecuteQuery(sql);

            cmbPoliklinik.DataSource = null;
            cmbPoliklinik.DisplayMember = "Ad";
            cmbPoliklinik.ValueMember = "PoliklinikId";
            cmbPoliklinik.DataSource = dt;
            cmbPoliklinik.SelectedIndex = -1;
        }

        private void GirisKurallariniAyarla()
        {
            txtTcNo.MaxLength = 11;
            txtTelefon.MaxLength = 11;

            dgvDoktorlar.CellClick -= dgvDoktorlar_CellClick;
            dgvDoktorlar.CellClick += dgvDoktorlar_CellClick;

            dgvDoktorlar.CellContentClick -= dgvDoktorlar_CellContentClick;
            dgvDoktorlar.CellContentClick += dgvDoktorlar_CellContentClick;

            dgvDoktorlar.RowHeaderMouseClick -= dgvDoktorlar_RowHeaderMouseClick;
            dgvDoktorlar.RowHeaderMouseClick += dgvDoktorlar_RowHeaderMouseClick;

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
                if (dgvDoktorlar.IsDisposed)
                    return;

                dgvDoktorlar.ClearSelection();
                dgvDoktorlar.CurrentCell = null;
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
                kutu.Text = deger.Trim();
            }
        }

        private string HucreDegeriAl(DataGridViewRow satir, params string[] olasiKolonAdlari)
        {
            foreach (string kolonAdi in olasiKolonAdlari)
            {
                DataGridViewColumn? kolon = dgvDoktorlar.Columns
                    .Cast<DataGridViewColumn>()
                    .FirstOrDefault(c => string.Equals(c.Name, kolonAdi, StringComparison.OrdinalIgnoreCase)
                                      || string.Equals(c.DataPropertyName, kolonAdi, StringComparison.OrdinalIgnoreCase));

                if (kolon != null)
                {
                    object? deger = satir.Cells[kolon.Index].Value;
                    if (deger != null && deger != DBNull.Value)
                    {
                        return deger.ToString()?.Trim() ?? string.Empty;
                    }
                }
            }

            return string.Empty;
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
                kutu.Text = new string(kutu.Text.Where(c => !char.IsDigit(c)).ToArray());
                kutu.SelectionStart = Math.Min(konum, kutu.Text.Length);
            }
        }

        private void DoktorlariListele()
        {
            string sql = @"
                SELECT
                    k.KisiId,
                    k.AdSoyad,
                    k.TcNo,
                    k.Telefon,
                    k.DogumTarihi,
                    d.Unvan,
                    d.PoliklinikId,
                    p.Ad AS PoliklinikAdi
                FROM Doktorlar d
                INNER JOIN Kisiler k ON d.KisiId = k.KisiId
                INNER JOIN Poliklinikler p ON d.PoliklinikId = p.PoliklinikId
                WHERE k.KisiTuru = 'Doktor'
                ORDER BY k.KisiId DESC;";

            DataTable dt = _veriTabani.ExecuteQuery(sql);
            dgvDoktorlar.DataSource = dt;

            dgvDoktorlar.ReadOnly = true;
            dgvDoktorlar.AllowUserToAddRows = false;
            dgvDoktorlar.AllowUserToDeleteRows = false;
            dgvDoktorlar.MultiSelect = false;
            dgvDoktorlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (dgvDoktorlar.Columns["KisiId"] != null)
            {
                dgvDoktorlar.Columns["KisiId"].HeaderText = "ID";
                dgvDoktorlar.Columns["KisiId"].Width = 60;
            }

            if (dgvDoktorlar.Columns["AdSoyad"] != null)
                dgvDoktorlar.Columns["AdSoyad"].HeaderText = "Ad Soyad";

            if (dgvDoktorlar.Columns["TcNo"] != null)
                dgvDoktorlar.Columns["TcNo"].HeaderText = "TC Kimlik No";

            if (dgvDoktorlar.Columns["Telefon"] != null)
                dgvDoktorlar.Columns["Telefon"].HeaderText = "Telefon";

            if (dgvDoktorlar.Columns["DogumTarihi"] != null)
            {
                dgvDoktorlar.Columns["DogumTarihi"].HeaderText = "Doğum Tarihi";
                dgvDoktorlar.Columns["DogumTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }

            if (dgvDoktorlar.Columns["Unvan"] != null)
                dgvDoktorlar.Columns["Unvan"].HeaderText = "Ünvan";

            if (dgvDoktorlar.Columns["PoliklinikAdi"] != null)
                dgvDoktorlar.Columns["PoliklinikAdi"].HeaderText = "Poliklinik";

            if (dgvDoktorlar.Columns["PoliklinikId"] != null)
                dgvDoktorlar.Columns["PoliklinikId"].Visible = false;

            SecimiTemizle();
        }

        private Doktor DoktorNesnesiOlustur()
        {
            string adSoyad = DegerAl(txtAdSoyad, PlaceholderAdSoyad);
            string tcNo = DegerAl(txtTcNo, PlaceholderTcNo);
            string telefon = DegerAl(txtTelefon, PlaceholderTelefon);

            if (!dtpDogumTarihi.Checked)
                throw new ArgumentException("Lütfen doğum tarihini seçin.");

            if (cmbUnvan.SelectedIndex < 0 || cmbUnvan.SelectedItem == null)
                throw new ArgumentException("Lütfen listeden bir ünvan seçin.");

            if (cmbPoliklinik.SelectedIndex < 0 || cmbPoliklinik.SelectedValue == null ||
                !int.TryParse(cmbPoliklinik.SelectedValue.ToString(), out int poliklinikId) || poliklinikId <= 0)
            {
                throw new ArgumentException("Lütfen listeden bir poliklinik seçin.");
            }

            if (tcNo.Length != 11 || !tcNo.All(char.IsDigit))
                throw new ArgumentException("TC Kimlik Numarası 11 haneli ve yalnızca rakamlardan oluşmalıdır.");

            if (telefon.Length != 11 || !telefon.All(char.IsDigit))
                throw new ArgumentException("Telefon numarası 11 haneli ve yalnızca rakamlardan oluşmalıdır (örn. 05551234567).");

            string unvan = cmbUnvan.SelectedItem.ToString() ?? string.Empty;
            DateTime? dogumTarihi = dtpDogumTarihi.Value.Date;

            return new Doktor(adSoyad, tcNo, telefon, dogumTarihi, poliklinikId, unvan);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Doktor yeniDoktor = DoktorNesnesiOlustur();

                string kisiSql = @"
                    INSERT INTO Kisiler (AdSoyad, TcNo, Telefon, DogumTarihi, KisiTuru)
                    VALUES (@AdSoyad, @TcNo, @Telefon, @DogumTarihi, 'Doktor');
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                SqlParameter[] kisiParametreler =
                {
                    new SqlParameter("@AdSoyad", yeniDoktor.AdSoyad),
                    new SqlParameter("@TcNo", yeniDoktor.TcNo),
                    new SqlParameter("@Telefon", yeniDoktor.Telefon),
                    new SqlParameter("@DogumTarihi", yeniDoktor.DogumTarihi.HasValue ? yeniDoktor.DogumTarihi.Value : DBNull.Value)
                };

                object? yeniIdObj = _veriTabani.ExecuteScalar(kisiSql, kisiParametreler);
                int yeniKisiId = Convert.ToInt32(yeniIdObj);

                string doktorSql = @"
                    INSERT INTO Doktorlar (KisiId, Unvan, PoliklinikId)
                    VALUES (@KisiId, @Unvan, @PoliklinikId);";

                SqlParameter[] doktorParametreler =
                {
                    new SqlParameter("@KisiId", yeniKisiId),
                    new SqlParameter("@Unvan", yeniDoktor.Unvan),
                    new SqlParameter("@PoliklinikId", yeniDoktor.PoliklinikId)
                };

                _veriTabani.ExecuteNonQuery(doktorSql, doktorParametreler);

                MessageBox.Show("Doktor kaydı başarıyla eklendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DoktorlariListele();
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
                MessageBox.Show("Lütfen listeden güncellenecek bir doktor seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Doktor guncelDoktor = DoktorNesnesiOlustur();

                string kisiSql = @"
                    UPDATE Kisiler
                    SET AdSoyad = @AdSoyad,
                        TcNo = @TcNo,
                        Telefon = @Telefon,
                        DogumTarihi = @DogumTarihi
                    WHERE KisiId = @KisiId AND KisiTuru = 'Doktor';";

                SqlParameter[] kisiParametreler =
                {
                    new SqlParameter("@AdSoyad", guncelDoktor.AdSoyad),
                    new SqlParameter("@TcNo", guncelDoktor.TcNo),
                    new SqlParameter("@Telefon", guncelDoktor.Telefon),
                    new SqlParameter("@DogumTarihi", guncelDoktor.DogumTarihi.HasValue ? guncelDoktor.DogumTarihi.Value : DBNull.Value),
                    new SqlParameter("@KisiId", _seciliKisiId)
                };

                _veriTabani.ExecuteNonQuery(kisiSql, kisiParametreler);

                string doktorSql = @"
                    UPDATE Doktorlar
                    SET Unvan = @Unvan,
                        PoliklinikId = @PoliklinikId
                    WHERE KisiId = @KisiId;";

                SqlParameter[] doktorParametreler =
                {
                    new SqlParameter("@Unvan", guncelDoktor.Unvan),
                    new SqlParameter("@PoliklinikId", guncelDoktor.PoliklinikId),
                    new SqlParameter("@KisiId", _seciliKisiId)
                };

                _veriTabani.ExecuteNonQuery(doktorSql, doktorParametreler);

                MessageBox.Show("Doktor bilgileri güncellendi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DoktorlariListele();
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
                MessageBox.Show("Lütfen listeden silinecek bir doktor seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili doktor kaydını silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                string doktorSilSql = "DELETE FROM Doktorlar WHERE KisiId = @KisiId;";
                _veriTabani.ExecuteNonQuery(doktorSilSql, new[] { new SqlParameter("@KisiId", _seciliKisiId) });

                string kisiSilSql = "DELETE FROM Kisiler WHERE KisiId = @KisiId AND KisiTuru = 'Doktor';";
                _veriTabani.ExecuteNonQuery(kisiSilSql, new[] { new SqlParameter("@KisiId", _seciliKisiId) });

                MessageBox.Show("Doktor kaydı silindi.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DoktorlariListele();
                AlanlariTemizle();
                SecimiTemizle();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Bu doktora ait randevu kayıtları bulunduğu için silinemez.",
                    "İlişkili Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label1_Click(object? sender, EventArgs e) { }
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();
            SecimiTemizle();
        }

        private void dgvDoktorlar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SatirBilgileriniYukle(e.RowIndex);
        }

        private void dgvDoktorlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            SatirBilgileriniYukle(e.RowIndex);
        }

        private void dgvDoktorlar_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            SatirBilgileriniYukle(e.RowIndex);
        }

        private void SatirBilgileriniYukle(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvDoktorlar.Rows.Count)
                return;

            DataGridViewRow satir = dgvDoktorlar.Rows[rowIndex];

            string idMetni = HucreDegeriAl(satir, "KisiId", "Id", "DoktorId");
            if (int.TryParse(idMetni, out int id))
            {
                _seciliKisiId = id;
            }

            DegerAta(txtAdSoyad, HucreDegeriAl(satir, "AdSoyad", "Ad Soyad"), PlaceholderAdSoyad);
            DegerAta(txtTcNo, HucreDegeriAl(satir, "TcNo", "TCNo", "TCKimlikNo", "TcKimlikNo", "TC Kimlik No"), PlaceholderTcNo);
            DegerAta(txtTelefon, HucreDegeriAl(satir, "Telefon", "TelefonNo", "Tel", "TelNo"), PlaceholderTelefon);

            string unvan = HucreDegeriAl(satir, "Unvan", "Ünvan");
            object? eslesenUnvan = cmbUnvan.Items
                .Cast<object>()
                .FirstOrDefault(x => string.Equals(x?.ToString()?.Trim(), unvan, StringComparison.OrdinalIgnoreCase));
            cmbUnvan.SelectedItem = eslesenUnvan;

            string polIdMetni = HucreDegeriAl(satir, "PoliklinikId");
            if (int.TryParse(polIdMetni, out int polId) && cmbPoliklinik.DataSource is DataTable dtPol)
            {
                for (int i = 0; i < dtPol.Rows.Count; i++)
                {
                    if (dtPol.Rows[i]["PoliklinikId"] != DBNull.Value &&
                        Convert.ToInt32(dtPol.Rows[i]["PoliklinikId"]) == polId)
                    {
                        cmbPoliklinik.SelectedIndex = i;
                        break;
                    }
                }
            }

            string dogumMetni = HucreDegeriAl(satir, "DogumTarihi", "Doğum Tarihi");
            if (!string.IsNullOrWhiteSpace(dogumMetni) && DateTime.TryParse(dogumMetni, out DateTime dt))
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

            cmbUnvan.SelectedIndex = -1;
            cmbPoliklinik.SelectedIndex = -1;
            dtpDogumTarihi.Checked = false;
        }

        private void cmbUnvan_Enter(object? sender, EventArgs e) { }
        private void cmbUnvan_Leave(object? sender, EventArgs e) { }
        private void cmbUnvan_MouseEnter(object? sender, EventArgs e) { }
        private void cmbUnvan_MouseLeave(object? sender, EventArgs e) { }
        private void cmbUnvan_SelectedIndexChanged(object? sender, EventArgs e) { }

        private void cmbPoliklinik_Enter(object? sender, EventArgs e) { }
        private void cmbPoliklinik_Leave(object? sender, EventArgs e) { }
        private void cmbPoliklinik_MouseEnter(object? sender, EventArgs e) { }
        private void cmbPoliklinik_MouseLeave(object? sender, EventArgs e) { }
        private void cmbPoliklinik_SelectedIndexChanged(object? sender, EventArgs e) { }
    }
}