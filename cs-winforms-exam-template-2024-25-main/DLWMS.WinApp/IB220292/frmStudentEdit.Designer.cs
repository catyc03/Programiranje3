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
            lblImePrezime = new Label();
            lblIndeks = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbDrzava = new ComboBox();
            cmbGrad = new ComboBox();
            btnUcitaj = new Button();
            btnSacuvaj = new Button();
            errorProvider1 = new ErrorProvider(components);
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)pbSlika).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // pbSlika
            // 
            pbSlika.Location = new Point(18, 12);
            pbSlika.Name = "pbSlika";
            pbSlika.Size = new Size(204, 219);
            pbSlika.TabIndex = 0;
            pbSlika.TabStop = false;
            // 
            // lblImePrezime
            // 
            lblImePrezime.AutoSize = true;
            lblImePrezime.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            lblImePrezime.Location = new Point(277, 64);
            lblImePrezime.Name = "lblImePrezime";
            lblImePrezime.Size = new Size(61, 25);
            lblImePrezime.TabIndex = 1;
            lblImePrezime.Text = "label1";
            // 
            // lblIndeks
            // 
            lblIndeks.AutoSize = true;
            lblIndeks.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            lblIndeks.Location = new Point(277, 96);
            lblIndeks.Name = "lblIndeks";
            lblIndeks.Size = new Size(61, 25);
            lblIndeks.TabIndex = 1;
            lblIndeks.Text = "label1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(243, 160);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 1;
            label3.Text = "Drzava:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(243, 192);
            label4.Name = "label4";
            label4.Size = new Size(35, 15);
            label4.TabIndex = 1;
            label4.Text = "Grad:";
            // 
            // cmbDrzava
            // 
            cmbDrzava.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDrzava.FormattingEnabled = true;
            cmbDrzava.Location = new Point(301, 157);
            cmbDrzava.Name = "cmbDrzava";
            cmbDrzava.Size = new Size(197, 23);
            cmbDrzava.TabIndex = 2;
            cmbDrzava.SelectionChangeCommitted += cmbDrzava_SelectionChangeCommitted;
            // 
            // cmbGrad
            // 
            cmbGrad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGrad.FormattingEnabled = true;
            cmbGrad.Location = new Point(301, 189);
            cmbGrad.Name = "cmbGrad";
            cmbGrad.Size = new Size(197, 23);
            cmbGrad.TabIndex = 2;
            // 
            // btnUcitaj
            // 
            btnUcitaj.Location = new Point(20, 246);
            btnUcitaj.Name = "btnUcitaj";
            btnUcitaj.Size = new Size(202, 25);
            btnUcitaj.TabIndex = 3;
            btnUcitaj.Text = "Ucitaj sliku";
            btnUcitaj.UseVisualStyleBackColor = true;
            btnUcitaj.Click += btnUcitaj_Click;
            // 
            // btnSacuvaj
            // 
            btnSacuvaj.Location = new Point(357, 246);
            btnSacuvaj.Name = "btnSacuvaj";
            btnSacuvaj.Size = new Size(141, 25);
            btnSacuvaj.TabIndex = 3;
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
            ClientSize = new Size(508, 293);
            Controls.Add(btnSacuvaj);
            Controls.Add(btnUcitaj);
            Controls.Add(cmbGrad);
            Controls.Add(cmbDrzava);
            Controls.Add(label4);
            Controls.Add(lblIndeks);
            Controls.Add(label3);
            Controls.Add(lblImePrezime);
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
        private Label lblImePrezime;
        private Label lblIndeks;
        private Label label3;
        private Label label4;
        private ComboBox cmbDrzava;
        private ComboBox cmbGrad;
        private Button btnUcitaj;
        private Button btnSacuvaj;
        private ErrorProvider errorProvider1;
        private OpenFileDialog openFileDialog1;
    }
}