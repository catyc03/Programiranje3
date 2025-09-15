namespace DLWMS.WinApp.IB220292
{
    partial class frmStudentEdit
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
            components = new System.ComponentModel.Container();
            pbSlika = new PictureBox();
            btnUcitaj = new Button();
            lblImePrezime = new Label();
            lblBrojIndeksa = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbDrzava = new ComboBox();
            cmbGrad = new ComboBox();
            btnSacuvaj = new Button();
            errorProvider1 = new ErrorProvider(components);
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)pbSlika).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pbSlika
            // 
            pbSlika.Location = new Point(17, 15);
            pbSlika.Name = "pbSlika";
            pbSlika.Size = new Size(181, 216);
            pbSlika.TabIndex = 0;
            pbSlika.TabStop = false;
            // 
            // btnUcitaj
            // 
            btnUcitaj.Location = new Point(18, 239);
            btnUcitaj.Name = "btnUcitaj";
            btnUcitaj.Size = new Size(180, 27);
            btnUcitaj.TabIndex = 1;
            btnUcitaj.Text = "Ucitaj sliku";
            btnUcitaj.UseVisualStyleBackColor = true;
            btnUcitaj.Click += btnUcitaj_Click;
            // 
            // lblImePrezime
            // 
            lblImePrezime.AutoSize = true;
            lblImePrezime.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblImePrezime.Location = new Point(243, 38);
            lblImePrezime.Name = "lblImePrezime";
            lblImePrezime.Size = new Size(72, 30);
            lblImePrezime.TabIndex = 2;
            lblImePrezime.Text = "label1";
            // 
            // lblBrojIndeksa
            // 
            lblBrojIndeksa.AutoSize = true;
            lblBrojIndeksa.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblBrojIndeksa.Location = new Point(243, 67);
            lblBrojIndeksa.Name = "lblBrojIndeksa";
            lblBrojIndeksa.Size = new Size(72, 30);
            lblBrojIndeksa.TabIndex = 2;
            lblBrojIndeksa.Text = "label1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(223, 128);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 2;
            label3.Text = "Drzava:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(223, 168);
            label4.Name = "label4";
            label4.Size = new Size(35, 15);
            label4.TabIndex = 2;
            label4.Text = "Grad:";
            // 
            // cmbDrzava
            // 
            cmbDrzava.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDrzava.FormattingEnabled = true;
            cmbDrzava.Location = new Point(280, 125);
            cmbDrzava.Name = "cmbDrzava";
            cmbDrzava.Size = new Size(188, 23);
            cmbDrzava.TabIndex = 3;
            cmbDrzava.SelectionChangeCommitted += cmbDrzava_SelectionChangeCommitted;
            // 
            // cmbGrad
            // 
            cmbGrad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGrad.FormattingEnabled = true;
            cmbGrad.Location = new Point(280, 165);
            cmbGrad.Name = "cmbGrad";
            cmbGrad.Size = new Size(188, 23);
            cmbGrad.TabIndex = 3;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(358, 239);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(110, 27);
            btnSacuvaj.TabIndex = 1;
            btnSacuvaj.Text = "Sacuvaj";
            btnSacuvaj.UseVisualStyleBackColor = true;
            btnSacuvaj.Click += btnSacuvaj_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // frmStudentEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(487, 279);
            Controls.Add(cmbGrad);
            Controls.Add(cmbDrzava);
            Controls.Add(label4);
            Controls.Add(lblBrojIndeksa);
            Controls.Add(label3);
            Controls.Add(lblImePrezime);
            Controls.Add(btnSacuvaj);
            Controls.Add(btnUcitaj);
            Controls.Add(pbSlika);
            Name = "frmStudentEdit";
            Text = "frmStudentEdit";
            Load += frmStudentEdit_Load;
            ((System.ComponentModel.ISupportInitialize)pbSlika).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbSlika;
        private Button btnUcitaj;
        private Label lblImePrezime;
        private Label lblBrojIndeksa;
        private Label label3;
        private Label label4;
        private ComboBox cmbDrzava;
        private ComboBox cmbGrad;
        private Button btnSacuvaj;
        private ErrorProvider errorProvider1;
        private OpenFileDialog openFileDialog1;
    }
}