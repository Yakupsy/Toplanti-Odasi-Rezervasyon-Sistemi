using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using static KartOkuma.Form1;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KartOkuma
{
    public partial class Form3 : Form
    {
        // === BAĞLANTI DİZGESİ ===
        private readonly string _connString =
            @"Server=localhost\SQLEXPRESS; Database=Toplanti; TrustServerCertificate=True; Trusted_Connection=True;";

        // === ADMIN KULLANICI ADI ===
        private readonly string _username;

        // === Grid event baskılama bayrağı (programatik geri alma sırasında) ===
        private bool _suppressUserGridEvents = false;

        // === PARAMETRESİZ KURUCU ===
        public Form3() : this(null) { }

        // === KURUCU ===
        public Form3(string username)
        {
            _username = username;
            InitializeComponent();

            // Şifre kutusunu gizli başlat
            try { textBox1.PasswordChar = '•'; } catch { /* ad farklıysa designer'da ayarlarsın */ }

            // (Event designer’da bağlı değilse güvene al)
            try { this.checkBox2.CheckedChanged += checkBox2_CheckedChanged; } catch { }

            // === GRID AYARLARI ===
            dgvUsers.ReadOnly = false;
            dgvUsers.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.MultiSelect = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // === OLAYLAR ===
            this.Load += Form3_Load;

            btnRoomAdd.Click += (s, e) => { RoomAdd(); RefreshAll(); };
            btnRoomEdit.Click += (s, e) => { RoomEdit(); RefreshAll(); };
            btnRoomDelete.Click += (s, e) => { RoomDelete(); RefreshAll(); };

            btnUserAdd.Click += (s, e) => { UserAdd(); RefreshAll(); };
            btnUserEdit.Click += (s, e) => { UserEdit(); RefreshAll(); };
            btnUserDelete.Click += (s, e) => { UserDelete(); RefreshAll(); };

            btnResFilter.Click += (s, e) => LoadReservations();
            btnResDelete.Click += (s, e) => { ReservationDelete(); RefreshAll(); };

            this.dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;
            this.dgvRooms.SelectionChanged += DgvRooms_SelectionChanged;

            this.dgvUsers.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (dgvUsers.IsCurrentCellDirty)
                    dgvUsers.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            this.dgvUsers.CellValueChanged += dgvUsers_CellValueChanged;

            this.dgvUsers.DataError += (s, e) => { e.ThrowException = false; };
            this.dgvRooms.DataError += (s, e) => { e.ThrowException = false; };

            dtResDay.Value = DateTime.Today;
        }

        // === FORM LOAD ===
        private void Form3_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_username))
                lblAdminInfo.Text = "Admin: " + _username;
            else if (!string.IsNullOrEmpty(Oturum.Username))
                lblAdminInfo.Text = "Admin: " + Oturum.Username;

            RefreshAll();
        }

        // === TOPLU YENİLE ===
        private void RefreshAll()
        {
            LoadRoomsGrid();
            LoadUsersGrid();
            LoadRoomsForFilter();
            LoadReservations();
        }

        // ===================== ODALAR =====================
        private void LoadRoomsGrid()
        {
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(
                "SELECT id AS Id, ad AS Ad, kapasite AS Kapasite, aktif_mi AS AktifMi FROM dbo.odalar ORDER BY ad", conn))
            {
                conn.Open();
                var dt = new DataTable();
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);

                dgvRooms.AutoGenerateColumns = true;
                dgvRooms.DataSource = dt;

                EnsureCheckboxColumn(dgvRooms, "AktifMi", "Aktif", editable: false);
            }
        }

        private void RoomAdd()
        {
            string name = txtRoomName.Text.Trim();
            int capacity; int.TryParse(txtRoomCap.Text.Trim(), out capacity);
            bool active = chkRoomActive.Checked;

            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Oda adı gerekli."); return; }

            try
            {
                using (var conn = new SqlConnection(_connString))
                using (var cmd = new SqlCommand("INSERT INTO dbo.odalar(ad, kapasite, aktif_mi) VALUES(@n, @c, @a)", conn))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@c", capacity == 0 ? (object)DBNull.Value : capacity);
                    cmd.Parameters.AddWithValue("@a", active);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Oda eklendi.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bu Oda Mevcut, Lütfen Farklı Oda Adı Giriniz! ", "Hata: " + ex.Message);
            }
        }

        private void RoomEdit()
        {
            if (dgvRooms.CurrentRow == null) { MessageBox.Show("Düzenlemek için oda seçin."); return; }
            int id = Convert.ToInt32(dgvRooms.CurrentRow.Cells["Id"].Value);

            string name = txtRoomName.Text.Trim();
            int capacity; int.TryParse(txtRoomCap.Text.Trim(), out capacity);
            bool active = chkRoomActive.Checked;

            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Oda adı gerekli."); return; }

            try
            {
                using (var conn = new SqlConnection(_connString))
                using (var cmd = new SqlCommand("UPDATE dbo.odalar SET ad=@n, kapasite=@c, aktif_mi=@a WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@c", capacity == 0 ? (object)DBNull.Value : capacity);
                    cmd.Parameters.AddWithValue("@a", active);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Oda güncellendi.");
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void RoomDelete()
        {
            if (dgvRooms.CurrentRow == null) { MessageBox.Show("Silmek için oda seçin."); return; }
            int id = Convert.ToInt32(dgvRooms.CurrentRow.Cells["Id"].Value);
            if (MessageBox.Show("Bu odayı pasif yapmak istiyor musunuz?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = new SqlConnection(_connString))
                using (var cmd = new SqlCommand("UPDATE dbo.odalar SET aktif_mi=0 WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Oda pasif yapıldı.");
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        private void DgvRooms_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRooms.CurrentRow == null) return;
            var row = dgvRooms.CurrentRow;
            txtRoomName.Text = row.Cells["Ad"]?.Value?.ToString() ?? "";
            txtRoomCap.Text = row.Cells["Kapasite"]?.Value?.ToString() ?? "";
            bool aktif = false;
            bool.TryParse(row.Cells["AktifMi"]?.Value?.ToString(), out aktif);
            chkRoomActive.Checked = aktif;
        }

        // ===================== USERS =====================
        private void LoadUsersGrid()
        {
            using (var conn = new SqlConnection(_connString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    @"SELECT 
                          id            AS Id,
                          kullanici_adi AS KullaniciAdi,
                          rol           AS Rol,
                          aktif_mi      AS AktifMi,
                          tam_yetki     AS TamYetki
                      FROM dbo.kullanicilar
                      ORDER BY kullanici_adi", conn);

                var dt = new DataTable();
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);

                dgvUsers.AutoGenerateColumns = true;
                dgvUsers.DataSource = dt;

                EnsureCheckboxColumn(dgvUsers, "AktifMi", "Aktif", editable: true);
                EnsureCheckboxColumn(dgvUsers, "TamYetki", "Tam Yetki", editable: true);

                foreach (DataGridViewColumn col in dgvUsers.Columns)
                {
                    if (col.Name == "AktifMi" || col.Name == "TamYetki")
                        col.ReadOnly = false;
                    else
                        col.ReadOnly = true;
                }
            }
        }

        // === DB'ye bayrakları birlikte yazan yardımcı ===
        private void UpdateUserFlagsInDb(int id, bool aktifMi, bool tamYetki)
        {
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand(
                "UPDATE dbo.kullanicilar SET aktif_mi=@a, tam_yetki=@t WHERE id=@id", conn))
            {
                cmd.Parameters.AddWithValue("@a", aktifMi);
                cmd.Parameters.AddWithValue("@t", tamYetki);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // === KURAL: Pasif kullanıcıya Tam Yetki verilemez; pasif yapılınca Tam Yetki kapanır ===
        private void dgvUsers_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_suppressUserGridEvents) return;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var grid = dgvUsers;
            var colName = grid.Columns[e.ColumnIndex].Name;
            if (colName != "TamYetki" && colName != "AktifMi") return;

            var row = grid.Rows[e.RowIndex];
            if (row.Cells["Id"]?.Value == null) return;

            int id = Convert.ToInt32(row.Cells["Id"].Value);
            bool yeniTamYetki = Convert.ToBoolean(row.Cells["TamYetki"].Value ?? false);
            bool yeniAktifMi = Convert.ToBoolean(row.Cells["AktifMi"].Value ?? false);

            try
            {
                _suppressUserGridEvents = true;

                if (colName == "TamYetki")
                {
                    if (yeniTamYetki && !yeniAktifMi)
                    {
                        MessageBox.Show(
                            "Aktif olmayan kullanıcıya 'Tam Yetki' verilemez.\n\n" +
                            "Önce kullanıcıyı AKTİF yapın, ardından 'Tam Yetki' verebilirsiniz.",
                            "Yetki Kuralı",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);

                        // Görsel geri alma + DB'de garanti
                        row.Cells["TamYetki"].Value = false;
                        UpdateUserFlagsInDb(id, yeniAktifMi, false);
                    }
                    else
                    {
                        UpdateUserFlagsInDb(id, yeniAktifMi, yeniTamYetki);
                    }
                }
                else if (colName == "AktifMi")
                {
                    if (!yeniAktifMi && yeniTamYetki)
                    {
                        MessageBox.Show(
                            "Kullanıcı PASİF yapıldığı için 'Tam Yetki' otomatik olarak devre dışı bırakıldı.",
                            "Bilgi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        row.Cells["TamYetki"].Value = false;
                        UpdateUserFlagsInDb(id, false, false);
                    }
                    else
                    {
                        UpdateUserFlagsInDb(id, yeniAktifMi, yeniTamYetki);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                RefreshAll();
            }
            finally
            {
                _suppressUserGridEvents = false;
            }
        }

        private void EnsureCheckboxColumn(DataGridView grid, string columnName, string header, bool editable)
        {
            if (grid.Columns[columnName] is DataGridViewCheckBoxColumn chkExisting)
            {
                chkExisting.HeaderText = header;
                chkExisting.TrueValue = true;
                chkExisting.FalseValue = false;
                chkExisting.ThreeState = false;
                chkExisting.ValueType = typeof(bool);
                chkExisting.ReadOnly = !editable;
                return;
            }

            if (grid.Columns[columnName] != null)
            {
                int idx = grid.Columns[columnName].Index;
                grid.Columns.RemoveAt(idx);

                var chk = new DataGridViewCheckBoxColumn
                {
                    Name = columnName,
                    HeaderText = header,
                    DataPropertyName = columnName,
                    ThreeState = false,
                    TrueValue = true,
                    FalseValue = false,
                    ValueType = typeof(bool),
                    ReadOnly = !editable
                };
                grid.Columns.Insert(idx, chk);
            }
        }

        // === KULLANICI EKLE ===
        private void UserAdd()
        {
            string username = txtUserName.Text.Trim();
            string role = (cmbUserRole.SelectedItem != null) ? cmbUserRole.SelectedItem.ToString() : "";
            bool active = chkUserActive.Checked;
            bool tamYetki = checkBox1.Checked;

            // Şifreyi TextBox'tan al
            string password = (textBox1 != null ? textBox1.Text : "").Trim();

            if (string.IsNullOrWhiteSpace(username)) { MessageBox.Show("Kullanıcı adı gerekli."); return; }
            if (string.IsNullOrEmpty(role)) { MessageBox.Show("Rol seçin."); return; }
            if (string.IsNullOrEmpty(password)) { MessageBox.Show("Şifre girin."); return; }

            // KURAL: Aktif değilse Tam Yetki verilemez (otomatik kapat)
            if (!active && tamYetki)
            {
                MessageBox.Show(
                    "Aktif olmayan kullanıcıya 'Tam Yetki' verilemez.\n\n" +
                    "Tam Yetki otomatik olarak kapatıldı.",
                    "Yetki Kuralı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tamYetki = false;
                try { checkBox1.Checked = false; } catch { }
            }

            using (var conn = new SqlConnection(_connString))
            {
                conn.Open();

                try
                {
                    using (var cmd = new SqlCommand(
                        "INSERT INTO dbo.kullanicilar(kullanici_adi, sifre, rol, aktif_mi, tam_yetki) VALUES(@u, @p, @r, @a, @t)", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@p", password); // <-- textBox1
                        cmd.Parameters.AddWithValue("@r", role);
                        cmd.Parameters.AddWithValue("@a", active);
                        cmd.Parameters.AddWithValue("@t", tamYetki);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Kullanıcı eklendi.");
                    textBox1.Clear();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        // === KULLANICI DÜZENLE ===
        private void UserEdit()
        {
            if (dgvUsers.CurrentRow == null) { MessageBox.Show("Düzenlemek için kullanıcı seçin."); return; }
            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id"].Value);

            string username = txtUserName.Text.Trim();
            string role = (cmbUserRole.SelectedItem != null) ? cmbUserRole.SelectedItem.ToString() : "";
            bool active = chkUserActive.Checked;
            bool tamYetki = checkBox1.Checked;
            string password = (textBox1 != null ? textBox1.Text : "").Trim();

            if (string.IsNullOrWhiteSpace(username)) { MessageBox.Show("Kullanıcı adı gerekli."); return; }
            if (string.IsNullOrEmpty(role)) { MessageBox.Show("Rol seçin."); return; }

            using (var conn = new SqlConnection(_connString))
            {
                conn.Open();

                // 1. Mevcut şifreyi oku
                string oldPassword = null;
                using (var cmdCheck = new SqlCommand("SELECT sifre FROM dbo.kullanicilar WHERE id=@id", conn))
                {
                    cmdCheck.Parameters.AddWithValue("@id", id);
                    var result = cmdCheck.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        oldPassword = result.ToString();
                }

                // 2. Yeni şifre aynı mı kontrol et
                if (!string.IsNullOrEmpty(password) && password == oldPassword)
                {
                    MessageBox.Show("Yeni şifre önceki şifreyle aynı olamaz.");
                    return;
                }

                // KURAL: Aktif değilse Tam Yetki verilemez (otomatik kapat)
                if (!active && tamYetki)
                {
                    MessageBox.Show(
                        "Kullanıcı pasif olduğundan 'Tam Yetki' devre dışı bırakıldı.",
                        "Yetki Kuralı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tamYetki = false;
                    try { checkBox1.Checked = false; } catch { }
                }

                try
                {
                    string sql =
                        "UPDATE dbo.kullanicilar SET kullanici_adi=@u, rol=@r, aktif_mi=@a, tam_yetki=@t"
                        + (string.IsNullOrEmpty(password) ? "" : ", sifre=@p")
                        + " WHERE id=@id";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@r", role);
                        cmd.Parameters.AddWithValue("@a", active);
                        cmd.Parameters.AddWithValue("@t", tamYetki);
                        if (!string.IsNullOrEmpty(password))
                            cmd.Parameters.AddWithValue("@p", password);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Kullanıcı güncellendi.");
                    textBox1.Clear();
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        // === KULLANICI PASİF YAP ===
        private void UserDelete()
        {
            if (dgvUsers.CurrentRow == null) { MessageBox.Show("Silmek için kullanıcı seçin."); return; }
            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id"].Value);
            if (MessageBox.Show("Kullanıcıyı pasif yapmak istiyor musunuz?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            using (var conn = new SqlConnection(_connString))
            {
                conn.Open();
                try
                {
                    using (var cmd = new SqlCommand("UPDATE dbo.kullanicilar SET aktif_mi=0, tam_yetki=0 WHERE id=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Kullanıcı pasif yapıldı ve Tam Yetki devre dışı bırakıldı.");
                }
                catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
            }
        }

        // === KULLANICI SEÇİM DETAY DOLDUR ===
        private void DgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;

            var row = dgvUsers.CurrentRow;
            txtUserName.Text = row.Cells["KullaniciAdi"]?.Value?.ToString() ?? "";

            var rol = row.Cells["Rol"]?.Value?.ToString() ?? "";
            if (!string.IsNullOrEmpty(rol))
            {
                int idx = cmbUserRole.Items.IndexOf(rol);
                if (idx >= 0) cmbUserRole.SelectedIndex = idx;
            }

            bool aktif = Convert.ToBoolean(row.Cells["AktifMi"]?.Value ?? false);
            bool tamYetki = Convert.ToBoolean(row.Cells["TamYetki"]?.Value ?? false);
            chkUserActive.Checked = aktif;
            checkBox1.Checked = tamYetki;

            // Güvenlik: mevcut kullanıcı seçildiğinde şifre kutusunu asla doldurma
            try { textBox1.Clear(); } catch { }
        }

        // ===================== RESERVATIONS =====================
        private void LoadRoomsForFilter()
        {
            using (var conn = new SqlConnection(_connString))
            using (var cmd = new SqlCommand("SELECT id, ad FROM dbo.odalar WHERE aktif_mi=1 ORDER BY ad", conn))
            {
                conn.Open();
                var dt = new DataTable();
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                cmbResRoom.DisplayMember = "ad";
                cmbResRoom.ValueMember = "id";
                cmbResRoom.DataSource = dt;
            }
        }

        private void LoadReservations()
        {
            int? roomId = null;
            if (cmbResRoom.SelectedValue != null)
                roomId = Convert.ToInt32(cmbResRoom.SelectedValue);

            var day = dtResDay.Value.Date;
            var start = day;
            var end = day.AddDays(1);

            using (var conn = new SqlConnection(_connString))
            {
                conn.Open();
                string sql = @"
                    SELECT R.id AS Id,
                           Ro.ad AS Room,
                           U.kullanici_adi AS UserName,
                           R.baslik AS Title,
                           R.baslangic_saati AS StartTime,
                           R.bitis_saati AS EndTime
                    FROM dbo.rezervasyonlar R
                    LEFT JOIN dbo.odalar Ro ON Ro.id = R.oda_id
                    LEFT JOIN dbo.kullanicilar U ON U.id = R.kullanici_id
                    WHERE R.baslangic_saati >= @s AND R.baslangic_saati < @e";

                if (roomId.HasValue) sql += " AND R.oda_id = @rid";

                using (var cmd = new SqlCommand(sql + " ORDER BY R.baslangic_saati", conn))
                {
                    cmd.Parameters.AddWithValue("@s", start);
                    cmd.Parameters.AddWithValue("@e", end);
                    if (roomId.HasValue) cmd.Parameters.AddWithValue("@rid", roomId.Value);

                    var dt = new DataTable();
                    using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                    dgvRes.AutoGenerateColumns = true;
                    dgvRes.DataSource = dt;
                }
            }
        }

        private void ReservationDelete()
        {
            if (dgvRes.CurrentRow == null) { MessageBox.Show("Silmek için rezervasyon seçin."); return; }
            int id = Convert.ToInt32(dgvRes.CurrentRow.Cells["Id"].Value);
            if (MessageBox.Show("Rezervasyonu silmek istiyor musunuz?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = new SqlConnection(_connString))
                using (var cmd = new SqlCommand("DELETE FROM dbo.rezervasyonlar WHERE id=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Rezervasyon silindi.");
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // === TASARIMCI OLAYI ===
        private void btnRoomAdd_Click(object sender, EventArgs e) { }
        private void Form3_Load_1(object sender, EventArgs e) { }

        // === ŞİFRE GÖSTER/GİZLE ===
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
                textBox1.PasswordChar = '\0';  // göster
            else
                textBox1.PasswordChar = '•';   // gizle
        }
    }
}
