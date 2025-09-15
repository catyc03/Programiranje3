using DLWMS.Data.IB220292;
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

namespace DLWMS.WinApp.februar
{
    public partial class frmPretragaFeb : Form
    {
        private readonly DLWMSContext db = Shared2.DLWMSContext;
        List<StudentiStipendijeIB220292> studentiStipendije = new List<StudentiStipendijeIB220292>();
        public frmPretragaFeb()
        {
            InitializeComponent();
            dgvPodaci.AutoGenerateColumns = false;
        }

        private void frmPretragaFeb_Load(object sender, EventArgs e)
        {
            cmbGodina.SelectedIndex = 0;
            var godina = int.Parse(cmbGodina.Text);
            cmbStipendija.DataSource = db.StipendijeGodineIB220292.Include(x => x.Stipendija).Where(x => x.Godina == godina).ToList();
            this.Text = $"Broj prikazanih studenata: {studentiStipendije.Count}";
            UcitajPodatke();
        }

        private void UcitajPodatke()
        {
            var stipendija = cmbStipendija.SelectedItem as StipendijeGodineIB220292;
            if (stipendija != null)
            {
                studentiStipendije = db.StudentiStipendijeIB220292
                    .Include(x => x.Student)
                    .Include(x => x.StipendijaGodina)
                    .Where(x => x.StipendijaGodinaId == stipendija.Id)
                    .ToList();
            }

            var tabela = new DataTable();
            tabela.Columns.Add("ImePrezime");
            tabela.Columns.Add("Godina");
            tabela.Columns.Add("Stipendija");
            tabela.Columns.Add("Iznos");
            tabela.Columns.Add("Ukupno");

            for (int i = 0; i < studentiStipendije.Count; i++)
            {
                var stip = studentiStipendije[i];
                var mjeseci = (stip.StipendijaGodina.Godina == DateTime.Now.Year) ? DateTime.Now.Month : 12;
                var red = tabela.NewRow();
                red["ImePrezime"] = stip.Student.ToString();
                red["Godina"] = stip.StipendijaGodina.Godina;
                red["Stipendija"] = stip.StipendijaGodina.Stipendija;
                red["Iznos"] = stip.StipendijaGodina.Iznos;
                red["Ukupno"] = stip.StipendijaGodina.Iznos * mjeseci;
                tabela.Rows.Add(red);
            }
            dgvPodaci.DataSource = null;
            dgvPodaci.DataSource = tabela;
            this.Text = $"Broj prikazanih studenata: {studentiStipendije.Count}";

        }

        private void btnStipPoGod_Click(object sender, EventArgs e)
        {
            new frmStipendijeFeb().ShowDialog();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            new frmStipendijaAddEditFeb(null).ShowDialog();
            UcitajPodatke();
        }

        private void dgvPodaci_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            new frmStipendijaAddEditFeb(studentiStipendije[e.RowIndex]).ShowDialog();
            UcitajPodatke();

        }

        private void cmbGodina_SelectionChangeCommitted(object sender, EventArgs e)
        {
            var godina = int.Parse(cmbGodina.Text);
            cmbStipendija.DataSource = db.StipendijeGodineIB220292.Where(x => x.Godina == godina).ToList();
        }

        private void cmbStipendija_SelectionChangeCommitted(object sender, EventArgs e)
        {
            UcitajPodatke();
        }

        private void dgvPodaci_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 5)
            {
                var rez = MessageBox.Show("Da li ste sigurni da zelite obrisati?", "Upozorenje", MessageBoxButtons.YesNo);
                if (rez == DialogResult.Yes)
                {
                    db.StudentiStipendijeIB220292.Remove(studentiStipendije[e.RowIndex]);
                    db.SaveChanges();
                    UcitajPodatke();
                }
                else { return; }
            }
        }
    }
}