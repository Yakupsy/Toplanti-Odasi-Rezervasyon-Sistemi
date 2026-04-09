using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Layout;
using static KartOkuma.Form1; // Oturum için

namespace KartOkuma
{
    public partial class Form2 : Form
    {
        // === BAĞLANTI DİZGESİ ===
        private readonly string _connString =
            @"Server=localhost\SQLEXPRESS; Database=Toplanti; TrustServerCertificate=True; Trusted_Connection=True;";

        // === KULLANICI ADI ===
        private readonly string _username;

        // === KURUCU ===
        public Form2(string username)
        {
            _username = username;
            InitializeComponent();

            // === DATAGRIDVIEW AYARLARI ===
            dgvSlots.ReadOnly = false;
            dgvSlots.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvSlots.AllowUserToAddRows = false;
            dgvSlots.AllowUserToDeleteRows = false;
            dgvSlots.MultiSelect = false;
            dgvSlots.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // === OLAY BAĞLANTILARI ===
            this.Load += Form2_Load;
            this.dgvSlots.CellFormatting += dgvSlots_CellFormatting;
            this.dgvSlots.CurrentCellDirtyStateChanged += DgvSlots_CurrentCellDirtyStateChanged;
            this.btnReserve.Click += btnReserve_Click;
            this.comboRooms.SelectedIndexChanged += (s, e) => RefreshGrid();
            this.datePicker.ValueChanged += (s, e) => RefreshGrid();
        }

        // Tasarımcı için parametresiz
        public Form2() : this(null) { }

        // === FORM YÜKLENİRKEN ===
        private void Form2_Load(object sender, EventArgs e)
        {
            if (datePicker != null) datePicker.Value = DateTime.Today;

            LoadRooms();
            RefreshGrid();

            string u = !string.IsNullOrEmpty(_username) ? _username : Oturum.Username;
            if (!string.IsNullOrEmpty(u)) lblInfo.Text = "Hoş geldin, " + u;
        }

        // === ODALARI YÜKLE ===
        private void LoadRooms()
        {
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(
                "SELECT id, ad, kapasite FROM dbo.odalar WHERE aktif_mi = 1 ORDER BY ad", conn))
            {
                conn.Open();
                var dt = new DataTable();
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);

                dt.Columns.Add("DisplayText", typeof(string),
                    "ad + ' (' + Convert(kapasite, 'System.String') + ' Kişi Kapasiteli)'");

