using System;

namespace KartOkuma
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabRooms;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.TabPage tabRes;

        // Rooms
        private System.Windows.Forms.DataGridView dgvRooms;
        private System.Windows.Forms.TextBox txtRoomName;
        private System.Windows.Forms.TextBox txtRoomCap;
        private System.Windows.Forms.CheckBox chkRoomActive;
        private System.Windows.Forms.Button btnRoomAdd;
        private System.Windows.Forms.Button btnRoomEdit;
        private System.Windows.Forms.Button btnRoomDelete;
        private System.Windows.Forms.Label lblRoomName;
        private System.Windows.Forms.Label lblRoomCap;
        private System.Windows.Forms.Label lblRoomActive;

        // Users
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.ComboBox cmbUserRole;
        private System.Windows.Forms.CheckBox chkUserActive;
        private System.Windows.Forms.Button btnUserAdd;
        private System.Windows.Forms.Button btnUserEdit;
        private System.Windows.Forms.Button btnUserDelete;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Label lblUserActive;

        // Reservations
        private System.Windows.Forms.DataGridView dgvRes;
        private System.Windows.Forms.ComboBox cmbResRoom;
        private System.Windows.Forms.DateTimePicker dtResDay;
        private System.Windows.Forms.Button btnResFilter;
        private System.Windows.Forms.Button btnResDelete;
        private System.Windows.Forms.Label lblResRoom;
        private System.Windows.Forms.Label lblResDay;

        private System.Windows.Forms.Label lblAdminInfo;

        private System.Windows.Forms.Label label1;      // "Tam Yetki Verilsin mi?"
        private System.Windows.Forms.CheckBox checkBox1; // Users sekmesindeki Tam Yetki

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabRooms = new System.Windows.Forms.TabPage();
            this.dgvRooms = new System.Windows.Forms.DataGridView();
            this.txtRoomName = new System.Windows.Forms.TextBox();
            this.txtRoomCap = new System.Windows.Forms.TextBox();
            this.chkRoomActive = new System.Windows.Forms.CheckBox();
            this.btnRoomAdd = new System.Windows.Forms.Button();
            this.btnRoomEdit = new System.Windows.Forms.Button();
            this.btnRoomDelete = new System.Windows.Forms.Button();
            this.lblRoomName = new System.Windows.Forms.Label();
            this.lblRoomCap = new System.Windows.Forms.Label();
            this.lblRoomActive = new System.Windows.Forms.Label();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.cmbUserRole = new System.Windows.Forms.ComboBox();
            this.chkUserActive = new System.Windows.Forms.CheckBox();
            this.btnUserAdd = new System.Windows.Forms.Button();
            this.btnUserEdit = new System.Windows.Forms.Button();
            this.btnUserDelete = new System.Windows.Forms.Button();
            this.lblUserName = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblUserActive = new System.Windows.Forms.Label();
            this.tabRes = new System.Windows.Forms.TabPage();
            this.dgvRes = new System.Windows.Forms.DataGridView();
            this.cmbResRoom = new System.Windows.Forms.ComboBox();
            this.dtResDay = new System.Windows.Forms.DateTimePicker();
            this.btnResFilter = new System.Windows.Forms.Button();
            this.btnResDelete = new System.Windows.Forms.Button();
            this.lblResRoom = new System.Windows.Forms.Label();
            this.lblResDay = new System.Windows.Forms.Label();
            this.lblAdminInfo = new System.Windows.Forms.Label();
            this.tabs.SuspendLayout();
            this.tabRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
            this.tabUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.tabRes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRes)).BeginInit();
            this.SuspendLayout();
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tabRooms);
            this.tabs.Controls.Add(this.tabUsers);
            this.tabs.Controls.Add(this.tabRes);
            this.tabs.Location = new System.Drawing.Point(12, 30);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(760, 420);
            this.tabs.TabIndex = 1;
            // 
            // tabRooms
            // 
            this.tabRooms.Controls.Add(this.dgvRooms);
            this.tabRooms.Controls.Add(this.txtRoomName);
            this.tabRooms.Controls.Add(this.txtRoomCap);
            this.tabRooms.Controls.Add(this.chkRoomActive);
            this.tabRooms.Controls.Add(this.btnRoomAdd);
            this.tabRooms.Controls.Add(this.btnRoomEdit);
            this.tabRooms.Controls.Add(this.btnRoomDelete);
            this.tabRooms.Controls.Add(this.lblRoomName);
            this.tabRooms.Controls.Add(this.lblRoomCap);
            this.tabRooms.Controls.Add(this.lblRoomActive);
            this.tabRooms.Location = new System.Drawing.Point(4, 22);
            this.tabRooms.Name = "tabRooms";
            this.tabRooms.Padding = new System.Windows.Forms.Padding(3);
            this.tabRooms.Size = new System.Drawing.Size(752, 394);
            this.tabRooms.TabIndex = 0;
            this.tabRooms.Text = "Odalar";
            this.tabRooms.UseVisualStyleBackColor = true;
            // 
            // dgvRooms
            // 
            this.dgvRooms.AllowUserToAddRows = false;
            this.dgvRooms.AllowUserToDeleteRows = false;
            this.dgvRooms.AllowUserToResizeRows = false;
            this.dgvRooms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRooms.BackgroundColor = System.Drawing.Color.White;
            this.dgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRooms.Location = new System.Drawing.Point(20, 20);
            this.dgvRooms.MultiSelect = false;
            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.ReadOnly = true;
            this.dgvRooms.RowHeadersVisible = false;
            this.dgvRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRooms.Size = new System.Drawing.Size(500, 350);
            this.dgvRooms.TabIndex = 0;
            // 
            // txtRoomName
            // 
            this.txtRoomName.Location = new System.Drawing.Point(540, 46);
            this.txtRoomName.Name = "txtRoomName";
            this.txtRoomName.Size = new System.Drawing.Size(190, 20);
            this.txtRoomName.TabIndex = 2;
            // 
            // txtRoomCap
            // 
            this.txtRoomCap.Location = new System.Drawing.Point(540, 94);
            this.txtRoomCap.Name = "txtRoomCap";
            this.txtRoomCap.Size = new System.Drawing.Size(190, 20);
            this.txtRoomCap.TabIndex = 4;
            // 
            // chkRoomActive
            // 
            this.chkRoomActive.AutoSize = true;
            this.chkRoomActive.Location = new System.Drawing.Point(540, 145);
            this.chkRoomActive.Name = "chkRoomActive";
            this.chkRoomActive.Size = new System.Drawing.Size(15, 14);
            this.chkRoomActive.TabIndex = 6;
            // 
            // btnRoomAdd
            // 
            this.btnRoomAdd.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnRoomAdd.FlatAppearance.BorderSize = 0;
            this.btnRoomAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoomAdd.ForeColor = System.Drawing.Color.White;
            this.btnRoomAdd.Location = new System.Drawing.Point(540, 180);
            this.btnRoomAdd.Name = "btnRoomAdd";
            this.btnRoomAdd.Size = new System.Drawing.Size(190, 26);
            this.btnRoomAdd.TabIndex = 7;
            this.btnRoomAdd.Text = "Ekle";
            this.btnRoomAdd.UseVisualStyleBackColor = false;
            this.btnRoomAdd.Click += new System.EventHandler(this.btnRoomAdd_Click);
            // 
            // btnRoomEdit
            // 
            this.btnRoomEdit.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRoomEdit.FlatAppearance.BorderSize = 0;
            this.btnRoomEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoomEdit.ForeColor = System.Drawing.Color.White;
            this.btnRoomEdit.Location = new System.Drawing.Point(540, 212);
            this.btnRoomEdit.Name = "btnRoomEdit";
            this.btnRoomEdit.Size = new System.Drawing.Size(190, 26);
            this.btnRoomEdit.TabIndex = 8;
            this.btnRoomEdit.Text = "Düzenle";
            this.btnRoomEdit.UseVisualStyleBackColor = false;
            // 
            // btnRoomDelete
            // 
            this.btnRoomDelete.BackColor = System.Drawing.Color.IndianRed;
            this.btnRoomDelete.FlatAppearance.BorderSize = 0;
            this.btnRoomDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoomDelete.ForeColor = System.Drawing.Color.White;
            this.btnRoomDelete.Location = new System.Drawing.Point(540, 244);
            this.btnRoomDelete.Name = "btnRoomDelete";
            this.btnRoomDelete.Size = new System.Drawing.Size(190, 26);
            this.btnRoomDelete.TabIndex = 9;
            this.btnRoomDelete.Text = "Pasif/Sil";
            this.btnRoomDelete.UseVisualStyleBackColor = false;
            // 
            // lblRoomName
            // 
            this.lblRoomName.AutoSize = true;
            this.lblRoomName.Location = new System.Drawing.Point(540, 30);
            this.lblRoomName.Name = "lblRoomName";
            this.lblRoomName.Size = new System.Drawing.Size(45, 13);
            this.lblRoomName.TabIndex = 1;
            this.lblRoomName.Text = "Oda Adı";
            // 
            // lblRoomCap
            // 
            this.lblRoomCap.AutoSize = true;
            this.lblRoomCap.Location = new System.Drawing.Point(540, 78);
            this.lblRoomCap.Name = "lblRoomCap";
            this.lblRoomCap.Size = new System.Drawing.Size(48, 13);
            this.lblRoomCap.TabIndex = 3;
            this.lblRoomCap.Text = "Kapasite";
            // 
            // lblRoomActive
            // 
            this.lblRoomActive.AutoSize = true;
            this.lblRoomActive.Location = new System.Drawing.Point(540, 126);
            this.lblRoomActive.Name = "lblRoomActive";
            this.lblRoomActive.Size = new System.Drawing.Size(47, 13);
            this.lblRoomActive.TabIndex = 5;
            this.lblRoomActive.Text = "Aktif mi?";
            // 
            // tabUsers
            // 
            this.tabUsers.Controls.Add(this.checkBox2);
            this.tabUsers.Controls.Add(this.label2);
            this.tabUsers.Controls.Add(this.textBox1);
            this.tabUsers.Controls.Add(this.label1);
            this.tabUsers.Controls.Add(this.checkBox1);
            this.tabUsers.Controls.Add(this.dgvUsers);
            this.tabUsers.Controls.Add(this.txtUserName);
            this.tabUsers.Controls.Add(this.cmbUserRole);
            this.tabUsers.Controls.Add(this.chkUserActive);
            this.tabUsers.Controls.Add(this.btnUserAdd);
            this.tabUsers.Controls.Add(this.btnUserEdit);
            this.tabUsers.Controls.Add(this.btnUserDelete);
            this.tabUsers.Controls.Add(this.lblUserName);
            this.tabUsers.Controls.Add(this.lblUserRole);
            this.tabUsers.Controls.Add(this.lblUserActive);
            this.tabUsers.Location = new System.Drawing.Point(4, 22);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Padding = new System.Windows.Forms.Padding(3);
            this.tabUsers.Size = new System.Drawing.Size(752, 394);
            this.tabUsers.TabIndex = 1;
            this.tabUsers.Text = "Kullanıcılar";
            this.tabUsers.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(736, 97);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(15, 14);
            this.checkBox2.TabIndex = 14;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(540, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(28, 13);
            this.label2.TabIndex = 13;
            this.label2.Text = "Şifre";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(540, 94);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(190, 20);
            this.textBox1.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(625, 216);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "Tam Yetki Verilsin mi ?";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(628, 245);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(15, 14);
            this.checkBox1.TabIndex = 10;
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.AllowUserToResizeRows = false;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Location = new System.Drawing.Point(20, 20);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(500, 350);
            this.dgvUsers.TabIndex = 0;
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(540, 46);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(190, 20);
            this.txtUserName.TabIndex = 2;
            // 
            // cmbUserRole
            // 
            this.cmbUserRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUserRole.Items.AddRange(new object[] {
            "Admin",
            "Personel"});
            this.cmbUserRole.Location = new System.Drawing.Point(540, 142);
            this.cmbUserRole.Name = "cmbUserRole";
            this.cmbUserRole.Size = new System.Drawing.Size(190, 21);
            this.cmbUserRole.TabIndex = 4;
            // 
            // chkUserActive
            // 
            this.chkUserActive.AutoSize = true;
            this.chkUserActive.Location = new System.Drawing.Point(540, 245);
            this.chkUserActive.Name = "chkUserActive";
            this.chkUserActive.Size = new System.Drawing.Size(15, 14);
            this.chkUserActive.TabIndex = 6;
            // 
            // btnUserAdd
            // 
            this.btnUserAdd.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnUserAdd.FlatAppearance.BorderSize = 0;
            this.btnUserAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserAdd.ForeColor = System.Drawing.Color.White;
            this.btnUserAdd.Location = new System.Drawing.Point(540, 280);
            this.btnUserAdd.Name = "btnUserAdd";
            this.btnUserAdd.Size = new System.Drawing.Size(190, 26);
            this.btnUserAdd.TabIndex = 7;
            this.btnUserAdd.Text = "Ekle";
            this.btnUserAdd.UseVisualStyleBackColor = false;
            // 
            // btnUserEdit
            // 
            this.btnUserEdit.BackColor = System.Drawing.Color.SteelBlue;
            this.btnUserEdit.FlatAppearance.BorderSize = 0;
            this.btnUserEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserEdit.ForeColor = System.Drawing.Color.White;
            this.btnUserEdit.Location = new System.Drawing.Point(540, 312);
            this.btnUserEdit.Name = "btnUserEdit";
            this.btnUserEdit.Size = new System.Drawing.Size(190, 26);
            this.btnUserEdit.TabIndex = 8;
            this.btnUserEdit.Text = "Düzenle";
            this.btnUserEdit.UseVisualStyleBackColor = false;
            // 
            // btnUserDelete
            // 
            this.btnUserDelete.BackColor = System.Drawing.Color.IndianRed;
            this.btnUserDelete.FlatAppearance.BorderSize = 0;
            this.btnUserDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserDelete.ForeColor = System.Drawing.Color.White;
            this.btnUserDelete.Location = new System.Drawing.Point(540, 344);
            this.btnUserDelete.Name = "btnUserDelete";
            this.btnUserDelete.Size = new System.Drawing.Size(190, 26);
            this.btnUserDelete.TabIndex = 9;
            this.btnUserDelete.Text = "Pasif/Sil";
            this.btnUserDelete.UseVisualStyleBackColor = false;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(540, 30);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(64, 13);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "Kullanıcı Adı";
            // 
            // lblUserRole
            // 
            this.lblUserRole.AutoSize = true;
            this.lblUserRole.Location = new System.Drawing.Point(537, 126);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(23, 13);
            this.lblUserRole.TabIndex = 3;
            this.lblUserRole.Text = "Rol";
            // 
            // lblUserActive
            // 
            this.lblUserActive.AutoSize = true;
            this.lblUserActive.Location = new System.Drawing.Point(540, 216);
            this.lblUserActive.Name = "lblUserActive";
            this.lblUserActive.Size = new System.Drawing.Size(47, 13);
            this.lblUserActive.TabIndex = 5;
            this.lblUserActive.Text = "Aktif mi?";
            // 
            // tabRes
            // 
            this.tabRes.Controls.Add(this.dgvRes);
            this.tabRes.Controls.Add(this.cmbResRoom);
            this.tabRes.Controls.Add(this.dtResDay);
            this.tabRes.Controls.Add(this.btnResFilter);
            this.tabRes.Controls.Add(this.btnResDelete);
            this.tabRes.Controls.Add(this.lblResRoom);
            this.tabRes.Controls.Add(this.lblResDay);
            this.tabRes.Location = new System.Drawing.Point(4, 22);
            this.tabRes.Name = "tabRes";
            this.tabRes.Padding = new System.Windows.Forms.Padding(3);
            this.tabRes.Size = new System.Drawing.Size(752, 394);
            this.tabRes.TabIndex = 2;
            this.tabRes.Text = "Rezervasyonlar";
            this.tabRes.UseVisualStyleBackColor = true;
            // 
            // dgvRes
            // 
            this.dgvRes.AllowUserToAddRows = false;
            this.dgvRes.AllowUserToDeleteRows = false;
            this.dgvRes.AllowUserToResizeRows = false;
            this.dgvRes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRes.BackgroundColor = System.Drawing.Color.White;
            this.dgvRes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRes.Location = new System.Drawing.Point(20, 60);
            this.dgvRes.MultiSelect = false;
            this.dgvRes.Name = "dgvRes";
            this.dgvRes.ReadOnly = true;
            this.dgvRes.RowHeadersVisible = false;
            this.dgvRes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRes.Size = new System.Drawing.Size(710, 280);
            this.dgvRes.TabIndex = 0;
            // 
            // cmbResRoom
            // 
            this.cmbResRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbResRoom.Location = new System.Drawing.Point(100, 16);
            this.cmbResRoom.Name = "cmbResRoom";
            this.cmbResRoom.Size = new System.Drawing.Size(200, 21);
            this.cmbResRoom.TabIndex = 2;
            // 
            // dtResDay
            // 
            this.dtResDay.Location = new System.Drawing.Point(360, 16);
            this.dtResDay.Name = "dtResDay";
            this.dtResDay.Size = new System.Drawing.Size(200, 20);
            this.dtResDay.TabIndex = 4;
            // 
            // btnResFilter
            // 
            this.btnResFilter.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnResFilter.FlatAppearance.BorderSize = 0;
            this.btnResFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResFilter.ForeColor = System.Drawing.Color.White;
            this.btnResFilter.Location = new System.Drawing.Point(580, 14);
            this.btnResFilter.Name = "btnResFilter";
            this.btnResFilter.Size = new System.Drawing.Size(70, 24);
            this.btnResFilter.TabIndex = 5;
            this.btnResFilter.Text = "Listele";
            this.btnResFilter.UseVisualStyleBackColor = false;
            // 
            // btnResDelete
            // 
            this.btnResDelete.BackColor = System.Drawing.Color.IndianRed;
            this.btnResDelete.FlatAppearance.BorderSize = 0;
            this.btnResDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResDelete.ForeColor = System.Drawing.Color.White;
            this.btnResDelete.Location = new System.Drawing.Point(660, 14);
            this.btnResDelete.Name = "btnResDelete";
            this.btnResDelete.Size = new System.Drawing.Size(70, 24);
            this.btnResDelete.TabIndex = 6;
            this.btnResDelete.Text = "Sil";
            this.btnResDelete.UseVisualStyleBackColor = false;
            // 
            // lblResRoom
            // 
            this.lblResRoom.AutoSize = true;
            this.lblResRoom.Location = new System.Drawing.Point(20, 20);
            this.lblResRoom.Name = "lblResRoom";
            this.lblResRoom.Size = new System.Drawing.Size(75, 13);
            this.lblResRoom.TabIndex = 1;
            this.lblResRoom.Text = "Toplantı Odası";
            // 
            // lblResDay
            // 
            this.lblResDay.AutoSize = true;
            this.lblResDay.Location = new System.Drawing.Point(320, 20);
            this.lblResDay.Name = "lblResDay";
            this.lblResDay.Size = new System.Drawing.Size(31, 13);
            this.lblResDay.TabIndex = 3;
            this.lblResDay.Text = "Tarih";
            // 
            // lblAdminInfo
            // 
            this.lblAdminInfo.AutoSize = true;
            this.lblAdminInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.lblAdminInfo.Location = new System.Drawing.Point(12, 9);
            this.lblAdminInfo.Name = "lblAdminInfo";
            this.lblAdminInfo.Size = new System.Drawing.Size(0, 13);
            this.lblAdminInfo.TabIndex = 0;
            // 
            // Form3
            // 
            this.AcceptButton = this.btnResFilter;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.lblAdminInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Paneli";
            this.Load += new System.EventHandler(this.Form3_Load_1);
            this.tabs.ResumeLayout(false);
            this.tabRooms.ResumeLayout(false);
            this.tabRooms.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();
            this.tabUsers.ResumeLayout(false);
            this.tabUsers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.tabRes.ResumeLayout(false);
            this.tabRes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.CheckBox checkBox2;
    }
}
