using DLWMS.Data;
using DLWMS.Infrastructure;
using DLWMS.WinApp.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DLWMS.WinApp.IB220292
{
    public partial class frmStudentEdit : Form
    {
        private Student student;
        private readonly DLWMSContext db = Shared.DLWMSContext;
        public frmStudentEdit(Student student)
        {
            InitializeComponent();
            this.student = student;
        }

        private void frmStudentEdit_Load(object sender, EventArgs e)
        {
            this.Text = "Podaci o studentu";
            pbSlika.Image = student.Slika.ToImage();
            lblImePrezime.Text = student.Ime + ' ' + student.Prezime;
            lblBrojIndeksa.Text = student.BrojIndeksa;
            cmbDrzava.DataSource = db.Drzave.ToList();
            var drzava = cmbDrzava.SelectedItem as Drzava;
            cmbGrad.DataSource = db.Gradovi.Where(x => x.Drzava == drzava).ToList();
        }

        private void btnUcitaj_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                pbSlika.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            var grad=cmbGrad.SelectedItem as Grad;
            student.Slika=pbSlika.Image.ToByteArray();
            student.Grad = grad;
            db.Studenti.Update(student);
            db.SaveChanges();
            Close();
        }

        private void cmbDrzava_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var drzava = cmbDrzava.SelectedItem as Drzava;
            cmbGrad.DataSource = db.Gradovi.Where(x => x.Drzava == drzava).ToList();
        }
    }
}
