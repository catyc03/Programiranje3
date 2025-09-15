namespace DLWMS.WinApp.IB220292
{
    partial class frmRazmjene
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
            cmbDrzava = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            cmbUniverzitet = new ComboBox();
            label3 = new Label();
            tbBrojKredita = new TextBox();
            label4 = new Label();
            dtpPocetak = new DateTimePicker();
            label5 = new Label();
            dtpKraj = new DateTimePicker();
            btnSacuvaj = new Button();
            dgvPodaci = new DataGridView();
            Univerzitet = new DataGridViewTextBoxColumn();
            Pocetak = new DataGridViewTextBoxColumn();
            Kraj = new DataGridViewTextBoxColumn();
            ECTS = new DataGridViewTextBoxColumn();
            Okoncana = new DataGridViewCheckBoxColumn();
            Obrisi = new DataGridViewButtonColumn();
            groupBox1 = new GroupBox();
            btnGenerisi = new Button();
            cmbUni = new ComboBox();
            label6 = new Label();
            tbBrojRazmjena = new TextBox();
            tbECTS = new TextBox();
            label8 = new Label();
            tbInfo = new TextBox();
            label7 = new Label();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPodaci).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbDrzava
            // 
            cmbDrzava.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDrzava.FormattingEnabled = true;
            cmbDrzava.Location = new Point(12, 30);
            cmbDrzava.Name = "cmbDrzava";
            cmbDrzava.Size = new Size(140, 23);
            cmbDrzava.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 12);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 3;
            label2.Text = "Drzava:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(157, 12);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 3;
            label1.Text = "Univerzitet:";
            // 
            // cmbUniverzitet
            // 
            cmbUniverzitet.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUniverzitet.FormattingEnabled = true;
            cmbUniverzitet.Location = new Point(157, 30);
            cmbUniverzitet.Name = "cmbUniverzitet";
            cmbUniverzitet.Size = new Size(140, 23);
            cmbUniverzitet.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(303, 12);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 3;
            label3.Text = "Broj kredita:";
            // 
            // tbBrojKredita
            // 
            tbBrojKredita.Location = new Point(303, 30);
            tbBrojKredita.Name = "tbBrojKredita";
            tbBrojKredita.Size = new Size(91, 23);
            tbBrojKredita.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(398, 12);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 3;
            label4.Text = "Pocetak:";
            // 
            // dtpPocetak
            // 
            dtpPocetak.Location = new Point(398, 30);
            dtpPocetak.Name = "dtpPocetak";
            dtpPocetak.Size = new Size(174, 23);
            dtpPocetak.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(578, 11);
            label5.Name = "label5";
            label5.Size = new Size(30, 15);
            label5.TabIndex = 3;
            label5.Text = "Kraj:";
            // 
            // dtpKraj
            // 
            dtpKraj.Location = new Point(578, 29);
            dtpKraj.Name = "dtpKraj";
            dtpKraj.Size = new Size(183, 23);
            dtpKraj.TabIndex = 6;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(767, 29);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(108, 23);
            btnSacuvaj.TabIndex = 7;
            btnSacuvaj.Text = "Sacuvaj";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // dgvPodaci
            // 
            dgvPodaci.AllowUserToAddRows = false;
            dgvPodaci.AllowUserToDeleteRows = false;
            dgvPodaci.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPodaci.Columns.AddRange(new DataGridViewColumn[] { Univerzitet, Pocetak, Kraj, ECTS, Okoncana, Obrisi });
            dgvPodaci.Location = new Point(13, 62);
            dgvPodaci.Name = "dgvPodaci";
            dgvPodaci.ReadOnly = true;
            dgvPodaci.Size = new Size(862, 281);
            dgvPodaci.TabIndex = 8;
            dgvPodaci.CellContentClick += dgvPodaci_CellContentClick;
            // 
            // Univerzitet
            // 
            Univerzitet.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Univerzitet.DataPropertyName = "Univerzitet";
            Univerzitet.HeaderText = "Univerzitet";
            Univerzitet.Name = "Univerzitet";
            Univerzitet.ReadOnly = true;
            // 
            // Pocetak
            // 
            Pocetak.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Pocetak.DataPropertyName = "Pocetak";
            Pocetak.HeaderText = "Pocetak";
            Pocetak.Name = "Pocetak";
            Pocetak.ReadOnly = true;
            // 
            // Kraj
            // 
            Kraj.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Kraj.DataPropertyName = "Kraj";
            Kraj.HeaderText = "Kraj";
            Kraj.Name = "Kraj";
            Kraj.ReadOnly = true;
            // 
            // ECTS
            // 
            ECTS.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ECTS.DataPropertyName = "ECTS";
            ECTS.HeaderText = "ECTS";
            ECTS.Name = "ECTS";
            ECTS.ReadOnly = true;
            // 
            // Okoncana
            // 
            Okoncana.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Okoncana.DataPropertyName = "Okoncana";
            Okoncana.HeaderText = "Okoncana";
            Okoncana.Name = "Okoncana";
            Okoncana.ReadOnly = true;
            // 
            // Obrisi
            // 
            Obrisi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Obrisi.HeaderText = "";
            Obrisi.Name = "Obrisi";
            Obrisi.ReadOnly = true;
            Obrisi.Text = "Obrisi";
            Obrisi.UseColumnTextForButtonValue = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnGenerisi);
            groupBox1.Controls.Add(cmbUni);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(tbBrojRazmjena);
            groupBox1.Controls.Add(tbECTS);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(tbInfo);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label9);
            groupBox1.Location = new Point(13, 392);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(862, 245);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Generator";
            // 
            // btnGenerisi
            // 
            btnGenerisi.Location = new Point(6, 165);
            btnGenerisi.Name = "btnGenerisi";
            btnGenerisi.Size = new Size(225, 23);
            btnGenerisi.TabIndex = 6;
            btnGenerisi.Text = "Generisi razmjene>>>>>>";
            btnGenerisi.UseVisualStyleBackColor = true;
            btnGenerisi.Click += btnGenerisi_Click;
            // 
            // cmbUni
            // 
            cmbUni.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUni.FormattingEnabled = true;
            cmbUni.Location = new Point(6, 62);
            cmbUni.Name = "cmbUni";
            cmbUni.Size = new Size(225, 23);
            cmbUni.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 44);
            label6.Name = "label6";
            label6.Size = new Size(66, 15);
            label6.TabIndex = 3;
            label6.Text = "Univerzitet:";
            // 
            // tbBrojRazmjena
            // 
            tbBrojRazmjena.Location = new Point(6, 124);
            tbBrojRazmjena.Name = "tbBrojRazmjena";
            tbBrojRazmjena.Size = new Size(112, 23);
            tbBrojRazmjena.TabIndex = 5;
            // 
            // tbECTS
            // 
            tbECTS.Location = new Point(119, 124);
            tbECTS.Name = "tbECTS";
            tbECTS.Size = new Size(112, 23);
            tbECTS.TabIndex = 5;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 106);
            label8.Name = "label8";
            label8.Size = new Size(82, 15);
            label8.TabIndex = 3;
            label8.Text = "Broj razmjena:";
            // 
            // tbInfo
            // 
            tbInfo.Location = new Point(269, 43);
            tbInfo.Multiline = true;
            tbInfo.Name = "tbInfo";
            tbInfo.Size = new Size(587, 196);
            tbInfo.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(119, 106);
            label7.Name = "label7";
            label7.Size = new Size(70, 15);
            label7.TabIndex = 3;
            label7.Text = "Broj kredita:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(269, 25);
            label9.Name = "label9";
            label9.Size = new Size(31, 15);
            label9.TabIndex = 3;
            label9.Text = "Info:";
            // 
            // frmRazmjene
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(887, 653);
            Controls.Add(groupBox1);
            Controls.Add(dgvPodaci);
            Controls.Add(btnSacuvaj);
            Controls.Add(dtpKraj);
            Controls.Add(dtpPocetak);
            Controls.Add(tbBrojKredita);
            Controls.Add(cmbUniverzitet);
            Controls.Add(cmbDrzava);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            Name = "frmRazmjene";
            Text = "frmRazmjene";
            Load += frmRazmjene_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPodaci).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbDrzava;
        private Label label2;
        private Label label1;
        private ComboBox cmbUniverzitet;
        private Label label3;
        private TextBox tbBrojKredita;
        private Label label4;
        private DateTimePicker dtpPocetak;
        private Label label5;
        private DateTimePicker dtpKraj;
        private Button btnSacuvaj;
        private DataGridView dgvPodaci;
        private GroupBox groupBox1;
        private Button btnGenerisi;
        private ComboBox cmbUni;
        private Label label6;
        private TextBox tbBrojRazmjena;
        private TextBox tbECTS;
        private Label label8;
        private TextBox tbInfo;
        private Label label7;
        private Label label9;
        private DataGridViewTextBoxColumn Univerzitet;
        private DataGridViewTextBoxColumn Pocetak;
        private DataGridViewTextBoxColumn Kraj;
        private DataGridViewTextBoxColumn ECTS;
        private DataGridViewCheckBoxColumn Okoncana;
        private DataGridViewButtonColumn Obrisi;
    }
}