                comboRooms.DisplayMember = "DisplayText";
                comboRooms.ValueMember = "id";
                comboRooms.DataSource = dt;
            }
        }

        // === GÜNLÜK REZERVASYONLARI GETİR ===
        private DataTable GetDayReservations(int roomId, DateTime day)
        {
            var start = day.Date;
            var end = start.AddDays(1);

            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(@"
                SELECT baslik, baslangic_saati, bitis_saati
                FROM dbo.rezervasyonlar
                WHERE oda_id = @roomId AND baslangic_saati >= @start AND baslangic_saati < @end
                ORDER BY baslangic_saati;", conn))
            {
                cmd.Parameters.AddWithValue("@roomId", roomId);
                cmd.Parameters.AddWithValue("@start", start);
                cmd.Parameters.AddWithValue("@end", end);
                var dt = new DataTable();
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                return dt;
            }
        }

        // === SLOT TABLOSU OLUŞTUR (09:00-18:00 / 30 DK) + GEÇMİŞ İŞARETİ ===
        private DataTable BuildSlots(DateTime day, DataTable reservations)
        {
            var table = new DataTable();
            table.Columns.Add("Saat", typeof(string));
            table.Columns.Add("Durum", typeof(string));
            table.Columns.Add("Start", typeof(DateTime));
            table.Columns.Add("End", typeof(DateTime));

            var open = day.Date.AddHours(9);
            var close = day.Date.AddHours(18);

            for (var t = open; t < close; t = t.AddMinutes(30))
            {
                var slotStart = t;
                var slotEnd = t.AddMinutes(30);
                bool busy = false;

                foreach (DataRow r in reservations.Rows)
                {
                    var rStart = (DateTime)r["baslangic_saati"];
                    var rEnd = (DateTime)r["bitis_saati"];
                    if (slotStart < rEnd && slotEnd > rStart) { busy = true; break; }
                }

                bool isPast = (day.Date == DateTime.Today && slotStart < DateTime.Now);
                string status = isPast ? "GEÇMİŞ" : (busy ? "DOLU" : "BOŞ");

                table.Rows.Add(
                    slotStart.ToString("HH:mm") + "-" + slotEnd.ToString("HH:mm"),
                    status,
                    slotStart, slotEnd
                );
            }
            return table;
        }

        // === CHECKBOX KOLONU VE SATIR KİLİTLEME ===
        private void EnsureSelectColumn()
        {
            const string secColName = "Sec";
            if (!dgvSlots.Columns.Contains(secColName))
            {
                var chkCol = new DataGridViewCheckBoxColumn
                {
                    Name = secColName,
                    HeaderText = "Seç",
                    Width = 45,
                    ReadOnly = false,
                    ThreeState = false,
                    DataPropertyName = null,
                    TrueValue = true,
                    FalseValue = false
                };
                dgvSlots.Columns.Insert(0, chkCol);
            }
            else
            {
                var col = dgvSlots.Columns[secColName] as DataGridViewCheckBoxColumn;
                if (col != null)
                {
                    col.ReadOnly = false;
                    col.ThreeState = false;
                    col.TrueValue = true;
                    col.FalseValue = false;
                }
            }

            foreach (DataGridViewRow row in dgvSlots.Rows)
            {
                var durum = row.Cells["Durum"]?.Value?.ToString();
                var cell = row.Cells[secColName];

                if (durum == "DOLU" || durum == "GEÇMİŞ")
                {
                    cell.ReadOnly = true;
                    cell.Value = false;
                    row.DefaultCellStyle.BackColor = (durum == "DOLU")
                        ? Color.MistyRose
                        : Color.Gainsboro; // geçmiş: gri
                }
                else
                {
                    cell.ReadOnly = false;
                    row.DefaultCellStyle.BackColor = Color.Honeydew;
                }
            }
        }

        // === GRIDİ YENİLE ===
        private void RefreshGrid()
        {
            if (comboRooms.SelectedValue == null) { dgvSlots.DataSource = null; return; }
            int roomId = Convert.ToInt32(comboRooms.SelectedValue);
            DateTime day = datePicker.Value.Date;

            var res = GetDayReservations(roomId, day);
            var slots = BuildSlots(day, res);
            dgvSlots.DataSource = slots;

            if (dgvSlots.Columns["Start"] != null) dgvSlots.Columns["Start"].Visible = false;
            if (dgvSlots.Columns["End"] != null) dgvSlots.Columns["End"].Visible = false;

            if (dgvSlots.Columns["Saat"] != null) dgvSlots.Columns["Saat"].HeaderText = "Saat";
            if (dgvSlots.Columns["Durum"] != null) dgvSlots.Columns["Durum"].HeaderText = "Durum";

            EnsureSelectColumn();
        }

        // === HÜCRE RENKLENDİRME ===
        private void dgvSlots_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSlots.Columns[e.ColumnIndex].Name == "Durum" && e.Value != null)
            {
                string v = e.Value.ToString();
                if (v == "DOLU") dgvSlots.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;
                else if (v == "GEÇMİŞ") dgvSlots.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Gainsboro;
                else dgvSlots.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Honeydew;
            }
        }

        // === CHECKBOX ANINDA KAYDET ===
        private void DgvSlots_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvSlots.IsCurrentCellDirty)
                dgvSlots.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        // === KULLANICI AKTİF Mİ? ===
        private bool IsUserActive(SqlConnection openConn, int userId)
        {
            using (var cmd = new SqlCommand("SELECT aktif_mi FROM dbo.kullanicilar WHERE id = @id", openConn))
            {
                cmd.Parameters.AddWithValue("@id", userId);
                object o = cmd.ExecuteScalar();
                return (o != null && o != DBNull.Value) && Convert.ToBoolean(o);
            }
        }

        // === KULLANICI ID'Yİ AKILLI GETİR ===
        private int? SmartGetUserId(SqlConnection openConn, string username)
        {
            using (var cmd = new SqlCommand(
                "SELECT id FROM dbo.kullanicilar WHERE kullanici_adi = @u AND aktif_mi = 1", openConn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                object o = cmd.ExecuteScalar();
                if (o != null && o != DBNull.Value) return Convert.ToInt32(o);
            }
            return null;
        }

        // === TAM YETKİ KONTROLÜ ===
        private bool IsTamYetkili(SqlConnection openConn, int userId)
        {
            using (var q = new SqlCommand("SELECT tam_yetki FROM dbo.kullanicilar WHERE id = @id", openConn))
            {
                q.Parameters.AddWithValue("@id", userId);
                object o = q.ExecuteScalar();
                return (o != null && o != DBNull.Value) && Convert.ToBoolean(o);
            }
        }

        // === GÜNLÜK REZERVASYON SAYISI ===
        private int GetUserDailyReservationCount(SqlConnection openConn, int userId, DateTime day)
        {
            var start = day.Date;
            var end = start.AddDays(1);
            using (var q = new SqlCommand(@"
                SELECT COUNT(1)
                FROM dbo.rezervasyonlar
                WHERE kullanici_id = @uid
                  AND baslangic_saati >= @s AND baslangic_saati < @e;", openConn))
            {
                q.Parameters.AddWithValue("@uid", userId);
                q.Parameters.AddWithValue("@s", start);
                q.Parameters.AddWithValue("@e", end);
                return Convert.ToInt32(q.ExecuteScalar() ?? 0);
            }
        }

        // === SP ile REZERVASYON OLUŞTURMA (C# 7.3 uyumlu) ===
        private bool TryCreateReservation(SqlConnection conn, int roomId, int userId,
                                          DateTime start, DateTime end, string title, out string error)
        {
            error = null;

            // Kesin blok: geçmiş saat
            if (start < DateTime.Now)
            {
                error = "Geçmiş bir saate rezervasyon yapılamaz.";
                return false;
            }

            if (end <= start) { error = "Bitiş, başlangıçtan büyük olmalı."; return false; }

            try
            {
                using (var cmd = new SqlCommand("dbo.RezervasyonEkle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@oda_id", roomId);
                    cmd.Parameters.AddWithValue("@kullanici_id", userId);
                    cmd.Parameters.AddWithValue("@baslangic_saati", start);
                    cmd.Parameters.AddWithValue("@bitis_saati", end);
                    cmd.Parameters.AddWithValue("@baslik",
                        string.IsNullOrWhiteSpace(title) ? (object)DBNull.Value : (object)title);

                    // Sonuç okunmak zorunda değil
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (SqlException ex)
            {
                switch (ex.Number)
                {
                    case 50001: error = "Geçmiş bir saate rezervasyon yapılamaz."; break;
                    case 50002: error = "Seçilen saat aralığı dolu."; break;
                    case 50003: error = "Hesabınız pasif olduğu için işlem yapamazsınız."; break;
                    case 50005: error = "Bitiş saati başlangıçtan sonra olmalı."; break;
                    default: error = "Beklenmeyen hata: " + ex.Message; break;
                }
                return false;
            }
            catch (Exception ex)
            {
                error = "Hata: " + ex.Message;
                return false;
            }
        }

        // === REZERVASYON BUTONU ===
        private void btnReserve_Click(object sender, EventArgs e)
        {
            if (comboRooms.SelectedValue == null) { MessageBox.Show("Lütfen oda seçin."); return; }

            // NOT: Eğer .NET Framework sürümün eskiyse ve ValueTuple yoksa,
            // List<(DateTime s, DateTime e)> yerine aşağıdaki yorumda alternatif sınıfı kullanabilirsin.
            var selected = new List<(DateTime s, DateTime e)>();

            if (dgvSlots.Columns.Contains("Sec"))
            {
                foreach (DataGridViewRow row in dgvSlots.Rows)
                {
                    var chk = row.Cells["Sec"] as DataGridViewCheckBoxCell;
                    bool chosen = (chk != null && chk.Value is bool && (bool)chk.Value);
                    if (!chosen) continue;

                    string durum = row.Cells["Durum"]?.Value?.ToString();
                    if (durum == "DOLU" || durum == "GEÇMİŞ") continue;

                    selected.Add(((DateTime)row.Cells["Start"].Value, (DateTime)row.Cells["End"].Value));
                }
            }

            if (selected.Count == 0)
            {
                if (dgvSlots.CurrentRow == null) { MessageBox.Show("Lütfen saat dilimi seçin."); return; }

                string durum = dgvSlots.CurrentRow.Cells["Durum"]?.Value?.ToString();
                if (durum == "DOLU" || durum == "GEÇMİŞ")
                { MessageBox.Show("Seçtiğiniz saat uygun değil."); return; }

                selected.Add(((DateTime)dgvSlots.CurrentRow.Cells["Start"].Value,
                              (DateTime)dgvSlots.CurrentRow.Cells["End"].Value));
            }

            // Ek güvenlik: geçmiş seçildiyse kes
            var now = DateTime.Now;
            foreach (var pair in selected)
            {
                if (pair.s < now) { MessageBox.Show("Geçmiş bir saate rezervasyon yapılamaz."); return; }
            }

            int roomId = Convert.ToInt32(comboRooms.SelectedValue);
            string title = txtTitle.Text.Trim();
            if (string.IsNullOrWhiteSpace(title)) title = "Toplantı";

            string username = !string.IsNullOrEmpty(_username) ? _username : Oturum.Username;
            if (string.IsNullOrEmpty(username)) { MessageBox.Show("Oturum bilgisi bulunamadı."); return; }

            int? userId = Oturum.UserId;
            try
            {
                using (var conn = new SqlConnection(_connString))
                {
                    conn.Open();

                    if (userId == null)
                    {
                        userId = SmartGetUserId(conn, username);
                        if (userId == null)
                        {
                            MessageBox.Show("Kullanıcı pasif durumda. Rezervasyon yapamazsınız.",
                                            "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    else
                    {
                        if (!IsUserActive(conn, userId.Value))
                        {
                            MessageBox.Show("Yetkiniz devre dışı. Rezervasyon yapamazsınız.",
                                            "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    bool tamYetki = IsTamYetkili(conn, userId.Value);
                    if (!tamYetki)
                    {
                        int gunluk = GetUserDailyReservationCount(conn, userId.Value, datePicker.Value);
                        if (gunluk >= 1 || selected.Count > 1)
                        {
                            MessageBox.Show(
                                "Bu işlem için yetkiniz yok. Aynı gün içinde sadece tek bir rezervasyon yapabilirsiniz.",
                                "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    int success = 0;
                    foreach (var pair in selected)
                    {
                        string err;
                        if (TryCreateReservation(conn, roomId, userId.Value, pair.s, pair.e, title, out err))
                            success++;
                        else
                            MessageBox.Show(err ?? "Kayıt başarısız.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    if (success > 0)
                    {
                        MessageBox.Show(success == 1 ? "Rezervasyon oluşturuldu."
                                                     : success + " rezervasyon oluşturuldu.");
                        RefreshGrid();
                    }
                }
            }
            catch (SqlException ex)
            {
                // Teşhis için detaylı gösterim (istersen kaldır)
                var list = new System.Text.StringBuilder();
                foreach (SqlError err in ex.Errors)
                    list.AppendLine("Number=" + err.Number + " State=" + err.State + " Msg=" + err.Message);
                MessageBox.Show("SQL Hatası:\n" + list.ToString(), "SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata:\n" + ex.Message);
            }

        }
        // === Designer'daki eski event referanslarını karşılayan STUB'lar ===
        private void Form2_Load_1(object sender, EventArgs e)
        {
            // Tüm başlangıç işleri zaten Form2_Load içinde
            Form2_Load(sender, e);
        }

        private void comboRooms_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Zaten RefreshGrid kullanıyoruz
            RefreshGrid();
        }

        
    }
}


