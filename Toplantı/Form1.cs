using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using Toplantı;

namespace KartOkuma
{
    public partial class Form1 : Form
    {
        // === OTURUM ===
        public static class Oturum
        {
            public static int? UserId { get; private set; }
            public static string Username { get; private set; }
            public static string Role { get; private set; }

            public static void Set(string username, string role, int? userId = null)
            {
                Username = username;
                Role = role;
                UserId = userId;
            }

            public static void Clear()
            {
                Username = null;
                Role = null;
                UserId = null;
            }

            public static bool IsLoggedIn() => !string.IsNullOrEmpty(Username);
        }

        // === FORM DURUM ALANLARI ===
        private ErrorProvider _err;
        private ProgressBar _busy;
        private bool _isLoggingIn;

        // === BAĞLANTI DİZGESİ ===
        private readonly string conn =
            @"Server=localhost\SQLEXPRESS; Database=Toplanti; TrustServerCertificate=True; Trusted_Connection=True;";

        // === KURUCU ===
        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = this.button1;
        }

        // === GİRİŞ DOĞRULAMA ===
        private void ValidateInputs(object sender, EventArgs e)
        {
            bool okUser = !string.IsNullOrWhiteSpace(textBox1.Text);
            bool okPass = !string.IsNullOrWhiteSpace(textBox2.Text);

            if (_err != null)
            {
                _err.SetError(textBox1, okUser ? "" : "Kullanıcı adı gerekli");
                _err.SetError(textBox2, okPass ? "" : "Şifre gerekli");
            }

            button1.Enabled = okUser && okPass;
        }

        // === GİRİŞ İŞLEMİ ===
        private void btnGiris_Click(object sender, EventArgs e)
        {
            try
            {
                string k_adi = textBox1.Text.Trim();
                string k_sifre = textBox2.Text.Trim();

                if (string.IsNullOrWhiteSpace(k_adi) || string.IsNullOrWhiteSpace(k_sifre))
                {
                    MessageBox.Show("Lütfen tüm alanları doldurun.", "Eksik Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(conn))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT rol FROM dbo.kullanicilar WHERE kullanici_adi = @k_adi AND sifre = @k_sifre", connection))
                    {
                        cmd.Parameters.Add("@k_adi", SqlDbType.NVarChar).Value = k_adi;
                        cmd.Parameters.Add("@k_sifre", SqlDbType.NVarChar).Value = k_sifre;

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                string k_rol = dr["rol"] != null ? dr["rol"].ToString() : null;
                                dr.Close();

                                int? uid = TryGetUserId(connection, k_adi);
                                Oturum.Set(k_adi, k_rol, uid);

                                if (k_rol == "Admin")
                                {
                                    var adminForm = new Form3(k_adi);
                                    adminForm.FormClosed += (s3, args) => this.Close();
                                    this.Hide();
                                    adminForm.Show();

                                    MessageBox.Show("Hoş geldiniz " + k_adi + ", Admin Paneline giriş yaptınız.",
                                        "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else if (k_rol == "Personel")
                                {
                                    var personelForm = new Form2(k_adi);
                                    personelForm.FormClosed += (s2, args) => this.Close();
                                    this.Hide();
                                    personelForm.Show();

                                    MessageBox.Show("Hoş geldiniz " + k_adi + ", Personel Paneline giriş yaptınız.",
                                        "Giriş Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                                else
                                {
                                    MessageBox.Show("Rolünüz tanımlanmamış. Lütfen yöneticinize danışın.",
                                        "Rol Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                            else
                            {
                                if (_err != null) { _err.SetError(textBox1, ""); _err.SetError(textBox2, ""); }
                                MessageBox.Show("Kullanıcı adı veya şifre yanlış!", "Giriş Hatası",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                                textBox2.SelectAll();
                                textBox2.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (_busy != null) _busy.Visible = false;
                button1.Enabled = true;
                _isLoggingIn = false;
            }
        }

        // === USERID GETİR ===
        private int? TryGetUserId(SqlConnection openConn, string username)
        {
            using (var cmd = new SqlCommand("SELECT id FROM dbo.kullanicilar WHERE kullanici_adi = @u", openConn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                object o = cmd.ExecuteScalar();
                if (o != null && o != DBNull.Value) return Convert.ToInt32(o);
            }
            return null;
        }

        // === FORM LOAD ===
        private void Form1_Load(object sender, EventArgs e) { }
    }
}
