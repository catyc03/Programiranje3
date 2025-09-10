using DLWMS.Data;
using DLWMS.Infrastructure;
using Microsoft.EntityFrameworkCore;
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
    public partial class frmPretraga : Form
    {
        private readonly DLWMSContext db = Shared.DLWMSContext;
        List<Student> listaStudenata = new List<Student>();
        public frmPretraga()
        {
            InitializeComponent();
            dgvPodaci.AutoGenerateColumns = false;
        }

        private void frmPretraga_Load(object sender, EventArgs e)
        {
            this.Text = $"Broj prikazanih studenata: {listaStudenata.Count}";
            cmbDrzava.DataSource = db.Drzave.ToList();
            cmbSpol.DataSource = db.Spol.ToList();
            UcitajPodatke();
        }

        private void UcitajPodatke()
        {
            var spol = cmbSpol.SelectedItem as Spol;
            var drzava = cmbDrzava.SelectedItem as Drzava;
            var imePrezime = tbImePrezime.Text;

            if (drzava == null || spol == null)
            {
                return;
            }

            listaStudenata = db.Studenti.Include(x => x.Grad).ThenInclude(x => x.Drzava).Include(x => x.Spol).
                    Where(x => (x.Ime.ToLower().Contains(imePrezime) || (x.Prezime.ToLower().Contains(imePrezime))) && (x.Grad.DrzavaId == drzava.Id) && (x.Spol.Id == spol.Id)).ToList();

            this.Text = $"Broj prikazanih studenata: {listaStudenata.Count}";
            if (listaStudenata.Count == 0)
            {
                MessageBox.Show($"U bazi nisu evidentirani studenti spola {spol}, koji u imenu i prezimenu posjeduju sadržaj {imePrezime}, a koji su državljani {drzava}. ");
            }


            var tabela = new DataTable();
            tabela.Columns.Add("ImePrezime");
            tabela.Columns.Add("Drzava");
            tabela.Columns.Add("Grad");
            tabela.Columns.Add("Spol");
            tabela.Columns.Add("Aktivan");
            for (int i = 0; i < listaStudenata.Count; i++)
            {
                var student = listaStudenata[i];
                var red = tabela.NewRow();
                red["ImePrezime"] = student.ToString();
                red["Drzava"] = drzava;
                red["Grad"] = student.Grad;
                red["Spol"] = student.Spol;
                red["Aktivan"] = student.Aktivan;
                tabela.Rows.Add(red);
            }
            dgvPodaci.DataSource = null;
            dgvPodaci.DataSource = tabela;
        }

        private void cmbDrzava_SelectionChangeCommitted(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void cmbSpol_SelectionChangeCommitted(object sender, EventArgs e)
        {
            UcitajPodatke();

        }

        private void tbImePrezime_TextChanged(object sender, EventArgs e)
        {
            UcitajPodatke();

        }

        private void dgvPodaci_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                var student = listaStudenata[e.RowIndex];
                student.Aktivan = !student.Aktivan;
                db.Studenti.Update(student);
                db.SaveChanges();
                UcitajPodatke();
            }
            if (e.ColumnIndex == 5)
            {
                new frmRazmjene(listaStudenata[e.RowIndex]).ShowDialog();
            }
        }

        private void dgvPodaci_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            new frmStudentEdit(listaStudenata[e.RowIndex]).ShowDialog();
        }
    }
}
